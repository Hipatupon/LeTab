using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Media.Imaging;
using LeTab.Models;

namespace LeTab.Services
{
    public class ProjectSerializer
    {
        public const string FormatName = "LeTab";
        public const int CurrentFormatVersion = 1;
        public const string FileExtension = ".ltab";
        private const string ManifestEntryName = "manifest.json";

        private readonly ImageService _imageService;

        public ProjectSerializer(ImageService imageService)
        {
            _imageService = imageService ?? new ImageService();
        }

        public static string BuildOpenFileFilter()
        {
            return "LeTab Proje Dosyası (*.ltab)|*.ltab|Tüm Dosyalar (*.*)|*.*";
        }

        public static string BuildSaveFileFilter()
        {
            return "LeTab Proje Dosyası (*.ltab)|*.ltab";
        }

        public void Save(Project project, string filePath, int firstVisibleIndex)
        {
            if (project == null)
            {
                throw new ArgumentNullException("project");
            }
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Geçersiz kayıt yolu.", "filePath");
            }

            if (!filePath.EndsWith(FileExtension, StringComparison.OrdinalIgnoreCase))
            {
                filePath = filePath + FileExtension;
            }

            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string tempPath = Path.Combine(
                string.IsNullOrEmpty(directory) ? "." : directory,
                Path.GetFileName(filePath) + ".tmp." + Guid.NewGuid().ToString("N"));

            try
            {
                // Manifest oluştur
                List<Dictionary<string, object>> pagesManifest = new List<Dictionary<string, object>>();

                using (FileStream fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                using (ZipArchive archive = new ZipArchive(fs, ZipArchiveMode.Create))
                {
                    for (int i = 0; i < project.Pages.Count; i++)
                    {
                        PageItem page = project.Pages[i];
                        if (page.ImageBytes == null || page.ImageBytes.Length == 0)
                        {
                            throw new InvalidDataException(string.Format("{0}. sayfanın görsel verisi eksik.", i + 1));
                        }

                        string ext = string.IsNullOrEmpty(page.Extension) ? ".jpg" : page.Extension.ToLowerInvariant();
                        if (!ext.StartsWith("."))
                        {
                            ext = "." + ext;
                        }

                        string entryPath = string.Format("images/{0:D4}{1}", i + 1, ext);
                        page.ImagePathInProject = entryPath;

                        ZipArchiveEntry imageEntry = archive.CreateEntry(entryPath, CompressionLevel.NoCompression);
                        using (Stream entryStream = imageEntry.Open())
                        {
                            entryStream.Write(page.ImageBytes, 0, page.ImageBytes.Length);
                        }

                        Dictionary<string, object> pageObj = new Dictionary<string, object>();
                        pageObj["id"] = string.IsNullOrEmpty(page.Id) ? Guid.NewGuid().ToString("N") : page.Id;
                        pageObj["image"] = entryPath;
                        pageObj["width"] = page.Width;
                        pageObj["height"] = page.Height;
                        pageObj["original_name"] = page.OriginalFileName ?? Path.GetFileName(entryPath);
                        pagesManifest.Add(pageObj);
                    }

                    Dictionary<string, object> sessionObj = new Dictionary<string, object>();
                    sessionObj["first_visible_index"] = Math.Max(0, firstVisibleIndex);

                    Dictionary<string, object> manifest = new Dictionary<string, object>();
                    manifest["format"] = FormatName;
                    manifest["format_version"] = CurrentFormatVersion;
                    manifest["project_name"] = string.IsNullOrWhiteSpace(project.Name) ? Path.GetFileNameWithoutExtension(filePath) : project.Name;
                    manifest["pages"] = pagesManifest;
                    manifest["session"] = sessionObj;

                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    serializer.MaxJsonLength = int.MaxValue;
                    string manifestJson = serializer.Serialize(manifest);

                    ZipArchiveEntry manifestEntry = archive.CreateEntry(ManifestEntryName, CompressionLevel.Optimal);
                    using (Stream ms = manifestEntry.Open())
                    using (StreamWriter writer = new StreamWriter(ms, new UTF8Encoding(false)))
                    {
                        writer.Write(manifestJson);
                    }
                }

                // Atomik değiştirme: kayıt başarılıysa asıl dosyanın üzerine al
                if (File.Exists(filePath))
                {
                    string backupPath = tempPath + ".bak";
                    try
                    {
                        File.Replace(tempPath, filePath, backupPath, true);
                        if (File.Exists(backupPath))
                        {
                            File.Delete(backupPath);
                        }
                    }
                    catch (PlatformNotSupportedException)
                    {
                        File.Delete(filePath);
                        File.Move(tempPath, filePath);
                    }
                }
                else
                {
                    File.Move(tempPath, filePath);
                }

                project.FilePath = filePath;
                project.Name = Path.GetFileNameWithoutExtension(filePath);
                project.LastFirstVisibleIndex = Math.Max(0, firstVisibleIndex);
                project.IsDirty = false;
            }
            catch
            {
                try
                {
                    if (File.Exists(tempPath))
                    {
                        File.Delete(tempPath);
                    }
                }
                catch
                {
                }
                throw;
            }
        }

