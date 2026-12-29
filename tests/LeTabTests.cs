using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using LeTab.Models;
using LeTab.Services;
using LeTab.UI;

namespace LeTab.Tests
{
    public static class Program
    {
        private static int _passed = 0;
        private static int _failed = 0;

        [STAThread]
        public static int Main(string[] args)
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "LeTabTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            string screenshotDir = args.Length > 0 ? args[0] : tempDir;
            if (!Directory.Exists(screenshotDir))
            {
                Directory.CreateDirectory(screenshotDir);
            }

            try
            {
                Run("Settings defaults & normalization", TestSettingsDefaultsAndNormalization);
                Run("Settings persistence round-trip", delegate { TestSettingsPersistence(tempDir); });
                Run("Navigation default steps (1,1,2,2)", TestNavigationDefaultSteps);
                Run("Navigation forward/back step 2 with 3 visible", TestNavigationForwardBack);
                Run("Navigation last group fills without empty slots", TestNavigationLastGroup);
                Run("Navigation thumbnail click clamping", TestNavigationSelectPage);
                Run("Navigation manual step clamp when visible reduced", TestNavigationManualStepClamp);
                Run("Image A4 300 DPI sizing rules", TestImageSizingRules);
                Run("Image import formats, resize, no-upscale, EXIF, corrupt & PDF", delegate { TestImageImportPipeline(tempDir); });
                Run("Image animated GIF imports first frame", delegate { TestAnimatedGifImport(tempDir); });
                Run("ProjectManager add, swap up/down, delete, empty reset", TestProjectManagerOperations);
                Run("ProjectSerializer .ltab save/load round-trip independent of source", delegate { TestLtabRoundTrip(tempDir); });
                Run("ProjectSerializer rejects corrupt & unsupported .ltab", delegate { TestLtabErrorHandling(tempDir); });
                Run("WPF MainWindow renders welcome & loaded screens cleanly", delegate { TestWpfVisualRender(tempDir, screenshotDir); });
            }
            finally
            {
                try
                {
                    if (Directory.Exists(tempDir))
                    {
                        Directory.Delete(tempDir, true);
                    }
                }
                catch
                {
                }
            }

