using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using LeTab.Models;
using PixelFormat = System.Drawing.Imaging.PixelFormat;

namespace LeTab.Services
{
    public class ImageImportError
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string Reason { get; set; }

        public ImageImportError(string filePath, string reason)
        {
            FilePath = filePath;
            FileName = string.IsNullOrEmpty(filePath) ? "Bilinmeyen dosya" : Path.GetFileName(filePath);
            Reason = reason;
        }
    }

    public class ImageImportBatchResult
    {
        public List<PageItem> Pages { get; private set; }
        public List<ImageImportError> Errors { get; private set; }

        public ImageImportBatchResult()
        {
            Pages = new List<PageItem>();
            Errors = new List<ImageImportError>();
        }
    }

    public class ImageService
    {
        public const int A4PortraitWidth = 2480;
        public const int A4PortraitHeight = 3508;
        public const int MaxThumbnailWidth = 320;
        public const int MaxThumbnailHeight = 440;
        private const long JpegQuality = 92L;

        private static readonly HashSet<string> SupportedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp", ".bmp", ".gif", ".tif", ".tiff", ".heic", ".heif", ".jxl"
        };

        private static readonly string[] OrientationMetadataPaths = new string[]
        {
            "/app1/ifd/{ushort=274}",
            "/ifd/{ushort=274}",
            "System.Photo.Orientation"
        };

        public static string BuildFileDialogFilter()
        {
            return "Desteklenen Görseller|*.jpg;*.jpeg;*.png;*.webp;*.bmp;*.gif;*.tif;*.tiff;*.heic;*.heif;*.jxl" +
                   "|JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg" +
                   "|PNG (*.png)|*.png" +
                   "|WEBP (*.webp)|*.webp" +
                   "|BMP (*.bmp)|*.bmp" +
                   "|GIF (*.gif)|*.gif" +
                   "|TIFF (*.tif;*.tiff)|*.tif;*.tiff" +
                   "|Tüm Dosyalar (*.*)|*.*";
        }

        public static bool IsExtensionSupported(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return false;
            }
            string ext = Path.GetExtension(filePath);
            return !string.IsNullOrEmpty(ext) && SupportedExtensions.Contains(ext);
        }

        /// <summary>
        /// En-boy oranını koruyarak A4 / 300 DPI sınırları (dikey 2480x3508, yatay 3508x2480)
        /// içinde hedef boyutu hesaplar. Küçük görselleri büyütmez.
        /// </summary>
        public static void CalculateTargetSize(int width, int height, out int targetWidth, out int targetHeight)
        {
            if (width <= 0 || height <= 0)
            {
                targetWidth = Math.Max(1, width);
                targetHeight = Math.Max(1, height);
                return;
            }

            bool isLandscape = width > height;
            int maxW = isLandscape ? A4PortraitHeight : A4PortraitWidth;
            int maxH = isLandscape ? A4PortraitWidth : A4PortraitHeight;

            double scaleW = (double)maxW / width;
            double scaleH = (double)maxH / height;
            double scale = Math.Min(1.0, Math.Min(scaleW, scaleH));

            if (scale >= 1.0)
            {
                targetWidth = width;
                targetHeight = height;
                return;
            }

            targetWidth = Math.Max(1, (int)Math.Round(width * scale));
            targetHeight = Math.Max(1, (int)Math.Round(height * scale));
        }

        public ImageImportBatchResult ImportFiles(IEnumerable<string> filePaths)
        {
            ImageImportBatchResult result = new ImageImportBatchResult();
            if (filePaths == null)
            {
                return result;
            }

            foreach (string path in filePaths)
            {
                string errorReason;
                PageItem page = ImportSingleFile(path, out errorReason);
                if (page != null)
                {
                    result.Pages.Add(page);
                }
                else
                {
                    result.Errors.Add(new ImageImportError(path, errorReason));
                }
            }

            return result;
        }

        public PageItem ImportSingleFile(string filePath, out string errorReason)
        {
            errorReason = null;

            if (string.IsNullOrWhiteSpace(filePath))
            {
                errorReason = "Geçersiz dosya yolu.";
                return null;
            }

            string ext = Path.GetExtension(filePath);
            if (string.Equals(ext, ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                errorReason = "PDF dosyaları ilk sürümde desteklenmemektedir. Lütfen görsel formatında dışa aktarın.";
                return null;
            }

            if (!IsExtensionSupported(filePath))
            {
                errorReason = "Desteklenmeyen dosya formatı (" + (string.IsNullOrEmpty(ext) ? "uzantısız" : ext) + ").";
                return null;
            }

            if (!File.Exists(filePath))
            {
                errorReason = "Dosya bulunamadı.";
                return null;
            }

            try
            {
                byte[] sourceBytes = File.ReadAllBytes(filePath);
                if (sourceBytes == null || sourceBytes.Length == 0)
                {
                    errorReason = "Dosya boş veya okunamıyor.";
                    return null;
                }

                return ProcessImageBytes(sourceBytes, Path.GetFileName(filePath), ext, out errorReason);
            }
            catch (UnauthorizedAccessException)
            {
                errorReason = "Dosyaya erişim izni yok.";
                return null;
            }
            catch (OutOfMemoryException)
            {
                errorReason = "Görsel çok büyük olduğu için bellek yetersiz kaldı.";
                return null;
            }
            catch (IOException ex)
            {
                errorReason = "Dosya okunurken hata oluştu: " + ex.Message;
                return null;
            }
            catch (Exception ex)
            {
                errorReason = "Görsel işlenemedi: " + ex.Message;
                return null;
            }
        }

        public PageItem ProcessImageBytes(byte[] sourceBytes, string originalFileName, string sourceExtension, out string errorReason)
        {
            errorReason = null;
            try
            {
                int orientation = 1;
                BitmapSource decoded = DecodeFirstFrameWithOrientation(sourceBytes, out orientation);
                if (decoded == null)
                {
                    errorReason = "Görsel çözümlenemedi.";
                    return null;
                }

                int srcW = decoded.PixelWidth;
                int srcH = decoded.PixelHeight;
                if (srcW <= 0 || srcH <= 0)
                {
                    errorReason = "Görsel boyutları geçersiz.";
                    return null;
                }

                // Yön bilgisini piksellere uygula
                BitmapSource oriented = ApplyExifOrientation(decoded, orientation);
                int orientedW = oriented.PixelWidth;
                int orientedH = oriented.PixelHeight;

                int targetW;
                int targetH;
                CalculateTargetSize(orientedW, orientedH, out targetW, out targetH);

                bool needsResize = (targetW != orientedW || targetH != orientedH);
                bool needsOrientationFix = (orientation != 1);

                string lowerExt = (sourceExtension ?? "").ToLowerInvariant();
                bool isDirectSafeFormat = (lowerExt == ".jpg" || lowerExt == ".jpeg" || lowerExt == ".png");

                byte[] embeddedBytes;
                string embeddedExt;
                int finalW;
                int finalH;

                if (!needsResize && !needsOrientationFix && isDirectSafeFormat)
                {
                    // Kayıpsız koruma: zaten sınır içinde, yön doğru, JPEG/PNG
                    embeddedBytes = sourceBytes;
                    embeddedExt = (lowerExt == ".jpeg") ? ".jpg" : lowerExt;
                    finalW = orientedW;
                    finalH = orientedH;
                }
                else
                {
                    bool preservePng = (lowerExt == ".png" || lowerExt == ".gif");
                    BitmapSource resized = oriented;
                    if (needsResize)
                    {
                        resized = HighQualityResize(oriented, targetW, targetH);
                    }

                    if (!preservePng && HasTransparency(resized))
                    {
                        preservePng = true;
                    }

                    if (preservePng)
                    {
                        embeddedBytes = EncodeAsPng(resized);
                        embeddedExt = ".png";
                    }
                    else
                    {
                        embeddedBytes = EncodeAsJpeg(resized, JpegQuality);
                        embeddedExt = ".jpg";
                    }

                    finalW = resized.PixelWidth;
                    finalH = resized.PixelHeight;
                }

                BitmapSource fullImage = DecodeBytesToFrozenBitmap(embeddedBytes);
                BitmapSource thumbnail = CreateThumbnail(fullImage);

                PageItem page = new PageItem();
                page.Id = Guid.NewGuid().ToString("N");
                page.OriginalFileName = string.IsNullOrEmpty(originalFileName) ? "tab" + embeddedExt : originalFileName;
                page.Extension = embeddedExt;
                page.Width = finalW;
                page.Height = finalH;
                page.ImageBytes = embeddedBytes;
                page.FullImage = fullImage;
                page.Thumbnail = thumbnail;
                page.ViewState = new PageViewState();

                return page;
            }
            catch (NotSupportedException)
            {
                if (string.Equals(sourceExtension, ".webp", StringComparison.OrdinalIgnoreCase))
                {
                    errorReason = "Bu Windows sisteminde WEBP görsel kodeği bulunamadı. Microsoft Store'dan 'Webp Image Extension' yükleyebilirsiniz.";
                }
                else if (string.Equals(sourceExtension, ".heic", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(sourceExtension, ".heif", StringComparison.OrdinalIgnoreCase))
                {
                    errorReason = "Bu Windows sisteminde HEIC/HEIF görsel kodeği bulunamadı.";
                }
                else
                {
                    errorReason = "Görsel formatı desteklenmiyor veya dosya bozuk.";
                }
                return null;
            }
            catch (FileFormatException)
            {
                errorReason = "Görsel dosyası bozuk veya okunamıyor.";
                return null;
            }
            catch (OutOfMemoryException)
            {
                errorReason = "Görsel çok büyük olduğu için bellek yetersiz kaldı.";
                return null;
            }
            catch (Exception ex)
            {
                errorReason = "Görsel açılamadı: " + ex.Message;
                return null;
            }
        }

        public BitmapSource DecodeBytesToFrozenBitmap(byte[] bytes)
        {
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                BitmapDecoder decoder = BitmapDecoder.Create(
                    ms,
                    BitmapCreateOptions.IgnoreColorProfile | BitmapCreateOptions.PreservePixelFormat,
                    BitmapCacheOption.OnLoad);

                if (decoder.Frames == null || decoder.Frames.Count == 0)
                {
                    throw new InvalidDataException("Görsel karesi bulunamadı.");
                }

                BitmapFrame frame = decoder.Frames[0];
                BitmapSource result = NormalizeBitmapPixelFormat(frame);
                result.Freeze();
                return result;
            }
        }

        public BitmapSource CreateThumbnail(BitmapSource source)
        {
            if (source == null)
            {
                return null;
            }

            int srcW = source.PixelWidth;
            int srcH = source.PixelHeight;
            if (srcW <= 0 || srcH <= 0)
            {
                return source;
            }

            double scale = Math.Min(1.0, Math.Min((double)MaxThumbnailWidth / srcW, (double)MaxThumbnailHeight / srcH));
            if (scale >= 1.0)
            {
                BitmapSource clone = source;
                if (!clone.IsFrozen) clone.Freeze();
                return clone;
            }

            int tw = Math.Max(1, (int)Math.Round(srcW * scale));
            int th = Math.Max(1, (int)Math.Round(srcH * scale));
            return HighQualityResize(source, tw, th);
        }

        private static BitmapSource DecodeFirstFrameWithOrientation(byte[] sourceBytes, out int orientation)
        {
            orientation = 1;
            using (MemoryStream ms = new MemoryStream(sourceBytes))
            {
                BitmapDecoder decoder = BitmapDecoder.Create(
                    ms,
                    BitmapCreateOptions.IgnoreColorProfile,
                    BitmapCacheOption.OnLoad);

                if (decoder.Frames == null || decoder.Frames.Count == 0)
                {
                    return null;
                }

                BitmapFrame frame = decoder.Frames[0];
                BitmapMetadata metadata = frame.Metadata as BitmapMetadata;
                if (metadata != null)
                {
                    orientation = ReadExifOrientation(metadata);
                }

                // Bazı dosyalar yalnızca GDI+ metadata olarak dönebilir
                if (orientation == 1)
                {
                    orientation = TryReadGdiOrientation(sourceBytes);
                }

                BitmapSource normalized = NormalizeBitmapPixelFormat(frame);
                normalized.Freeze();
                return normalized;
            }
        }

        private static int ReadExifOrientation(BitmapMetadata metadata)
        {
            foreach (string query in OrientationMetadataPaths)
            {
                try
                {
                    if (metadata.ContainsQuery(query))
                    {
                        object val = metadata.GetQuery(query);
                        if (val != null)
                        {
                            int parsed = Convert.ToInt32(val);
                            if (parsed >= 1 && parsed <= 8)
                            {
                                return parsed;
                            }
                        }
                    }
                }
                catch
                {
                    // Sorgu desteklenmiyorsa sonraki yolu dene.
                }
            }
            return 1;
        }

        private static int TryReadGdiOrientation(byte[] bytes)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream(bytes))
                using (System.Drawing.Image img = System.Drawing.Image.FromStream(ms, false, false))
                {
                    const int OrientationId = 0x0112;
                    if (Array.IndexOf(img.PropertyIdList, OrientationId) >= 0)
                    {
                        PropertyItem prop = img.GetPropertyItem(OrientationId);
                        if (prop != null && prop.Value != null && prop.Value.Length >= 2)
                        {
                            int val = BitConverter.ToUInt16(prop.Value, 0);
                            if (val >= 1 && val <= 8)
                            {
                                return val;
                            }
                        }
                    }
                }
            }
            catch
            {
            }
            return 1;
        }

        private static BitmapSource ApplyExifOrientation(BitmapSource source, int orientation)
        {
            if (orientation <= 1 || orientation > 8)
            {
                return source;
            }

            TransformGroup group = new TransformGroup();
            switch (orientation)
            {
                case 2: // Yatay çevir
                    group.Children.Add(new ScaleTransform(-1, 1));
                    break;
                case 3: // 180° döndür
                    group.Children.Add(new RotateTransform(180));
                    break;
                case 4: // Dikey çevir
                    group.Children.Add(new ScaleTransform(1, -1));
                    break;
                case 5: // Transpose (yatay çevir + 90° saat yönü)
                    group.Children.Add(new ScaleTransform(-1, 1));
                    group.Children.Add(new RotateTransform(90));
                    break;
                case 6: // 90° saat yönünde döndür
                    group.Children.Add(new RotateTransform(90));
                    break;
                case 7: // Transverse (yatay çevir + 270° saat yönü)
                    group.Children.Add(new ScaleTransform(-1, 1));
                    group.Children.Add(new RotateTransform(270));
                    break;
                case 8: // 270° saat yönünde (90° sola) döndür
                    group.Children.Add(new RotateTransform(270));
                    break;
            }

            TransformedBitmap transformed = new TransformedBitmap(source, group);
            transformed.Freeze();
            return NormalizeBitmapPixelFormat(transformed);
        }

        private static BitmapSource NormalizeBitmapPixelFormat(BitmapSource source)
        {
            if (source.Format == PixelFormats.Bgra32 || source.Format == PixelFormats.Bgr32 || source.Format == PixelFormats.Bgr24)
            {
                if (!source.IsFrozen)
                {
                    source.Freeze();
                }
                return source;
            }

            FormatConvertedBitmap converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
            converted.Freeze();
            return converted;
        }

        private static BitmapSource HighQualityResize(BitmapSource source, int targetWidth, int targetHeight)
        {
            using (Bitmap srcBitmap = BitmapSourceToDrawingBitmap(source))
            using (Bitmap dstBitmap = new Bitmap(targetWidth, targetHeight, PixelFormat.Format32bppArgb))
            {
                dstBitmap.SetResolution(96, 96);
                using (Graphics g = Graphics.FromImage(dstBitmap))
                {
                    g.CompositingMode = CompositingMode.SourceCopy;
                    g.CompositingQuality = CompositingQuality.HighQuality;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    using (ImageAttributes wrapMode = new ImageAttributes())
                    {
                        wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                        Rectangle destRect = new Rectangle(0, 0, targetWidth, targetHeight);
                        g.DrawImage(srcBitmap, destRect, 0, 0, srcBitmap.Width, srcBitmap.Height, GraphicsUnit.Pixel, wrapMode);
                    }
                }

                return DrawingBitmapToFrozenBitmapSource(dstBitmap);
            }
        }

        private static Bitmap BitmapSourceToDrawingBitmap(BitmapSource source)
        {
            BitmapSource bgra = source;
            if (source.Format != PixelFormats.Bgra32)
            {
                FormatConvertedBitmap converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
                converted.Freeze();
                bgra = converted;
            }

            int width = bgra.PixelWidth;
            int height = bgra.PixelHeight;
            int stride = width * 4;
            byte[] pixels = new byte[stride * height];
            bgra.CopyPixels(pixels, stride, 0);

            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            BitmapData data = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                if (data.Stride == stride)
                {
                    System.Runtime.InteropServices.Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
                }
                else
                {
                    for (int y = 0; y < height; y++)
                    {
                        IntPtr destRow = IntPtr.Add(data.Scan0, y * data.Stride);
                        System.Runtime.InteropServices.Marshal.Copy(pixels, y * stride, destRow, stride);
                    }
                }
            }
            finally
            {
                bitmap.UnlockBits(data);
            }

            return bitmap;
        }

        private static BitmapSource DrawingBitmapToFrozenBitmapSource(Bitmap bitmap)
        {
            int width = bitmap.Width;
            int height = bitmap.Height;
            BitmapData data = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                BitmapSource source = BitmapSource.Create(
                    width,
                    height,
                    96,
                    96,
                    PixelFormats.Bgra32,
                    null,
                    data.Scan0,
                    data.Stride * height,
                    data.Stride);
                source.Freeze();
                return source;
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
        }

        private static bool HasTransparency(BitmapSource source)
        {
            if (source.Format != PixelFormats.Bgra32 && source.Format != PixelFormats.Pbgra32)
            {
                return false;
            }

            int width = source.PixelWidth;
            int height = source.PixelHeight;
            int stride = width * 4;
            byte[] row = new byte[stride];

            // Hızlı örnekleme ile şeffaflık kontrolü (satırların tümünü veya en fazla 256 satırı tara)
            int stepY = Math.Max(1, height / 256);
            int stepX = Math.Max(1, width / 256);

            for (int y = 0; y < height; y += stepY)
            {
                source.CopyPixels(new Int32Rect(0, y, width, 1), row, stride, 0);
                for (int x = 0; x < width; x += stepX)
                {
                    if (row[x * 4 + 3] < 250)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static byte[] EncodeAsPng(BitmapSource source)
        {
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(source));
            using (MemoryStream ms = new MemoryStream())
            {
                encoder.Save(ms);
                return ms.ToArray();
            }
        }

        private static byte[] EncodeAsJpeg(BitmapSource source, long quality)
        {
            // Saydam pikseller JPEG'e giderken beyaz arka plan üzerine otursun
            using (Bitmap bgra = BitmapSourceToDrawingBitmap(source))
            using (Bitmap rgb = new Bitmap(bgra.Width, bgra.Height, PixelFormat.Format24bppRgb))
            {
                using (Graphics g = Graphics.FromImage(rgb))
                {
                    g.Clear(System.Drawing.Color.White);
                    g.DrawImage(bgra, 0, 0, bgra.Width, bgra.Height);
                }

                ImageCodecInfo jpegCodec = GetEncoder(ImageFormat.Jpeg);
                using (MemoryStream ms = new MemoryStream())
                {
                    if (jpegCodec != null)
                    {
                        EncoderParameters ep = new EncoderParameters(1);
                        ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
                        rgb.Save(ms, jpegCodec, ep);
                    }
                    else
                    {
                        rgb.Save(ms, ImageFormat.Jpeg);
                    }
                    return ms.ToArray();
                }
            }
        }

        private static ImageCodecInfo GetEncoder(ImageFormat format)
        {
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();
            foreach (ImageCodecInfo codec in codecs)
            {
                if (codec.FormatID == format.Guid)
                {
                    return codec;
                }
            }
            return null;
        }
    }
}
