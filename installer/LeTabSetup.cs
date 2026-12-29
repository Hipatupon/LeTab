using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("LeTab Setup")]
[assembly: AssemblyDescription("LeTab Windows Setup Wizard")]
[assembly: AssemblyCompany("Hipatupon")]
[assembly: AssemblyProduct("LeTab")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace LeTab.Setup
{
    public class SetupLang
    {
        public string Code;
        public string Name;
        public string WindowTitle;
        public string HeaderTitle;
        public string HeaderSub;
        public string LanguageLabel;
        public string AiNotice;
        public string InstallFolderLabel;
        public string BrowseBtn;
        public string DesktopCheck;
        public string StartMenuCheck;
        public string AssocCheck;
        public string StatusHint;
        public string InstallingText;
        public string DoneTitle;
        public string DoneBody;
        public string LaunchCheck;
        public string CancelBtn;
        public string InstallBtn;
        public string FinishBtn;
        public string UninstallConfirm;
        public string UninstallDone;

        public override string ToString()
        {
            return Name;
        }
    }

    public static class Program
    {
        public const string AppName = "LeTab";
        public const string AppVersion = "1.0.0";
        public const string UninstallRegPath = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\LeTab";

        public static readonly List<SetupLang> Languages = BuildLanguages();

        private static List<SetupLang> BuildLanguages()
        {
            List<SetupLang> list = new List<SetupLang>();

            list.Add(new SetupLang {
                Code = "en", Name = "English",
                WindowTitle = "LeTab Setup — v" + AppVersion,
                HeaderTitle = "LeTab Setup",
                HeaderSub = "Guitar tab viewer • Version " + AppVersion,
                LanguageLabel = "Language:",
                AiNotice = "(translations made with AI)",
                InstallFolderLabel = "Install location:",
                BrowseBtn = "Browse...",
                DesktopCheck = "Create a desktop shortcut",
                StartMenuCheck = "Add to Start menu",
                AssocCheck = "Associate .ltab files with LeTab",
                StatusHint = "No administrator rights required (installs for current user).",
                InstallingText = "Installing, please wait...",
                DoneTitle = "Installation complete!",
                DoneBody = "LeTab has been installed successfully.\nYou can uninstall it anytime from Start menu or Windows Settings > Apps.",
                LaunchCheck = "Launch LeTab now",
                CancelBtn = "Cancel", InstallBtn = "Install", FinishBtn = "Finish",
                UninstallConfirm = "LeTab will be removed from your computer. Continue?\n\n(Your saved .ltab projects will not be deleted.)",
                UninstallDone = "LeTab has been uninstalled successfully."
            });

            list.Add(new SetupLang {
                Code = "tr", Name = "Türkçe",
                WindowTitle = "LeTab Kurulum — v" + AppVersion,
                HeaderTitle = "LeTab Kurulum",
                HeaderSub = "Gitar tabı görüntüleyici • Sürüm " + AppVersion,
                LanguageLabel = "Dil:",
                AiNotice = "(çeviriler AI ile yapılmıştır)",
                InstallFolderLabel = "Kurulum klasörü:",
                BrowseBtn = "Gözat...",
                DesktopCheck = "Masaüstü kısayolu oluştur",
                StartMenuCheck = "Başlat menüsüne ekle",
                AssocCheck = ".ltab dosyalarını LeTab ile ilişkilendir",
                StatusHint = "Yönetici izni gerektirmez (aktif kullanıcı için kurulur).",
                InstallingText = "Kuruluyor, lütfen bekleyin...",
                DoneTitle = "Kurulum tamamlandı!",
                DoneBody = "LeTab bilgisayarınıza başarıyla kuruldu.\nİstediğiniz zaman Başlat menüsünden veya Ayarlar > Uygulamalar bölümünden kaldırabilirsiniz.",
                LaunchCheck = "LeTab'ı şimdi başlat",
                CancelBtn = "İptal", InstallBtn = "Kur", FinishBtn = "Bitir",
                UninstallConfirm = "LeTab bilgisayarınızdan kaldırılacak. Devam etmek istiyor musunuz?\n\n(Kaydettiğiniz .ltab projeleri silinmez.)",
                UninstallDone = "LeTab başarıyla kaldırıldı."
            });

            list.Add(new SetupLang {
                Code = "es", Name = "Español",
                WindowTitle = "Instalación de LeTab — v" + AppVersion,
                HeaderTitle = "Instalación de LeTab",
                HeaderSub = "Visor de tablaturas de guitarra • Versión " + AppVersion,
                LanguageLabel = "Idioma:",
                AiNotice = "(traducciones hechas con IA)",
                InstallFolderLabel = "Carpeta de instalación:",
                BrowseBtn = "Examinar...",
                DesktopCheck = "Crear acceso directo en el escritorio",
                StartMenuCheck = "Añadir al menú Inicio",
                AssocCheck = "Asociar archivos .ltab con LeTab",
                StatusHint = "No requiere permisos de administrador (usuario actual).",
                InstallingText = "Instalando, por favor espere...",
                DoneTitle = "¡Instalación completada!",
                DoneBody = "LeTab se ha instalado correctamente.\nPuede desinstalarlo en cualquier momento desde Inicio o Configuración > Aplicaciones.",
                LaunchCheck = "Iniciar LeTab ahora",
                CancelBtn = "Cancelar", InstallBtn = "Instalar", FinishBtn = "Finalizar",
                UninstallConfirm = "LeTab se eliminará de su equipo. ¿Continuar?\n\n(Sus proyectos .ltab no se eliminarán.)",
                UninstallDone = "LeTab se ha desinstalado correctamente."
            });

            list.Add(new SetupLang {
                Code = "de", Name = "Deutsch",
                WindowTitle = "LeTab Setup — v" + AppVersion,
                HeaderTitle = "LeTab Installation",
                HeaderSub = "Gitarren-Tab-Viewer • Version " + AppVersion,
                LanguageLabel = "Sprache:",
                AiNotice = "(Übersetzungen mit KI erstellt)",
                InstallFolderLabel = "Installationsordner:",
                BrowseBtn = "Durchsuchen...",
                DesktopCheck = "Desktop-Verknüpfung erstellen",
                StartMenuCheck = "Zum Startmenü hinzufügen",
                AssocCheck = ".ltab-Dateien mit LeTab verknüpfen",
                StatusHint = "Keine Administratorrechte erforderlich (aktueller Benutzer).",
                InstallingText = "Wird installiert, bitte warten...",
                DoneTitle = "Installation abgeschlossen!",
                DoneBody = "LeTab wurde erfolgreich installiert.\nDeinstallation jederzeit über das Startmenü oder Einstellungen > Apps möglich.",
                LaunchCheck = "LeTab jetzt starten",
                CancelBtn = "Abbrechen", InstallBtn = "Installieren", FinishBtn = "Fertig",
                UninstallConfirm = "LeTab wird von Ihrem Computer entfernt. Fortfahren?\n\n(Ihre .ltab-Projekte bleiben erhalten.)",
                UninstallDone = "LeTab wurde erfolgreich entfernt."
            });

            list.Add(new SetupLang {
                Code = "fr", Name = "Français",
                WindowTitle = "Installation de LeTab — v" + AppVersion,
                HeaderTitle = "Installation de LeTab",
                HeaderSub = "Visionneuse de tablatures • Version " + AppVersion,
                LanguageLabel = "Langue :",
                AiNotice = "(traductions faites par IA)",
                InstallFolderLabel = "Dossier d'installation :",
                BrowseBtn = "Parcourir...",
                DesktopCheck = "Créer un raccourci sur le bureau",
                StartMenuCheck = "Ajouter au menu Démarrer",
                AssocCheck = "Associer les fichiers .ltab à LeTab",
                StatusHint = "Aucun droit administrateur requis (utilisateur actuel).",
                InstallingText = "Installation en cours, veuillez patienter...",
                DoneTitle = "Installation terminée !",
                DoneBody = "LeTab a été installé avec succès.\nDésinstallation possible depuis le menu Démarrer ou Paramètres > Applications.",
                LaunchCheck = "Lancer LeTab maintenant",
                CancelBtn = "Annuler", InstallBtn = "Installer", FinishBtn = "Terminer",
                UninstallConfirm = "LeTab va être supprimé de votre ordinateur. Continuer ?\n\n(Vos projets .ltab ne seront pas supprimés.)",
                UninstallDone = "LeTab a été désinstallé avec succès."
            });

            list.Add(new SetupLang {
                Code = "it", Name = "Italiano",
                WindowTitle = "Installazione di LeTab — v" + AppVersion,
                HeaderTitle = "Installazione di LeTab",
                HeaderSub = "Visualizzatore di tablature • Versione " + AppVersion,
                LanguageLabel = "Lingua:",
                AiNotice = "(traduzioni fatte con IA)",
                InstallFolderLabel = "Cartella di installazione:",
                BrowseBtn = "Sfoglia...",
                DesktopCheck = "Crea collegamento sul desktop",
                StartMenuCheck = "Aggiungi al menu Start",
                AssocCheck = "Associa i file .ltab a LeTab",
                StatusHint = "Non richiede permessi di amministratore (utente corrente).",
                InstallingText = "Installazione in corso, attendere...",
                DoneTitle = "Installazione completata!",
                DoneBody = "LeTab è stato installato con successo.\nDisinstallabile dal menu Start o da Impostazioni > App.",
                LaunchCheck = "Avvia LeTab ora",
                CancelBtn = "Annulla", InstallBtn = "Installa", FinishBtn = "Fine",
                UninstallConfirm = "LeTab verrà rimosso dal computer. Continuare?\n\n(I progetti .ltab non verranno eliminati.)",
                UninstallDone = "LeTab è stato disinstallato con successo."
            });

            list.Add(new SetupLang {
                Code = "pt", Name = "Português",
                WindowTitle = "Instalação do LeTab — v" + AppVersion,
                HeaderTitle = "Instalação do LeTab",
                HeaderSub = "Visualizador de tablaturas • Versão " + AppVersion,
                LanguageLabel = "Idioma:",
                AiNotice = "(traduções feitas com IA)",
                InstallFolderLabel = "Pasta de instalação:",
                BrowseBtn = "Procurar...",
                DesktopCheck = "Criar atalho na área de trabalho",
                StartMenuCheck = "Adicionar ao menu Iniciar",
                AssocCheck = "Associar arquivos .ltab ao LeTab",
                StatusHint = "Não requer privilégios de administrador (usuário atual).",
                InstallingText = "Instalando, aguarde...",
                DoneTitle = "Instalação concluída!",
                DoneBody = "O LeTab foi instalado com sucesso.\nVocê pode desinstalar pelo menu Iniciar ou Configurações > Aplicativos.",
                LaunchCheck = "Iniciar LeTab agora",
                CancelBtn = "Cancelar", InstallBtn = "Instalar", FinishBtn = "Concluir",
                UninstallConfirm = "O LeTab será removido do computador. Continuar?\n\n(Seus projetos .ltab não serão apagados.)",
                UninstallDone = "O LeTab foi desinstalado com sucesso."
            });

            list.Add(new SetupLang {
                Code = "ru", Name = "Русский",
                WindowTitle = "Установка LeTab — v" + AppVersion,
                HeaderTitle = "Установка LeTab",
                HeaderSub = "Просмотр гитарных табов • Версия " + AppVersion,
                LanguageLabel = "Язык:",
                AiNotice = "(переводы сделаны ИИ)",
                InstallFolderLabel = "Папка установки:",
                BrowseBtn = "Обзор...",
                DesktopCheck = "Создать ярлык на рабочем столе",
                StartMenuCheck = "Добавить в меню «Пуск»",
                AssocCheck = "Связать файлы .ltab с LeTab",
                StatusHint = "Права администратора не требуются (текущий пользователь).",
                InstallingText = "Установка, подождите...",
                DoneTitle = "Установка завершена!",
                DoneBody = "LeTab успешно установлен.\nУдалить можно через меню «Пуск» или Параметры > Приложения.",
                LaunchCheck = "Запустить LeTab сейчас",
                CancelBtn = "Отмена", InstallBtn = "Установить", FinishBtn = "Готово",
                UninstallConfirm = "LeTab будет удалён с компьютера. Продолжить?\n\n(Ваши проекты .ltab сохранятся.)",
                UninstallDone = "LeTab успешно удалён."
            });

            list.Add(new SetupLang {
                Code = "ja", Name = "日本語",
                WindowTitle = "LeTab セットアップ — v" + AppVersion,
                HeaderTitle = "LeTab セットアップ",
                HeaderSub = "ギタータブビューアー • バージョン " + AppVersion,
                LanguageLabel = "言語:",
                AiNotice = "(翻訳はAIによって作成されています)",
                InstallFolderLabel = "インストール先:",
                BrowseBtn = "参照...",
                DesktopCheck = "デスクトップにショートカットを作成",
                StartMenuCheck = "スタートメニューに追加",
                AssocCheck = ".ltab ファイルを LeTab に関連付ける",
                StatusHint = "管理者権限は不要です（現在のユーザーにインストール）。",
                InstallingText = "インストールしています...",
                DoneTitle = "インストールが完了しました！",
                DoneBody = "LeTab は正常にインストールされました。\nスタートメニューまたは Windows 設定 > アプリからアンインストールできます。",
                LaunchCheck = "今すぐ LeTab を起動する",
                CancelBtn = "キャンセル", InstallBtn = "インストール", FinishBtn = "完了",
                UninstallConfirm = "LeTab をアンインストールします。続行しますか？\n\n（保存済みの .ltab プロジェクトは削除されません。）",
                UninstallDone = "LeTab をアンインストールしました。"
            });

            list.Add(new SetupLang {
                Code = "ko", Name = "한국어",
                WindowTitle = "LeTab 설치 — v" + AppVersion,
                HeaderTitle = "LeTab 설치",
                HeaderSub = "기타 타브 뷰어 • 버전 " + AppVersion,
                LanguageLabel = "언어:",
                AiNotice = "(번역은 AI로 작성되었습니다)",
                InstallFolderLabel = "설치 위치:",
                BrowseBtn = "찾아보기...",
                DesktopCheck = "바탕 화면 바로 가기 만들기",
                StartMenuCheck = "시작 메뉴에 추가",
                AssocCheck = ".ltab 파일을 LeTab과 연결",
                StatusHint = "관리자 권한이 필요하지 않습니다 (현재 사용자용).",
                InstallingText = "설치 중입니다...",
                DoneTitle = "설치 완료!",
                DoneBody = "LeTab이 성공적으로 설치되었습니다.\n시작 메뉴 또는 설정 > 앱에서 언제든 제거할 수 있습니다.",
                LaunchCheck = "지금 LeTab 실행",
                CancelBtn = "취소", InstallBtn = "설치", FinishBtn = "완료",
                UninstallConfirm = "LeTab을 제거하시겠습니까?\n\n(저장된 .ltab 프로젝트는 삭제되지 않습니다.)",
                UninstallDone = "LeTab이 제거되었습니다."
            });

            list.Add(new SetupLang {
                Code = "zh", Name = "中文 (简体)",
                WindowTitle = "LeTab 安装 — v" + AppVersion,
                HeaderTitle = "LeTab 安装程序",
                HeaderSub = "吉他谱查看器 • 版本 " + AppVersion,
                LanguageLabel = "语言:",
                AiNotice = "（翻译由 AI 生成）",
                InstallFolderLabel = "安装目录:",
                BrowseBtn = "浏览...",
                DesktopCheck = "创建桌面快捷方式",
                StartMenuCheck = "添加到开始菜单",
                AssocCheck = "将 .ltab 文件关联到 LeTab",
                StatusHint = "无需管理员权限（仅为当前用户安装）。",
                InstallingText = "正在安装，请稍候...",
                DoneTitle = "安装完成！",
                DoneBody = "LeTab 已成功安装。\n您可以随时通过开始菜单或设置 > 应用卸载。",
                LaunchCheck = "立即启动 LeTab",
                CancelBtn = "取消", InstallBtn = "安装", FinishBtn = "完成",
                UninstallConfirm = "确定要卸载 LeTab 吗？\n\n（已保存的 .ltab 项目不会被删除。）",
                UninstallDone = "LeTab 已成功卸载。"
            });

            list.Add(new SetupLang {
                Code = "pl", Name = "Polski",
                WindowTitle = "Instalator LeTab — v" + AppVersion,
                HeaderTitle = "Instalacja LeTab",
                HeaderSub = "Przeglądarka tabulatur gitarowych • Wersja " + AppVersion,
                LanguageLabel = "Język:",
                AiNotice = "(tłumaczenia wykonane przez AI)",
                InstallFolderLabel = "Folder instalacji:",
                BrowseBtn = "Przeglądaj...",
                DesktopCheck = "Utwórz skrót na pulpicie",
                StartMenuCheck = "Dodaj do menu Start",
                AssocCheck = "Skojarz pliki .ltab z LeTab",
                StatusHint = "Nie wymaga uprawnień administratora (bieżący użytkownik).",
                InstallingText = "Instalowanie, proszę czekać...",
                DoneTitle = "Instalacja zakończona!",
                DoneBody = "LeTab został pomyślnie zainstalowany.\nMożesz go odinstalować z menu Start lub Ustawienia > Aplikacje.",
                LaunchCheck = "Uruchom LeTab teraz",
                CancelBtn = "Anuluj", InstallBtn = "Zainstaluj", FinishBtn = "Zakończ",
                UninstallConfirm = "LeTab zostanie usunięty z komputera. Kontynuować?\n\n(Pliki projektów .ltab nie zostaną usunięte.)",
                UninstallDone = "LeTab został pomyślnie odinstalowany."
            });

            list.Add(new SetupLang {
                Code = "nl", Name = "Nederlands",
                WindowTitle = "LeTab Installatie — v" + AppVersion,
                HeaderTitle = "LeTab Installatie",
                HeaderSub = "Gitaartab-viewer • Versie " + AppVersion,
                LanguageLabel = "Taal:",
                AiNotice = "(vertalingen gemaakt met AI)",
                InstallFolderLabel = "Installatiemap:",
                BrowseBtn = "Bladeren...",
                DesktopCheck = "Bureaublad-snelkoppeling maken",
                StartMenuCheck = "Toevoegen aan menu Start",
                AssocCheck = ".ltab-bestanden koppelen aan LeTab",
                StatusHint = "Geen beheerdersrechten vereist (huidige gebruiker).",
                InstallingText = "Bezig met installeren...",
                DoneTitle = "Installatie voltooid!",
                DoneBody = "LeTab is succesvol geïnstalleerd.\nVerwijderen kan via Start of Instellingen > Apps.",
                LaunchCheck = "LeTab nu starten",
                CancelBtn = "Annuleren", InstallBtn = "Installeren", FinishBtn = "Voltooien",
                UninstallConfirm = "LeTab wordt verwijderd. Doorgaan?\n\n(Uw .ltab-projecten blijven bewaard.)",
                UninstallDone = "LeTab is verwijderd."
            });

            return list;
        }

        public static SetupLang FindLanguage(string code)
        {
            if (!string.IsNullOrWhiteSpace(code))
            {
                foreach (SetupLang lang in Languages)
                {
                    if (string.Equals(lang.Code, code, StringComparison.OrdinalIgnoreCase))
                    {
                        return lang;
                    }
                }
            }
            return Languages[0]; // English default
        }

        [STAThread]
        public static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool uninstallMode = false;
            bool silentMode = false;
            string customDir = null;
            string langCode = "en";

            string exeName = Path.GetFileName(Application.ExecutablePath);
            if (string.Equals(exeName, "Uninstall.exe", StringComparison.OrdinalIgnoreCase))
            {
                uninstallMode = true;
            }

            foreach (string arg in args)
            {
                if (string.Equals(arg, "--uninstall", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(arg, "/uninstall", StringComparison.OrdinalIgnoreCase))
                {
                    uninstallMode = true;
                }
                else if (string.Equals(arg, "/SILENT", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(arg, "--silent", StringComparison.OrdinalIgnoreCase))
                {
                    silentMode = true;
                }
                else if (arg.StartsWith("/DIR=", StringComparison.OrdinalIgnoreCase))
                {
                    customDir = arg.Substring(5).Trim('"');
                }
                else if (arg.StartsWith("/LANG=", StringComparison.OrdinalIgnoreCase))
                {
                    langCode = arg.Substring(6).Trim('"');
                }
            }

            if (uninstallMode)
            {
                return RunUninstall(silentMode);
            }

            if (silentMode)
            {
                string dir = string.IsNullOrWhiteSpace(customDir) ? GetDefaultInstallDir() : customDir;
                try
                {
                    PerformInstall(dir, langCode, true, true, true);
                    return 0;
                }
                catch
                {
                    return 1;
                }
            }

            Application.Run(new SetupForm(customDir, langCode));
            return 0;
        }

        public static string GetDefaultInstallDir()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(localAppData, "Programs", AppName);
        }

        public static Stream GetEmbeddedResource(string resourceName)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            return asm.GetManifestResourceStream(resourceName);
        }

        public static void ExtractResourceToFile(string resourceName, string targetPath)
        {
            using (Stream stream = GetEmbeddedResource(resourceName))
            {
                if (stream == null)
                {
                    throw new InvalidOperationException("Missing embedded resource: " + resourceName);
                }
                using (FileStream fs = new FileStream(targetPath, FileMode.Create, FileAccess.Write))
                {
                    stream.CopyTo(fs);
                }
            }
        }

        public static void StopRunningApp()
        {
            try
            {
                Process[] procs = Process.GetProcessesByName("LeTab");
                foreach (Process p in procs)
                {
                    try
                    {
                        if (!p.HasExited)
                        {
                            p.CloseMainWindow();
                            if (!p.WaitForExit(1500))
                            {
                                p.Kill();
                                p.WaitForExit(1500);
                            }
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }

        public static void PerformInstall(string installDir, string languageCode, bool createDesktopShortcut, bool createStartMenuShortcut, bool associateLtab)
        {
            if (string.IsNullOrWhiteSpace(installDir))
            {
                throw new ArgumentException("Please select a valid install folder.");
            }

            StopRunningApp();

            if (!Directory.Exists(installDir))
            {
                Directory.CreateDirectory(installDir);
            }

            string exePath = Path.Combine(installDir, "LeTab.exe");
            string icoPath = Path.Combine(installDir, "letab.ico");
            string uninstallPath = Path.Combine(installDir, "Uninstall.exe");

            ExtractResourceToFile("LeTab.exe", exePath);
            ExtractResourceToFile("letab.ico", icoPath);

            string selfPath = Application.ExecutablePath;
            if (!string.Equals(Path.GetFullPath(selfPath), Path.GetFullPath(uninstallPath), StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(selfPath, uninstallPath, true);
            }

            // Seçilen dili uygulama ayarlarına yaz (mevcut ayarları koruyarak)
            SaveLanguageSetting(languageCode);

            if (createDesktopShortcut)
            {
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                CreateShortcut(Path.Combine(desktop, "LeTab.lnk"), exePath, installDir, icoPath, "Guitar tab viewer");
            }

            if (createStartMenuShortcut)
            {
                string startMenu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), AppName);
                if (!Directory.Exists(startMenu))
                {
                    Directory.CreateDirectory(startMenu);
                }
                CreateShortcut(Path.Combine(startMenu, "LeTab.lnk"), exePath, installDir, icoPath, "Guitar tab viewer");
                CreateShortcut(Path.Combine(startMenu, "Uninstall LeTab.lnk"), uninstallPath, installDir, icoPath, "Uninstall LeTab");
            }

            if (associateLtab)
            {
                RegisterLtabAssociation(exePath, icoPath);
            }

            RegisterUninstaller(installDir, exePath, icoPath, uninstallPath);
        }

        private static void SaveLanguageSetting(string languageCode)
        {
            try
            {
                SetupLang lang = FindLanguage(languageCode);
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string dir = Path.Combine(appData, "LeTab");
                string path = Path.Combine(dir, "settings.json");

                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                Dictionary<string, object> dict = null;

                if (File.Exists(path))
                {
                    try
                    {
                        string existing = File.ReadAllText(path, Encoding.UTF8);
                        dict = serializer.Deserialize<Dictionary<string, object>>(existing);
                    }
                    catch { }
                }

                if (dict == null)
                {
                    dict = new Dictionary<string, object>();
                    dict["visible_page_count"] = 3;
                    dict["page_step"] = 2;
                    dict["page_step_is_manual"] = false;
                    dict["theme"] = "dark";
                }

                dict["language"] = lang.Code;
                File.WriteAllText(path, serializer.Serialize(dict), new UTF8Encoding(false));
            }
            catch
            {
                // Ayar yazılamasa da kurulum başarılı devam etsin.
            }
        }

        private static void RegisterLtabAssociation(string exePath, string icoPath)
        {
            using (RegistryKey extKey = Registry.CurrentUser.CreateSubKey(@"Software\Classes\.ltab"))
            {
                if (extKey != null) extKey.SetValue("", "LeTab.Project");
            }

            using (RegistryKey progKey = Registry.CurrentUser.CreateSubKey(@"Software\Classes\LeTab.Project"))
            {
                if (progKey != null) progKey.SetValue("", "LeTab Project File");
            }

            using (RegistryKey iconKey = Registry.CurrentUser.CreateSubKey(@"Software\Classes\LeTab.Project\DefaultIcon"))
            {
                if (iconKey != null) iconKey.SetValue("", "\"" + icoPath + "\"");
            }

            using (RegistryKey cmdKey = Registry.CurrentUser.CreateSubKey(@"Software\Classes\LeTab.Project\shell\open\command"))
            {
                if (cmdKey != null) cmdKey.SetValue("", "\"" + exePath + "\" \"%1\"");
            }
        }

        private static void UnregisterLtabAssociation()
        {
            try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\Classes\.ltab", false); } catch { }
            try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\Classes\LeTab.Project", false); } catch { }
        }

        private static void RegisterUninstaller(string installDir, string exePath, string icoPath, string uninstallPath)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(UninstallRegPath))
            {
                if (key == null) return;
                key.SetValue("DisplayName", AppName);
                key.SetValue("DisplayVersion", AppVersion);
                key.SetValue("Publisher", "Hipatupon");
                key.SetValue("URLInfoAbout", "https://github.com/Hipatupon/LeTab");
                key.SetValue("DisplayIcon", icoPath);
                key.SetValue("InstallLocation", installDir);
                key.SetValue("UninstallString", "\"" + uninstallPath + "\" --uninstall");
                key.SetValue("NoModify", 1, RegistryValueKind.DWord);
                key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                long sizeKb = 0;
                try
                {
                    if (File.Exists(exePath)) sizeKb += new FileInfo(exePath).Length / 1024;
                    if (File.Exists(icoPath)) sizeKb += new FileInfo(icoPath).Length / 1024;
                }
                catch { }
                key.SetValue("EstimatedSize", (int)Math.Max(100, sizeKb), RegistryValueKind.DWord);
            }
        }

        private static string ReadSavedLanguage()
        {
            try
            {
                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LeTab", "settings.json");
                if (File.Exists(path))
                {
                    JavaScriptSerializer s = new JavaScriptSerializer();
                    Dictionary<string, object> dict = s.Deserialize<Dictionary<string, object>>(File.ReadAllText(path, Encoding.UTF8));
                    object val;
                    if (dict != null && dict.TryGetValue("language", out val) && val != null)
                    {
                        return val.ToString();
                    }
                }
            }
            catch { }
            return "en";
        }

        private static int RunUninstall(bool silentMode)
        {
            SetupLang lang = FindLanguage(ReadSavedLanguage());
            if (!silentMode)
            {
                DialogResult dr = MessageBox.Show(lang.UninstallConfirm, "LeTab", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr != DialogResult.Yes)
                {
                    return 0;
                }
            }

            StopRunningApp();

            string installDir = Path.GetDirectoryName(Application.ExecutablePath);
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(UninstallRegPath))
                {
                    if (key != null)
                    {
                        object loc = key.GetValue("InstallLocation");
                        if (loc != null && Directory.Exists(loc.ToString()))
                        {
                            installDir = loc.ToString();
                        }
                    }
                }
            }
            catch { }

            try
            {
                string desktopLink = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "LeTab.lnk");
                if (File.Exists(desktopLink)) File.Delete(desktopLink);
            }
            catch { }

            try
            {
                string startMenu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), AppName);
                if (Directory.Exists(startMenu)) Directory.Delete(startMenu, true);
            }
            catch { }

            UnregisterLtabAssociation();
            try { Registry.CurrentUser.DeleteSubKeyTree(UninstallRegPath, false); } catch { }

            try
            {
                string exePath = Path.Combine(installDir, "LeTab.exe");
                string icoPath = Path.Combine(installDir, "letab.ico");
                if (File.Exists(exePath)) File.Delete(exePath);
                if (File.Exists(icoPath)) File.Delete(icoPath);
            }
            catch { }

            try
            {
                string selfPath = Application.ExecutablePath;
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "cmd.exe";
                psi.Arguments = string.Format("/C ping 127.0.0.1 -n 2 > nul & del /f /q \"{0}\" & rmdir \"{1}\" 2> nul", selfPath, installDir);
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                psi.CreateNoWindow = true;
                Process.Start(psi);
            }
            catch { }

            if (!silentMode)
            {
                MessageBox.Show(lang.UninstallDone, "LeTab", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return 0;
        }

        private static void CreateShortcut(string shortcutPath, string targetPath, string workingDir, string iconPath, string description)
        {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return;
            object shell = Activator.CreateInstance(shellType);
            try
            {
                object shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { shortcutPath });
                Type scType = shortcut.GetType();
                scType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { targetPath });
                scType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { workingDir });
                scType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { iconPath });
                scType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { description });
                scType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
                Marshal.FinalReleaseComObject(shortcut);
            }
            finally
            {
                Marshal.FinalReleaseComObject(shell);
            }
        }
    }

    public class SetupForm : Form
    {
        private static readonly Color BgApp = Color.FromArgb(18, 20, 23);
        private static readonly Color BgPanel = Color.FromArgb(24, 27, 32);
        private static readonly Color BgCard = Color.FromArgb(32, 36, 43);
        private static readonly Color BorderSubtle = Color.FromArgb(46, 53, 64);
        private static readonly Color TextPrimary = Color.FromArgb(236, 239, 244);
        private static readonly Color TextSecondary = Color.FromArgb(160, 169, 184);
        private static readonly Color AccentYellow = Color.FromArgb(245, 197, 24);
        private static readonly Color TextOnYellow = Color.FromArgb(20, 22, 26);

        private Label _titleLabel;
        private Label _subLabel;
        private Label _langLabel;
        private Label _aiNoticeLabel;
        private ComboBox _langCombo;
        private Label _dirLabel;
        private TextBox _pathBox;
        private CheckBox _desktopCheck;
        private CheckBox _startMenuCheck;
        private CheckBox _assocCheck;
        private Label _doneTitle;
        private Label _doneBody;
        private CheckBox _launchCheck;
        private Button _installBtn;
        private Button _cancelBtn;
        private Button _browseBtn;
        private Label _statusLabel;
        private Panel _optionsPanel;
        private Panel _donePanel;
        private bool _installed;
        private string _installedDir;
        private SetupLang _currentLang;

        public SetupForm(string initialDir)
            : this(initialDir, "en")
        {
        }

        public SetupForm(string initialDir, string initialLangCode)
        {
            _currentLang = Program.FindLanguage(initialLangCode);

            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(540, 440);
            this.BackColor = BgApp;
            this.ForeColor = TextPrimary;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            try
            {
                using (Stream icoStream = Program.GetEmbeddedResource("letab.ico"))
                {
                    if (icoStream != null) this.Icon = new Icon(icoStream);
                }
            }
            catch { }

            // Header
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 96;
            header.BackColor = BgPanel;
            header.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(BorderSubtle, 1))
                {
                    e.Graphics.DrawLine(p, 0, header.Height - 1, header.Width, header.Height - 1);
                }
            };

            PictureBox logoBox = new PictureBox();
            logoBox.Location = new Point(24, 18);
            logoBox.Size = new Size(60, 60);
            logoBox.SizeMode = PictureBoxSizeMode.Zoom;
            try
            {
                using (Stream logoStream = Program.GetEmbeddedResource("letab-logo.png"))
                {
                    if (logoStream != null)
                    {
                        using (Image tmp = Image.FromStream(logoStream))
                        {
                            logoBox.Image = new Bitmap(tmp);
                        }
                    }
                }
            }
            catch { }
            header.Controls.Add(logoBox);

            _titleLabel = new Label();
            _titleLabel.Font = new Font("Segoe UI", 17f, FontStyle.Bold);
            _titleLabel.ForeColor = TextPrimary;
            _titleLabel.Location = new Point(98, 22);
            _titleLabel.AutoSize = true;
            header.Controls.Add(_titleLabel);

            _subLabel = new Label();
            _subLabel.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            _subLabel.ForeColor = TextSecondary;
            _subLabel.Location = new Point(100, 54);
            _subLabel.AutoSize = true;
            header.Controls.Add(_subLabel);

            this.Controls.Add(header);

            // Options panel
            _optionsPanel = new Panel();
            _optionsPanel.Location = new Point(0, 96);
            _optionsPanel.Size = new Size(540, 276);
            _optionsPanel.BackColor = BgApp;

            // Language picker row
            _langLabel = new Label();
            _langLabel.ForeColor = TextPrimary;
            _langLabel.Location = new Point(26, 20);
            _langLabel.AutoSize = true;
            _optionsPanel.Controls.Add(_langLabel);

            _aiNoticeLabel = new Label();
            _aiNoticeLabel.ForeColor = TextSecondary;
            _aiNoticeLabel.Font = new Font("Segoe UI", 8.5f, FontStyle.Italic);
            _aiNoticeLabel.Location = new Point(242, 46);
            _aiNoticeLabel.Size = new Size(274, 24);
            _optionsPanel.Controls.Add(_aiNoticeLabel);

            _langCombo = new ComboBox();
            _langCombo.Location = new Point(26, 42);
            _langCombo.Size = new Size(206, 26);
            _langCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            _langCombo.BackColor = BgCard;
            _langCombo.ForeColor = TextPrimary;
            _langCombo.FlatStyle = FlatStyle.Flat;
            foreach (SetupLang lang in Program.Languages)
            {
                _langCombo.Items.Add(lang);
            }
            _langCombo.SelectedItem = _currentLang;
            _langCombo.SelectedIndexChanged += OnLanguageChanged;
            _optionsPanel.Controls.Add(_langCombo);

            // Install path row
            _dirLabel = new Label();
            _dirLabel.ForeColor = TextPrimary;
            _dirLabel.Location = new Point(26, 82);
            _dirLabel.AutoSize = true;
            _optionsPanel.Controls.Add(_dirLabel);

            _pathBox = new TextBox();
            _pathBox.Location = new Point(26, 106);
            _pathBox.Size = new Size(392, 26);
            _pathBox.BackColor = BgCard;
            _pathBox.ForeColor = TextPrimary;
            _pathBox.BorderStyle = BorderStyle.FixedSingle;
            _pathBox.Text = string.IsNullOrWhiteSpace(initialDir) ? Program.GetDefaultInstallDir() : initialDir;
            _optionsPanel.Controls.Add(_pathBox);

            _browseBtn = CreateSecondaryButton("Browse...", new Point(426, 104), new Size(88, 29));
            _browseBtn.Click += OnBrowseClick;
            _optionsPanel.Controls.Add(_browseBtn);

            _desktopCheck = CreateCheckBox("", new Point(26, 150), true);
            _startMenuCheck = CreateCheckBox("", new Point(26, 180), true);
            _assocCheck = CreateCheckBox("", new Point(26, 210), true);
            _optionsPanel.Controls.Add(_desktopCheck);
            _optionsPanel.Controls.Add(_startMenuCheck);
            _optionsPanel.Controls.Add(_assocCheck);

            _statusLabel = new Label();
            _statusLabel.ForeColor = TextSecondary;
            _statusLabel.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            _statusLabel.Location = new Point(26, 244);
            _statusLabel.Size = new Size(488, 22);
            _optionsPanel.Controls.Add(_statusLabel);

            this.Controls.Add(_optionsPanel);

            // Done panel
            _donePanel = new Panel();
            _donePanel.Location = new Point(0, 96);
            _donePanel.Size = new Size(540, 276);
            _donePanel.BackColor = BgApp;
            _donePanel.Visible = false;

            _doneTitle = new Label();
            _doneTitle.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            _doneTitle.ForeColor = AccentYellow;
            _doneTitle.Location = new Point(26, 56);
            _doneTitle.AutoSize = true;
            _donePanel.Controls.Add(_doneTitle);

            _doneBody = new Label();
            _doneBody.ForeColor = TextSecondary;
            _doneBody.Location = new Point(26, 98);
            _doneBody.Size = new Size(488, 60);
            _donePanel.Controls.Add(_doneBody);

            _launchCheck = CreateCheckBox("", new Point(26, 174), true);
            _donePanel.Controls.Add(_launchCheck);

            this.Controls.Add(_donePanel);

            // Footer
            Panel footer = new Panel();
            footer.Dock = DockStyle.Bottom;
            footer.Height = 68;
            footer.BackColor = BgPanel;
            footer.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(BorderSubtle, 1))
                {
                    e.Graphics.DrawLine(p, 0, 0, footer.Width, 0);
                }
            };

            _cancelBtn = CreateSecondaryButton("Cancel", new Point(316, 18), new Size(92, 34));
            _cancelBtn.Click += delegate { this.Close(); };
            footer.Controls.Add(_cancelBtn);

            _installBtn = new Button();
            _installBtn.Location = new Point(418, 18);
            _installBtn.Size = new Size(96, 34);
            _installBtn.FlatStyle = FlatStyle.Flat;
            _installBtn.FlatAppearance.BorderSize = 0;
            _installBtn.BackColor = AccentYellow;
            _installBtn.ForeColor = TextOnYellow;
            _installBtn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _installBtn.Cursor = Cursors.Hand;
            _installBtn.Click += OnInstallClick;
            footer.Controls.Add(_installBtn);

            this.Controls.Add(footer);
            this.AcceptButton = _installBtn;
            this.CancelButton = _cancelBtn;

            ApplyLanguage(_currentLang);
            this.ActiveControl = _installBtn;
        }

        private void OnLanguageChanged(object sender, EventArgs e)
        {
            SetupLang selected = _langCombo.SelectedItem as SetupLang;
            if (selected != null)
            {
                _currentLang = selected;
                ApplyLanguage(selected);
            }
        }

        private void ApplyLanguage(SetupLang lang)
        {
            this.Text = lang.WindowTitle;
            _titleLabel.Text = lang.HeaderTitle;
            _subLabel.Text = lang.HeaderSub;
            _langLabel.Text = lang.LanguageLabel;
            _aiNoticeLabel.Text = lang.AiNotice;
            _dirLabel.Text = lang.InstallFolderLabel;
            _browseBtn.Text = lang.BrowseBtn;
            _desktopCheck.Text = lang.DesktopCheck;
            _startMenuCheck.Text = lang.StartMenuCheck;
            _assocCheck.Text = lang.AssocCheck;
            _statusLabel.Text = lang.StatusHint;
            _doneTitle.Text = lang.DoneTitle;
            _doneBody.Text = lang.DoneBody;
            _launchCheck.Text = lang.LaunchCheck;
            _cancelBtn.Text = lang.CancelBtn;
            _installBtn.Text = _installed ? lang.FinishBtn : lang.InstallBtn;
        }

        private CheckBox CreateCheckBox(string text, Point location, bool isChecked)
        {
            CheckBox cb = new CheckBox();
            cb.Text = text;
            cb.Location = location;
            cb.AutoSize = true;
            cb.Checked = isChecked;
            cb.ForeColor = TextPrimary;
            cb.BackColor = BgApp;
            return cb;
        }

        private Button CreateSecondaryButton(string text, Point location, Size size)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = location;
            btn.Size = size;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = BorderSubtle;
            btn.FlatAppearance.BorderSize = 1;
            btn.BackColor = BgCard;
            btn.ForeColor = TextPrimary;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void OnBrowseClick(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = _currentLang.InstallFolderLabel;
                fbd.SelectedPath = Directory.Exists(_pathBox.Text) ? _pathBox.Text : Program.GetDefaultInstallDir();
                if (fbd.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    string selected = fbd.SelectedPath;
                    if (!selected.EndsWith("LeTab", StringComparison.OrdinalIgnoreCase))
                    {
                        selected = Path.Combine(selected, "LeTab");
                    }
                    _pathBox.Text = selected;
                }
            }
        }

        private void OnInstallClick(object sender, EventArgs e)
        {
            if (_installed)
            {
                if (_launchCheck.Checked && !string.IsNullOrEmpty(_installedDir))
                {
                    string exePath = Path.Combine(_installedDir, "LeTab.exe");
                    if (File.Exists(exePath))
                    {
                        try
                        {
                            ProcessStartInfo psi = new ProcessStartInfo(exePath);
                            psi.WorkingDirectory = _installedDir;
                            Process.Start(psi);
                        }
                        catch { }
                    }
                }
                this.Close();
                return;
            }

            string targetDir = _pathBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(targetDir))
            {
                MessageBox.Show("Please select a valid install folder.", _currentLang.HeaderTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string chosenLang = _currentLang.Code;
            bool makeDesktop = _desktopCheck.Checked;
            bool makeStart = _startMenuCheck.Checked;
            bool makeAssoc = _assocCheck.Checked;

            _installBtn.Enabled = false;
            _cancelBtn.Enabled = false;
            _browseBtn.Enabled = false;
            _pathBox.Enabled = false;
            _langCombo.Enabled = false;
            _statusLabel.Text = _currentLang.InstallingText;
            this.Cursor = Cursors.WaitCursor;

            Thread worker = new Thread(delegate()
            {
                try
                {
                    Program.PerformInstall(targetDir, chosenLang, makeDesktop, makeStart, makeAssoc);
                    this.BeginInvoke(new Action(delegate()
                    {
                        this.Cursor = Cursors.Default;
                        _installed = true;
                        _installedDir = targetDir;
                        _optionsPanel.Visible = false;
                        _donePanel.Visible = true;
                        _cancelBtn.Visible = false;
                        _installBtn.Enabled = true;
                        _installBtn.Text = _currentLang.FinishBtn;
                    }));
                }
                catch (Exception ex)
                {
                    this.BeginInvoke(new Action(delegate()
                    {
                        this.Cursor = Cursors.Default;
                        _installBtn.Enabled = true;
                        _cancelBtn.Enabled = true;
                        _browseBtn.Enabled = true;
                        _pathBox.Enabled = true;
                        _langCombo.Enabled = true;
                        _statusLabel.Text = _currentLang.StatusHint;
                        MessageBox.Show("Installation failed:\n\n" + ex.Message, _currentLang.HeaderTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }));
                }
            });
            worker.IsBackground = true;
            worker.Start();
        }
    }
}