        public Project Load(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                throw new FileNotFoundException("Proje dosyası bulunamadı.");
            }

            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (ZipArchive archive = new ZipArchive(fs, ZipArchiveMode.Read))
                {
                    ZipArchiveEntry manifestEntry = archive.GetEntry(ManifestEntryName);
                    if (manifestEntry == null)
                    {
                        throw new InvalidDataException("Proje dosyası geçersiz: manifest.json bulunamadı.");
                    }

                    string manifestJson;
                    using (Stream ms = manifestEntry.Open())
                    using (StreamReader reader = new StreamReader(ms, Encoding.UTF8))
                    {
                        manifestJson = reader.ReadToEnd();
                    }

                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    serializer.MaxJsonLength = int.MaxValue;
                    Dictionary<string, object> manifest = serializer.Deserialize<Dictionary<string, object>>(manifestJson);
                    if (manifest == null)
                    {
                        throw new InvalidDataException("Proje dosyası bozuk: manifest okunamadı.");
                    }

                    string format = GetString(manifest, "format");
                    if (!string.Equals(format, FormatName, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidDataException("Bu dosya geçerli bir LeTab projesi değil.");
                    }

                    int version;
                    if (!TryGetInt(manifest, "format_version", out version))
                    {
                        throw new InvalidDataException("Proje dosya sürümü okunamadı.");
                    }
                    if (version > CurrentFormatVersion || version < 1)
                    {
                        throw new NotSupportedException(
                            string.Format("Bu proje dosyası sürümü ({0}) desteklenmiyor. Desteklenen sürüm: {1}.", version, CurrentFormatVersion));
                    }

                    Project project = new Project();
                    project.FilePath = filePath;
                    string name = GetString(manifest, "project_name");
                    project.Name = string.IsNullOrWhiteSpace(name) ? Path.GetFileNameWithoutExtension(filePath) : name;
                    project.IsDirty = false;

                    object sessionObj;
                    if (manifest.TryGetValue("session", out sessionObj))
                    {
                        Dictionary<string, object> sessionDict = sessionObj as Dictionary<string, object>;
                        if (sessionDict != null)
                        {
                            int lastFirst;
                            if (TryGetInt(sessionDict, "first_visible_index", out lastFirst))
                            {
                                project.LastFirstVisibleIndex = Math.Max(0, lastFirst);
                            }
                        }
                    }

                    object pagesObj;
                    if (!manifest.TryGetValue("pages", out pagesObj) || pagesObj == null)
                    {
                        throw new InvalidDataException("Proje dosyasında sayfa listesi bulunamadı.");
                    }

                    ArrayList pagesList = pagesObj as ArrayList;
                    if (pagesList == null)
                    {
                        object[] pagesArray = pagesObj as object[];
                        if (pagesArray != null)
                        {
                            pagesList = new ArrayList(pagesArray);
                        }
                        else
                        {
                            throw new InvalidDataException("Proje dosyasında sayfa listesi geçersiz.");
                        }
                    }

                    for (int i = 0; i < pagesList.Count; i++)
                    {
                        Dictionary<string, object> pageDict = pagesList[i] as Dictionary<string, object>;
                        if (pageDict == null)
                        {
                            throw new InvalidDataException(string.Format("{0}. sayfa kaydı bozuk.", i + 1));
                        }

                        string imgPath = GetString(pageDict, "image");
                        if (string.IsNullOrWhiteSpace(imgPath))
                        {
                            throw new InvalidDataException(string.Format("{0}. sayfanın görsel yolu eksik.", i + 1));
                        }

                        // Zip yol ayraçlarını normalize et
                        string normalizedPath = imgPath.Replace('\\', '/');
                        ZipArchiveEntry imageEntry = archive.GetEntry(normalizedPath);
                        if (imageEntry == null)
                        {
                            throw new InvalidDataException(string.Format("Proje içinde görsel bulunamadı: {0}", normalizedPath));
                        }

                        byte[] imageBytes;
                        using (Stream imgStream = imageEntry.Open())
                        using (MemoryStream buffer = new MemoryStream())
                        {
                            imgStream.CopyTo(buffer);
                            imageBytes = buffer.ToArray();
                        }

                        if (imageBytes.Length == 0)
                        {
                            throw new InvalidDataException(string.Format("Proje içindeki görsel boş: {0}", normalizedPath));
                        }

                        BitmapSource fullImage = _imageService.DecodeBytesToFrozenBitmap(imageBytes);
                        BitmapSource thumbnail = _imageService.CreateThumbnail(fullImage);

                        int w;
                        int h;
                        TryGetInt(pageDict, "width", out w);
                        TryGetInt(pageDict, "height", out h);

                        PageItem page = new PageItem();
                        string pageId = GetString(pageDict, "id");
                        page.Id = string.IsNullOrWhiteSpace(pageId) ? Guid.NewGuid().ToString("N") : pageId;
                        page.ImagePathInProject = normalizedPath;
                        page.Extension = Path.GetExtension(normalizedPath);
                        if (string.IsNullOrEmpty(page.Extension))
                        {
                            page.Extension = ".jpg";
                        }
                        page.OriginalFileName = GetString(pageDict, "original_name") ?? Path.GetFileName(normalizedPath);
                        page.Width = w > 0 ? w : fullImage.PixelWidth;
                        page.Height = h > 0 ? h : fullImage.PixelHeight;
                        page.ImageBytes = imageBytes;
                        page.FullImage = fullImage;
                        page.Thumbnail = thumbnail;
                        page.ViewState = new PageViewState();

                        project.Pages.Add(page);
                    }

                    return project;
                }
            }
            catch (InvalidDataException)
            {
                throw;
            }
            catch (NotSupportedException)
            {
                throw;
            }
            catch (UnauthorizedAccessException)
            {
                throw new IOException("Proje dosyasına erişim izni yok.");
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("Proje dosyası açılamadı veya bozulmuş: " + ex.Message, ex);
            }
        }

        private static string GetString(Dictionary<string, object> dict, string key)
        {
            object val;
            if (dict.TryGetValue(key, out val) && val != null)
            {
                return val.ToString();
            }
            return null;
        }

        private static bool TryGetInt(Dictionary<string, object> dict, string key, out int value)
        {
            value = 0;
            object val;
            if (!dict.TryGetValue(key, out val) || val == null)
            {
                return false;
            }
            try
            {
                value = Convert.ToInt32(val);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