            Console.WriteLine();
            Console.WriteLine(string.Format("Sonuc: {0} gecti, {1} kaldi.", _passed, _failed));
            return _failed == 0 ? 0 : 1;
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                _passed++;
                Console.WriteLine("[PASS] " + name);
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine("[FAIL] " + name + " -> " + ex.Message);
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception(message);
            }
        }

        private static void AssertEqual<T>(T expected, T actual, string message)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                throw new Exception(string.Format("{0} (beklenen: {1}, gercek: {2})", message, expected, actual));
            }
        }

        private static void TestSettingsDefaultsAndNormalization()
        {
            AppSettings s = new AppSettings();
            AssertEqual(3, s.VisiblePageCount, "Varsayilan gorunen sayfa 3 olmali");
            AssertEqual(2, s.PageStep, "3 gorunen sayfa icin varsayilan gecis 2 olmali");
            AssertEqual(false, s.PageStepIsManual, "Varsayilan manuel bayrak false olmali");

            s.VisiblePageCount = 99;
            s.Normalize();
            AssertEqual(4, s.VisiblePageCount, "Maksimum 4'e sinirlanmali");
            AssertEqual(2, s.PageStep, "4 sayfa icin varsayilan gecis 2 olmali");

            s.VisiblePageCount = 0;
            s.Normalize();
            AssertEqual(1, s.VisiblePageCount, "Minimum 1'e sinirlanmali");
            AssertEqual(1, s.PageStep, "1 sayfa icin varsayilan gecis 1 olmali");

            s.VisiblePageCount = 4;
            s.PageStepIsManual = true;
            s.PageStep = 4;
            s.Normalize();
            AssertEqual(3, s.PageStep, "4 sayfa gorunumunde gecis araligi en fazla 3 olmali");

            s.VisiblePageCount = 2;
            s.Normalize();
            AssertEqual(2, s.PageStep, "Gorunen sayfa azaldiginda manuel gecis yeni maksimuma dusurulmeli");
        }

        private static void TestSettingsPersistence(string tempDir)
        {
            string path = Path.Combine(tempDir, "settings.json");
            SettingsManager mgr = new SettingsManager(path);

            AppSettings s = new AppSettings();
            s.VisiblePageCount = 4;
            s.PageStep = 3;
            s.PageStepIsManual = true;
            mgr.Save(s);

            AppSettings loaded = mgr.Load();
            AssertEqual(4, loaded.VisiblePageCount, "Kaydedilen gorunen sayfa sayisi korunmali");
            AssertEqual(3, loaded.PageStep, "Kaydedilen gecis araligi korunmali");
            AssertEqual(true, loaded.PageStepIsManual, "Manuel bayragi korunmali");

            File.WriteAllText(path, "{bozuk json!!!", Encoding.UTF8);
            AppSettings fallback = mgr.Load();
            AssertEqual(3, fallback.VisiblePageCount, "Bozuk ayar dosyasi varsayilana donmeli");
        }

        private static void TestNavigationDefaultSteps()
        {
            AssertEqual(1, AppSettings.GetDefaultPageStep(1), "1 sayfa -> 1");
            AssertEqual(1, AppSettings.GetDefaultPageStep(2), "2 sayfa -> 1");
            AssertEqual(2, AppSettings.GetDefaultPageStep(3), "3 sayfa -> 2");
            AssertEqual(2, AppSettings.GetDefaultPageStep(4), "4 sayfa -> 2");
        }

        private static void TestNavigationForwardBack()
        {
            AppSettings s = new AppSettings(); // 3 gorunen, 2 adim
            NavigationController nav = new NavigationController(s);

            AssertEqual(0, nav.FirstVisibleIndex, "Baslangic 1,2,3 (index 0)");
            nav.GoNext(10);
            AssertEqual(2, nav.FirstVisibleIndex, "Bir ileri -> 3,4,5 (index 2)");
            nav.GoNext(10);
            AssertEqual(4, nav.FirstVisibleIndex, "Bir ileri -> 5,6,7 (index 4)");
            nav.GoNext(10);
            AssertEqual(6, nav.FirstVisibleIndex, "Bir ileri -> 7,8,9 (index 6)");
            nav.GoNext(10);
            AssertEqual(7, nav.FirstVisibleIndex, "Son grup 8,9,10 (index 7)");
            nav.GoNext(10);
            AssertEqual(7, nav.FirstVisibleIndex, "Sondan otesine gecmemeli");

            nav.GoPrevious(10);
            AssertEqual(5, nav.FirstVisibleIndex, "Bir geri -> 6,7,8 (index 5)");
            nav.GoFirst();
            AssertEqual(0, nav.FirstVisibleIndex, "En basa don -> index 0");
            nav.GoPrevious(10);
            AssertEqual(0, nav.FirstVisibleIndex, "Bastan onceye gecmemeli");
        }

        private static void TestNavigationLastGroup()
        {
            AppSettings s = new AppSettings(); // 3 gorunen
            NavigationController nav = new NavigationController(s);
            nav.GoLast(10);
            AssertEqual(7, nav.FirstVisibleIndex, "10 sayfada 3 gorunumde son grup 8,9,10 (index 7)");
            Assert(nav.IsPageVisible(7, 10), "Sayfa 8 gorunur olmali");
            Assert(nav.IsPageVisible(8, 10), "Sayfa 9 gorunur olmali");
            Assert(nav.IsPageVisible(9, 10), "Sayfa 10 gorunur olmali");
            Assert(!nav.IsPageVisible(6, 10), "Sayfa 7 gorunur olmamali");

            // Toplam sayfa < gorunen sayfa
            nav.GoLast(2);
            AssertEqual(0, nav.FirstVisibleIndex, "2 sayfada 3 gorunumde index 0 kalmali");
            AssertEqual(2, nav.GetEffectiveVisibleCount(2), "Efektif gorunen sayfa 2 olmali");
        }

        private static void TestNavigationSelectPage()
        {
            AppSettings s = new AppSettings(); // 3 gorunen
            NavigationController nav = new NavigationController(s);

            nav.SelectPage(7, 10); // 8. sayfa
            AssertEqual(7, nav.FirstVisibleIndex, "8. sayfaya tiklaninca 8,9,10 acilmali");

            nav.SelectPage(8, 10); // 9. sayfa
            AssertEqual(7, nav.FirstVisibleIndex, "9. sayfaya tiklaninca bos alan kalmamasi icin 8,9,10 acilmali");

            nav.SelectPage(9, 10); // 10. sayfa
            AssertEqual(7, nav.FirstVisibleIndex, "10. sayfaya tiklaninca 8,9,10 acilmali");

            nav.SelectPage(3, 10); // 4. sayfa
            AssertEqual(3, nav.FirstVisibleIndex, "4. sayfaya tiklaninca 4,5,6 acilmali");
        }

        private static void TestNavigationManualStepClamp()
        {
            AppSettings s = new AppSettings();
            NavigationController nav = new NavigationController(s);

            nav.SetVisiblePageCount(4, 10);
            AssertEqual(2, nav.PageStep, "Otomatik modda 4 -> adim 2");

            nav.SetPageStep(4);
            AssertEqual(3, nav.PageStep, "Maksimum manuel adim 3 ile sinirli olmali");

            nav.SetVisiblePageCount(2, 10);
            AssertEqual(2, nav.PageStep, "2'ye dusunce manuel adim 2'ye sinirlanmali");

            nav.SetVisiblePageCount(4, 10);
            AssertEqual(2, nav.PageStep, "Yeni sinira uyuyorsa manuel deger korunmali");

            nav.ResetPageStepToDefault();
            AssertEqual(2, nav.PageStep, "Varsayilana donunce 4 -> 2");
        }

        private static void TestImageSizingRules()
        {
            int w, h;

            // 4000 x 6000 dikey -> oran korunarak <= 2480 x 3508
            ImageService.CalculateTargetSize(4000, 6000, out w, out h);
            Assert(w <= 2480 && h <= 3508, string.Format("4000x6000 siniri asti: {0}x{1}", w, h));
            AssertEqual(2339, w, "4000x6000 genislik");
            AssertEqual(3508, h, "4000x6000 yukseklik");

            // 2480 x 3508 degismez
            ImageService.CalculateTargetSize(2480, 3508, out w, out h);
            AssertEqual(2480, w, "A4 genislik degismemeli");
            AssertEqual(3508, h, "A4 yukseklik degismemeli");

            // 1200 x 1800 buyutulmez
            ImageService.CalculateTargetSize(1200, 1800, out w, out h);
            AssertEqual(1200, w, "Kucuk gorsel buyutulmemeli (w)");
            AssertEqual(1800, h, "Kucuk gorsel buyutulmemeli (h)");

            // 3508 x 2480 yatay degismez
            ImageService.CalculateTargetSize(3508, 2480, out w, out h);
            AssertEqual(3508, w, "Yatay A4 genislik degismemeli");
            AssertEqual(2480, h, "Yatay A4 yukseklik degismemeli");

            // 6000 x 4000 yatay -> oran korunarak <= 3508 x 2480
            ImageService.CalculateTargetSize(6000, 4000, out w, out h);
            AssertEqual(3508, w, "6000x4000 genislik");
            AssertEqual(2339, h, "6000x4000 yukseklik");
        }

        private static string CreateSampleTabImage(string path, int width, int height, ImageFormat format, int pageNum, ushort exifOrientation)
        {
            using (Bitmap bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format24bppRgb))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(System.Drawing.Color.FromArgb(248, 246, 240));

                // Baslik
                using (Font titleFont = new Font("Segoe UI", Math.Max(14f, width * 0.045f), System.Drawing.FontStyle.Bold))
                using (System.Drawing.Brush darkBrush = new SolidBrush(System.Drawing.Color.FromArgb(30, 32, 38)))
                using (System.Drawing.Brush accentBrush = new SolidBrush(System.Drawing.Color.FromArgb(130, 130, 130)))
                {
                    g.DrawString(string.Format("Gitar Tab — Sayfa {0}", pageNum), titleFont, darkBrush, width * 0.08f, height * 0.06f);
                    using (Font subFont = new Font("Segoe UI", Math.Max(9f, width * 0.021f), System.Drawing.FontStyle.Regular))
                    {
                        g.DrawString("Standart Akort: E A D G B E   |   Tempo: 120 BPM", subFont, accentBrush, width * 0.08f, height * 0.11f);
                    }
                }

                // 6 telli gitar tab cizgileri
                using (System.Drawing.Pen linePen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(65, 68, 76), Math.Max(1f, width * 0.002f)))
                using (System.Drawing.Pen barPen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(40, 42, 48), Math.Max(1.5f, width * 0.003f)))
                using (Font fretFont = new Font("Consolas", Math.Max(8f, width * 0.02f), System.Drawing.FontStyle.Bold))
                using (System.Drawing.Brush fretBrush = new SolidBrush(System.Drawing.Color.FromArgb(22, 24, 30)))
                using (System.Drawing.Brush bgBrush = new SolidBrush(System.Drawing.Color.FromArgb(248, 246, 240)))
                {
                    string[] strings = new string[] { "e", "B", "G", "D", "A", "E" };
                    int staffCount = 5;
                    float staffStartY = height * 0.18f;
                    float staffGap = height * 0.155f;
                    float lineGap = height * 0.017f;
                    float leftX = width * 0.10f;
                    float rightX = width * 0.92f;

                    Random rng = new Random(pageNum * 1337);
                    string[] frets = new string[] { "0", "2", "3", "5", "7", "8", "10", "12" };

                    for (int s = 0; s < staffCount; s++)
                    {
                        float topY = staffStartY + s * staffGap;
                        for (int l = 0; l < 6; l++)
                        {
                            float ly = topY + l * lineGap;
                            g.DrawLine(linePen, leftX, ly, rightX, ly);
                            g.DrawString(strings[l], fretFont, fretBrush, leftX - width * 0.035f, ly - lineGap * 0.55f);
                        }

                        // Olcu cizgileri
                        for (int m = 0; m <= 2; m++)
                        {
                            float bx = leftX + (rightX - leftX) * (m / 2.0f);
                            g.DrawLine(barPen, bx, topY, bx, topY + 5 * lineGap);
                        }

                        // Nota sayilari
                        for (int n = 0; n < 12; n++)
                        {
                            float nx = leftX + width * 0.035f + n * ((rightX - leftX - width * 0.07f) / 11f);
                            int stringIdx = rng.Next(0, 6);
                            float ny = topY + stringIdx * lineGap;
                            string fret = frets[rng.Next(0, frets.Length)];
                            float boxW = width * 0.032f;
                            float boxH = lineGap * 0.9f;
                            g.FillRectangle(bgBrush, nx - boxW * 0.35f, ny - boxH * 0.45f, boxW, boxH);
                            g.DrawString(fret, fretFont, fretBrush, nx - boxW * 0.25f, ny - boxH * 0.52f);
                        }
                    }
                }

                // Alt sayfa numarasi
                using (Font footerFont = new Font("Segoe UI", Math.Max(9f, width * 0.02f)))
                using (System.Drawing.Brush footerBrush = new SolidBrush(System.Drawing.Color.FromArgb(110, 114, 122)))
                {
                    g.DrawString(pageNum.ToString(), footerFont, footerBrush, width * 0.49f, height * 0.945f);
                }

                if (exifOrientation > 1 && format == ImageFormat.Jpeg)
                {
                    PropertyItem prop = (PropertyItem)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(PropertyItem));
                    prop.Id = 0x0112;
                    prop.Type = 3;
                    prop.Len = 2;
                    prop.Value = BitConverter.GetBytes(exifOrientation);
                    bmp.SetPropertyItem(prop);
                }

                bmp.Save(path, format);
            }
            return path;
        }

        private static void TestImageImportPipeline(string tempDir)
        {
            ImageService svc = new ImageService();

            string bigPng = CreateSampleTabImage(Path.Combine(tempDir, "big.png"), 3000, 4500, ImageFormat.Png, 1, 1);
            string smallJpg = CreateSampleTabImage(Path.Combine(tempDir, "small.jpg"), 800, 1100, ImageFormat.Jpeg, 2, 1);
            string bmpFile = CreateSampleTabImage(Path.Combine(tempDir, "sample.bmp"), 900, 1200, ImageFormat.Bmp, 3, 1);
            string tifFile = CreateSampleTabImage(Path.Combine(tempDir, "sample.tif"), 900, 1200, ImageFormat.Tiff, 4, 1);
            string rotatedJpg = CreateSampleTabImage(Path.Combine(tempDir, "rot90.jpg"), 1200, 800, ImageFormat.Jpeg, 5, 6);
            string corruptFile = Path.Combine(tempDir, "corrupt.jpg");
            File.WriteAllBytes(corruptFile, new byte[] { 1, 2, 3, 4, 5, 6, 7 });
            string pdfFile = Path.Combine(tempDir, "doc.pdf");
            File.WriteAllBytes(pdfFile, Encoding.ASCII.GetBytes("%PDF-1.4 dummy"));

            long origSmallLen = new FileInfo(smallJpg).Length;

            ImageImportBatchResult result = svc.ImportFiles(new string[]
            {
                bigPng, smallJpg, bmpFile, tifFile, rotatedJpg, corruptFile, pdfFile
            });

            AssertEqual(5, result.Pages.Count, "5 gecerli gorsel ice aktarilmali");
            AssertEqual(2, result.Errors.Count, "2 hatali dosya (corrupt + pdf) raporlanmali");

            // Buyuk gorsel kucultuldu mu?
            Assert(result.Pages[0].Width <= 2480 && result.Pages[0].Height <= 3508, "Buyuk PNG A4 sinirina kucultulmeli");
            AssertEqual(2339, result.Pages[0].Width, "3000x4500 -> 2339 genislik");
            AssertEqual(3508, result.Pages[0].Height, "3000x4500 -> 3508 yukseklik");

            // Kucuk gorsel buyutulmedi mi?
            AssertEqual(800, result.Pages[1].Width, "Kucuk JPG buyutulmemeli (w)");
            AssertEqual(1100, result.Pages[1].Height, "Kucuk JPG buyutulmemeli (h)");

            // Orijinal dosya degismedi mi?
            AssertEqual(origSmallLen, new FileInfo(smallJpg).Length, "Orijinal dosya degistirilmemeli");

            // EXIF 6 (90 derece saat yonu): 1200x800 -> 800x1200 olmali!
            AssertEqual(800, result.Pages[4].Width, "EXIF orientation 6 uygulandiktan sonra genislik 800 olmali");
            AssertEqual(1200, result.Pages[4].Height, "EXIF orientation 6 uygulandiktan sonra yukseklik 1200 olmali");
        }

        private static void TestAnimatedGifImport(string tempDir)
        {
            string gifPath = CreateSampleTabImage(Path.Combine(tempDir, "sample.gif"), 600, 800, ImageFormat.Gif, 1, 1);
            ImageService svc = new ImageService();
            string err;
            PageItem page = svc.ImportSingleFile(gifPath, out err);
            Assert(page != null, "GIF ice aktarilmali: " + err);
            AssertEqual(600, page.Width, "GIF genislik korunmali");
            AssertEqual(800, page.Height, "GIF yukseklik korunmali");
        }

        private static void TestProjectManagerOperations()
        {
            ProjectManager pm = new ProjectManager();
            List<PageItem> pages = new List<PageItem>();
            for (int i = 1; i <= 3; i++)
            {
                PageItem p = new PageItem();
                p.OriginalFileName = "p" + i + ".jpg";
                pages.Add(p);
            }

            pm.SetNewProject(pages, "Test");
            Assert(pm.IsDirty, "Yeni icerikten sonra IsDirty true olmali");
            Assert(!pm.MovePageUp(0), "Ilk sayfa yukari tasinamamali");
            Assert(!pm.MovePageDown(2), "Son sayfa asagi tasinamamali");

            Assert(pm.MovePageDown(0), "Ilk sayfa asagi tasinabilmeli");
            AssertEqual("p2.jpg", pm.CurrentProject.Pages[0].OriginalFileName, "Yer degistirme sonrasi index 0 -> p2");
            AssertEqual("p1.jpg", pm.CurrentProject.Pages[1].OriginalFileName, "Yer degistirme sonrasi index 1 -> p1");

            Assert(pm.MovePageUp(2), "Son sayfa yukari tasinabilmeli");
            AssertEqual("p3.jpg", pm.CurrentProject.Pages[1].OriginalFileName, "Index 1 -> p3");

            Assert(pm.DeletePage(0), "Sayfa silinebilmeli");
            AssertEqual(2, pm.PageCount, "2 sayfa kalmali");
            Assert(pm.DeletePage(0), "Sayfa silinebilmeli");
            Assert(pm.DeletePage(0), "Son sayfa silinebilmeli");
            Assert(!pm.HasProject, "Son sayfa silinince bos duruma donmeli");
        }

        private static void TestLtabRoundTrip(string tempDir)
        {
            string img1 = CreateSampleTabImage(Path.Combine(tempDir, "src1.png"), 700, 990, ImageFormat.Png, 1, 1);
            string img2 = CreateSampleTabImage(Path.Combine(tempDir, "src2.jpg"), 700, 990, ImageFormat.Jpeg, 2, 1);

            ImageService svc = new ImageService();
            ImageImportBatchResult batch = svc.ImportFiles(new string[] { img1, img2 });
            AssertEqual(2, batch.Pages.Count, "2 gorsel hazirlanmali");

            Project proj = new Project();
            proj.Name = "Akustik Parca";
            proj.Pages.AddRange(batch.Pages);

            ProjectSerializer serializer = new ProjectSerializer(svc);
            string savedPath = Path.Combine(tempDir, "akustik.ltab");
            serializer.Save(proj, savedPath, 1);

            Assert(File.Exists(savedPath), ".ltab dosyasi olusturulmali");
            Assert(!proj.IsDirty, "Kayit sonrasi IsDirty false olmali");

            // Kaynak gorselleri sil ve .ltab dosyasini baska klasore tasi
            File.Delete(img1);
            File.Delete(img2);
            string movedDir = Path.Combine(tempDir, "moved");
            Directory.CreateDirectory(movedDir);
            string movedPath = Path.Combine(movedDir, "tasinmis.ltab");
            File.Move(savedPath, movedPath);

            Project reopened = serializer.Load(movedPath);
            AssertEqual(2, reopened.Pages.Count, "Acilan projede 2 sayfa olmali");
            AssertEqual("src1.png", reopened.Pages[0].OriginalFileName, "Ilk sayfa sirasi korunmali");
            AssertEqual("src2.jpg", reopened.Pages[1].OriginalFileName, "Ikinci sayfa sirasi korunmali");
            AssertEqual(1, reopened.LastFirstVisibleIndex, "Oturum index bilgisi korunmali");
            Assert(reopened.Pages[0].FullImage != null, "Gorsel byte'lardan decode edilmeli");
            Assert(reopened.Pages[0].Thumbnail != null, "Thumbnail olusturulmali");
        }

        private static void TestLtabErrorHandling(string tempDir)
        {
            ProjectSerializer serializer = new ProjectSerializer(new ImageService());

            string badZip = Path.Combine(tempDir, "bad.ltab");
            File.WriteAllText(badZip, "not a zip file");
            bool threwBad = false;
            try { serializer.Load(badZip); } catch (InvalidDataException) { threwBad = true; }
            Assert(threwBad, "Bozuk .ltab InvalidDataException firlatmali");

            string badVer = Path.Combine(tempDir, "future.ltab");
            using (FileStream fs = new FileStream(badVer, FileMode.Create))
            using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                ZipArchiveEntry e = zip.CreateEntry("manifest.json");
                using (StreamWriter sw = new StreamWriter(e.Open(), Encoding.UTF8))
                {
                    sw.Write("{\"format\":\"LeTab\",\"format_version\":99,\"project_name\":\"Gelecek\",\"pages\":[]}");
                }
            }
            bool threwVer = false;
            try { serializer.Load(badVer); } catch (NotSupportedException) { threwVer = true; }
            Assert(threwVer, "Desteklenmeyen surum NotSupportedException firlatmali");
        }

        private static void TestWpfVisualRender(string tempDir, string screenshotDir)
        {
            // Application kaynaklarini yukle (DarkTheme.xaml)
            if (Application.Current == null)
            {
                App app = new App();
                app.InitializeComponent();
            }

            MainWindow win = new MainWindow();
            win.Width = 1280;
            win.Height = 800;

            // Ekran disinda acilis ekranini render et
            RenderWindowToPng(win, Path.Combine(screenshotDir, "letab_welcome.png"));

            // 10 sayfalik ornek proje olustur ve 8, 9, 10 yerine once 1, 2, 3 gorunumunu cek
            ImageService svc = new ImageService();
            Project sample = new Project();
            sample.Name = "Akustik Egzersizler";
            for (int i = 1; i <= 10; i++)
            {
                string imgPath = CreateSampleTabImage(Path.Combine(tempDir, string.Format("tab_{0:D2}.png", i)), 900, 1272, ImageFormat.Png, i, 1);
                string err;
                PageItem page = svc.ImportSingleFile(imgPath, out err);
                Assert(page != null, "Ornek sayfa olusturulamadi: " + err);
                sample.Pages.Add(page);
            }

            win.LoadProjectForPreview(sample, 0);
            RenderWindowToPng(win, Path.Combine(screenshotDir, "letab_viewer_123.png"));

            win.LoadProjectForPreview(sample, 7);
            RenderWindowToPng(win, Path.Combine(screenshotDir, "letab_viewer_8910.png"));

            win.Close();
        }

        private static void RenderWindowToPng(Window window, string outputPath)
        {
            FrameworkElement root = window.Content as FrameworkElement;
            Assert(root != null, "Pencere icerigi bos olmamali");

            int w = (int)window.Width;
            int h = (int)window.Height;
            root.Measure(new System.Windows.Size(w, h));
            root.Arrange(new Rect(0, 0, w, h));
            root.UpdateLayout();

            // Layout sonrasi ek bir render guncellemesi (PageViewport Canvas.ActualWidth ve thumbnail scroll icin)
            root.Measure(new System.Windows.Size(w, h));
            root.Arrange(new Rect(0, 0, w, h));
            root.UpdateLayout();
            System.Windows.Threading.DispatcherFrame frame = new System.Windows.Threading.DispatcherFrame();
            System.Windows.Threading.Dispatcher.CurrentDispatcher.BeginInvoke(
                System.Windows.Threading.DispatcherPriority.Background,
                new Action(delegate { frame.Continue = false; }));
            System.Windows.Threading.Dispatcher.PushFrame(frame);
            root.Measure(new System.Windows.Size(w, h));
            root.Arrange(new Rect(0, 0, w, h));
            root.UpdateLayout();

            RenderTargetBitmap rtb = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(root);

            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));
            using (FileStream fs = new FileStream(outputPath, FileMode.Create))
            {
                encoder.Save(fs);
            }
        }
    }
}
