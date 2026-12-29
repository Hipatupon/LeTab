using System;
using System.Collections.Generic;
using System.Globalization;

namespace LeTab.Services
{
    public class LanguageOption
    {
        public string Code { get; set; }
        public string NativeName { get; set; }

        public LanguageOption(string code, string nativeName)
        {
            Code = code;
            NativeName = nativeName;
        }

        public override string ToString()
        {
            return NativeName;
        }
    }

    /// <summary>
    /// Uygulama içi çoklu dil desteği (13 dil).
    /// </summary>
    public static class Localization
    {
        private static readonly List<LanguageOption> _languages = new List<LanguageOption>
        {
            new LanguageOption("en", "English"),
            new LanguageOption("tr", "Türkçe"),
            new LanguageOption("es", "Español"),
            new LanguageOption("de", "Deutsch"),
            new LanguageOption("fr", "Français"),
            new LanguageOption("it", "Italiano"),
            new LanguageOption("pt", "Português"),
            new LanguageOption("ru", "Русский"),
            new LanguageOption("ja", "日本語"),
            new LanguageOption("ko", "한국어"),
            new LanguageOption("zh", "中文 (简体)"),
            new LanguageOption("pl", "Polski"),
            new LanguageOption("nl", "Nederlands")
        };

        private static readonly Dictionary<string, Dictionary<string, string>> _strings = BuildStrings();
        private static string _currentLanguage = DetectDefaultLanguage();

        public static IList<LanguageOption> Languages
        {
            get { return _languages; }
        }

        public static string CurrentLanguage
        {
            get { return _currentLanguage; }
        }

        public static string DetectDefaultLanguage()
        {
            try
            {
                string code = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
                if (_strings != null && _strings.ContainsKey(code))
                {
                    return code;
                }
                if (code == "tr")
                {
                    return "tr";
                }
            }
            catch
            {
            }
            return "en";
        }

        public static bool IsSupported(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return false;
            return _strings.ContainsKey(code.ToLowerInvariant());
        }

        public static void SetLanguage(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                _currentLanguage = "en";
                return;
            }
            string lower = code.Trim().ToLowerInvariant();
            if (_strings.ContainsKey(lower))
            {
                _currentLanguage = lower;
            }
            else
            {
                _currentLanguage = "en";
            }
        }

        public static string Get(string key)
        {
            Dictionary<string, string> dict;
            if (_strings.TryGetValue(_currentLanguage, out dict))
            {
                string val;
                if (dict.TryGetValue(key, out val))
                {
                    return val;
                }
            }

            Dictionary<string, string> fallback;
            if (_strings.TryGetValue("en", out fallback))
            {
                string val;
                if (fallback.TryGetValue(key, out val))
                {
                    return val;
                }
            }

            return key;
        }

        public static string Format(string key, params object[] args)
        {
            string pattern = Get(key);
            try
            {
                return string.Format(pattern, args);
            }
            catch
            {
                return pattern;
            }
        }

        private static Dictionary<string, Dictionary<string, string>> BuildStrings()
        {
            Dictionary<string, Dictionary<string, string>> all = new Dictionary<string, Dictionary<string, string>>();

            all["en"] = Create(
                "File", "Settings", "New Tab", "Load Tabs", "Open Tab", "Save Tab", "Save As...", "Exit",
                "Visible tab pages", "Tab step size", "Language (translations made with AI)",
                "{0} Page", "{0} Pages", "{0} (Default)", "Reset to default",
                "Hide Panel", "Show Panel", "Hide right preview panel", "Show right preview panel",
                "View guitar tab images simply and without distraction",
                "Import images to get started", "Open a saved .ltab project",
                "Tabs", "No tabs yet, add one to get started",
                "Go to first page (Home)", "Previous (Left arrow)", "Next (Right arrow)", "Go to last page (End)",
                "Move Up", "Move Down", "Delete", "Page actions",
                "Page {0} — {1}", "Page {0} — {1} (Mouse wheel to zoom, double-click to reset)",
                "{0} pages", "New Tab — Select Image Files", "Load Tabs — Select Image Files", "Open Tab — Select Project File",
                "Save Tab", "Supported Images", "All Files", "LeTab Project File",
                "Unsaved Changes", "You have unsaved changes in the open project. Do you want to save before continuing?",
                "Cancel", "Continue without saving", "Save",
                "Delete Page", "Delete Page {0}", "This page will be removed from the project and remaining page numbers will be updated. Continue?",
                "Some Images Could Not Be Imported", "{0} image(s) added successfully. {1} file(s) could not be read:", "{0} file(s) could not be read:", "OK",
                "Could Not Open Project", "The selected .ltab project file could not be opened:\n\n{0}",
                "Save Error", "Could not save project. Please check disk space or permissions.\n\n{0}",
                "Permission Error", "You do not have permission to save to this location. Please choose another folder.",
                "Unexpected error while saving project:\n\n{0}",
                "Check Page Order", "Check Page Order Before Import",
                "Windows file dialog may return images alphabetically. You can reorder them with the buttons or drag-and-drop.",
                "↑ Up", "↓ Down", "Remove", "Import", "Drag to reorder",
                "Translations made with AI");

            all["tr"] = Create(
                "Dosya", "Ayarlar", "Yeni Tab", "Tab Yükle", "Tab Aç", "Tab Kaydet", "Farklı Kaydet...", "Çıkış",
                "Aynı anda gözüken tab sayfası", "Tab geçme aralığı", "Dil (çeviriler AI ile yapılmıştır)",
                "{0} Sayfa", "{0} Sayfa", "{0} (Varsayılan)", "Varsayılana döndür",
                "Paneli Gizle", "Paneli Göster", "Sağ önizleme panelini gizle", "Sağ önizleme panelini göster",
                "Gitar tabı görsellerini sade ve dikkat dağıtmadan görüntüleyin",
                "Görselleri içe aktar ve başla", "Kayıtlı .ltab projesini aç",
                "Tablar", "Henüz bir tab yok, ekleyerek başlayın",
                "En başa dön (Home)", "Bir geri (Sol ok)", "Bir ileri (Sağ ok)", "En sona git (End)",
                "Bir geri al", "Bir ileri al", "Sil", "Sayfa işlemleri",
                "Sayfa {0} — {1}", "Sayfa {0} — {1} (Yakınlaştırmak için fare tekerleği, sıfırlamak için çift tıklayın)",
                "{0} sayfa", "Yeni Tab — Görsel Dosyalarını Seç", "Tab Yükle — Görsel Dosyalarını Seç", "Tab Aç — Proje Dosyası Seç",
                "Tab Kaydet", "Desteklenen Görseller", "Tüm Dosyalar", "LeTab Proje Dosyası",
                "Kaydedilmemiş Değişiklikler", "Açık projede kaydedilmemiş değişiklikler var. Devam etmeden önce kaydetmek ister misiniz?",
                "Vazgeç", "Kaydetmeden devam et", "Kaydet",
                "Sayfayı Sil", "{0}. Sayfayı Sil", "Bu sayfa projeden kaldırılacak ve kalan sayfaların sıra numaraları güncellenecek. Devam etmek istiyor musunuz?",
                "Bazı Görseller İçe Aktarılamadı", "{0} görsel başarıyla eklendi. {1} dosya okunamadı:", "{0} dosya okunamadı:", "Tamam",
                "Proje Açılamadı", "Seçilen .ltab proje dosyası açılamadı:\n\n{0}",
                "Kaydetme Hatası", "Proje kaydedilemedi. Disk alanı veya dosya erişim izinlerini kontrol edin.\n\n{0}",
                "Erişim İzni Hatası", "Bu konuma kaydetme izniniz yok. Lütfen farklı bir klasör seçin.",
                "Proje kaydedilirken beklenmeyen bir hata oluştu:\n\n{0}",
                "Sayfa Sırasını Kontrol Et", "İçe Aktarılacak Sayfa Sırasını Kontrol Et",
                "Windows dosya penceresi görselleri alfabetik döndürebilir. Sırayı oklarla veya sürükleyip bırakarak düzenleyebilirsiniz.",
                "↑ Yukarı", "↓ Aşağı", "Listeden Çıkar", "İçe Aktar", "Sürükleyerek sırayı değiştirin",
                "Çeviriler AI ile yapılmıştır");

            all["es"] = Create(
                "Archivo", "Ajustes", "Nuevo Tab", "Cargar Tabs", "Abrir Tab", "Guardar Tab", "Guardar como...", "Salir",
                "Páginas visibles", "Salto de página", "Idioma (traducciones hechas con IA)",
                "{0} Página", "{0} Páginas", "{0} (Predeterminado)", "Restablecer",
                "Ocultar panel", "Mostrar panel", "Ocultar panel de vista previa", "Mostrar panel de vista previa",
                "Visualiza imágenes de tablaturas de guitarra sin distracciones",
                "Importa imágenes para empezar", "Abre un proyecto .ltab guardado",
                "Tabs", "Aún no hay tabs, agrega uno para empezar",
                "Ir al principio (Home)", "Anterior (Flecha izquierda)", "Siguiente (Flecha derecha)", "Ir al final (End)",
                "Mover arriba", "Mover abajo", "Eliminar", "Acciones de página",
                "Página {0} — {1}", "Página {0} — {1} (Rueda para zoom, doble clic para restablecer)",
                "{0} páginas", "Nuevo Tab — Seleccionar imágenes", "Cargar Tabs — Seleccionar imágenes", "Abrir Tab — Seleccionar proyecto",
                "Guardar Tab", "Imágenes compatibles", "Todos los archivos", "Archivo de proyecto LeTab",
                "Cambios sin guardar", "Hay cambios sin guardar en el proyecto. ¿Deseas guardar antes de continuar?",
                "Cancelar", "Continuar sin guardar", "Guardar",
                "Eliminar página", "Eliminar página {0}", "Esta página se eliminará del proyecto y se renumerarán las demás. ¿Continuar?",
                "Algunas imágenes no pudieron importarse", "{0} imagen(es) añadida(s). No se pudieron leer {1} archivo(s):", "No se pudieron leer {0} archivo(s):", "Aceptar",
                "No se pudo abrir el proyecto", "El archivo .ltab no pudo abrirse:\n\n{0}",
                "Error al guardar", "No se pudo guardar el proyecto. Revisa el espacio o los permisos.\n\n{0}",
                "Error de permisos", "No tienes permiso para guardar en esta ubicación.",
                "Error inesperado al guardar el proyecto:\n\n{0}",
                "Verificar orden de páginas", "Verificar orden antes de importar",
                "Windows puede devolver los archivos en orden alfabético. Puedes reordenarlos con las flechas o arrastrándolos.",
                "↑ Subir", "↓ Bajar", "Quitar", "Importar", "Arrastra para reordenar",
                "Traducciones hechas con IA");

            all["de"] = Create(
                "Datei", "Einstellungen", "Neuer Tab", "Tabs laden", "Tab öffnen", "Tab speichern", "Speichern unter...", "Beenden",
                "Sichtbare Seiten", "Seitenwechsel-Schritt", "Sprache (Übersetzungen mit KI erstellt)",
                "{0} Seite", "{0} Seiten", "{0} (Standard)", "Zurücksetzen",
                "Panel ausblenden", "Panel einblenden", "Vorschaupanel ausblenden", "Vorschaupanel einblenden",
                "Gitarren-Tab-Bilder einfach und ablenkungsfrei ansehen",
                "Bilder importieren und starten", "Gespeichertes .ltab-Projekt öffnen",
                "Tabs", "Noch keine Tabs vorhanden",
                "Erste Seite (Home)", "Zurück (Pfeil links)", "Weiter (Pfeil rechts)", "Letzte Seite (End)",
                "Nach oben", "Nach unten", "Löschen", "Seitenaktionen",
                "Seite {0} — {1}", "Seite {0} — {1} (Mausrad zum Zoomen, Doppelklick zum Zurücksetzen)",
                "{0} Seiten", "Neuer Tab — Bilder auswählen", "Tabs laden — Bilder auswählen", "Tab öffnen — Projekt auswählen",
                "Tab speichern", "Unterstützte Bilder", "Alle Dateien", "LeTab-Projektdatei",
                "Ungespeicherte Änderungen", "Es gibt ungespeicherte Änderungen. Möchten Sie vorher speichern?",
                "Abbrechen", "Ohne Speichern fortfahren", "Speichern",
                "Seite löschen", "Seite {0} löschen", "Diese Seite wird entfernt und die restlichen Seiten neu nummeriert. Fortfahren?",
                "Einige Bilder konnten nicht importiert werden", "{0} Bild(er) hinzugefügt. {1} Datei(en) nicht lesbar:", "{0} Datei(en) nicht lesbar:", "OK",
                "Projekt konnte nicht geöffnet werden", "Die .ltab-Datei konnte nicht geöffnet werden:\n\n{0}",
                "Speicherfehler", "Projekt konnte nicht gespeichert werden. Prüfen Sie Speicherplatz oder Rechte.\n\n{0}",
                "Zugriff verweigert", "Keine Berechtigung zum Speichern an diesem Ort.",
                "Unerwarteter Fehler beim Speichern:\n\n{0}",
                "Seitenreihenfolge prüfen", "Reihenfolge vor dem Import prüfen",
                "Windows kann Dateien alphabetisch sortieren. Ordnen Sie sie per Pfeiltasten oder Drag-and-Drop neu an.",
                "↑ Hoch", "↓ Runter", "Entfernen", "Importieren", "Ziehen zum Sortieren",
                "Übersetzungen mit KI erstellt");

            all["fr"] = Create(
                "Fichier", "Paramètres", "Nouveau Tab", "Charger Tabs", "Ouvrir Tab", "Enregistrer", "Enregistrer sous...", "Quitter",
                "Pages visibles", "Pas de défilement", "Langue (traductions faites par IA)",
                "{0} Page", "{0} Pages", "{0} (Par défaut)", "Réinitialiser",
                "Masquer panneau", "Afficher panneau", "Masquer le panneau d'aperçu", "Afficher le panneau d'aperçu",
                "Affichez vos tablatures de guitare simplement et sans distraction",
                "Importer des images pour commencer", "Ouvrir un projet .ltab enregistré",
                "Tabs", "Aucun tab pour le moment, ajoutez-en un pour commencer",
                "Première page (Home)", "Précédent (Flèche gauche)", "Suivant (Flèche droite)", "Dernière page (End)",
                "Monter", "Descendre", "Supprimer", "Actions de page",
                "Page {0} — {1}", "Page {0} — {1} (Molette pour zoomer, double-clic pour réinitialiser)",
                "{0} pages", "Nouveau Tab — Sélectionner des images", "Charger Tabs — Sélectionner des images", "Ouvrir Tab — Sélectionner un projet",
                "Enregistrer le Tab", "Images prises en charge", "Tous les fichiers", "Fichier projet LeTab",
                "Modifications non enregistrées", "Des modifications ne sont pas enregistrées. Voulez-vous enregistrer avant de continuer ?",
                "Annuler", "Continuer sans enregistrer", "Enregistrer",
                "Supprimer la page", "Supprimer la page {0}", "Cette page sera retirée et la numérotation mise à jour. Continuer ?",
                "Certaines images n'ont pas pu être importées", "{0} image(s) ajoutée(s). {1} fichier(s) illisible(s) :", "{0} fichier(s) illisible(s) :", "OK",
                "Impossible d'ouvrir le projet", "Le fichier .ltab n'a pas pu être ouvert :\n\n{0}",
                "Erreur d'enregistrement", "Impossible d'enregistrer le projet. Vérifiez l'espace disque ou les permissions.\n\n{0}",
                "Erreur d'autorisation", "Vous n'avez pas la permission d'enregistrer à cet emplacement.",
                "Erreur inattendue lors de l'enregistrement :\n\n{0}",
                "Vérifier l'ordre des pages", "Vérifier l'ordre avant l'import",
                "Windows peut trier les fichiers par ordre alphabétique. Réorganisez-les avec les flèches ou par glisser-déposer.",
                "↑ Monter", "↓ Descendre", "Retirer", "Importer", "Glisser pour réorganiser",
                "Traductions faites par IA");

            all["it"] = Create(
                "File", "Impostazioni", "Nuovo Tab", "Carica Tab", "Apri Tab", "Salva Tab", "Salva con nome...", "Esci",
                "Pagine visibili", "Passo di pagina", "Lingua (traduzioni fatte con IA)",
                "{0} Pagina", "{0} Pagine", "{0} (Predefinito)", "Ripristina predefinito",
                "Nascondi pannello", "Mostra pannello", "Nascondi anteprime", "Mostra anteprime",
                "Visualizza le tablature per chitarra senza distrazioni",
                "Importa immagini per iniziare", "Apri un progetto .ltab salvato",
                "Tab", "Nessun tab ancora, aggiungine uno per iniziare",
                "Prima pagina (Home)", "Indietro (Freccia sinistra)", "Avanti (Freccia destra)", "Ultima pagina (End)",
                "Sposta su", "Sposta giù", "Elimina", "Azioni pagina",
                "Pagina {0} — {1}", "Pagina {0} — {1} (Rotella per zoom, doppio clic per ripristinare)",
                "{0} pagine", "Nuovo Tab — Seleziona immagini", "Carica Tab — Seleziona immagini", "Apri Tab — Seleziona progetto",
                "Salva Tab", "Immagini supportate", "Tutti i file", "File progetto LeTab",
                "Modifiche non salvate", "Ci sono modifiche non salvate. Vuoi salvare prima di continuare?",
                "Annulla", "Continua senza salvare", "Salva",
                "Elimina pagina", "Elimina pagina {0}", "Questa pagina verrà rimossa e i numeri verranno aggiornati. Continuare?",
                "Alcune immagini non sono state importate", "{0} immagine/i aggiunta/e. {1} file non leggibili:", "{0} file non leggibili:", "OK",
                "Impossibile aprire il progetto", "Il file .ltab non può essere aperto:\n\n{0}",
                "Errore di salvataggio", "Impossibile salvare il progetto.\n\n{0}",
                "Permesso negato", "Non hai i permessi per salvare in questa cartella.",
                "Errore imprevisto durante il salvataggio:\n\n{0}",
                "Controlla ordine pagine", "Controlla l'ordine prima di importare",
                "Windows può restituire i file in ordine alfabetico. Puoi riordinarli con i pulsanti o trascinandoli.",
                "↑ Su", "↓ Giù", "Rimuovi", "Importa", "Trascina per riordinare",
                "Traduzioni fatte con IA");

            all["pt"] = Create(
                "Arquivo", "Configurações", "Novo Tab", "Carregar Tabs", "Abrir Tab", "Salvar Tab", "Salvar como...", "Sair",
                "Páginas visíveis", "Avanço de página", "Idioma (traduções feitas com IA)",
                "{0} Página", "{0} Páginas", "{0} (Padrão)", "Restaurar padrão",
                "Ocultar painel", "Mostrar painel", "Ocultar painel de miniaturas", "Mostrar painel de miniaturas",
                "Visualize imagens de tablaturas de guitarra sem distrações",
                "Importe imagens para começar", "Abra um projeto .ltab salvo",
                "Tabs", "Nenhum tab ainda, adicione um para começar",
                "Primeira página (Home)", "Anterior (Seta esquerda)", "Próxima (Seta direita)", "Última página (End)",
                "Mover para cima", "Mover para baixo", "Excluir", "Ações da página",
                "Página {0} — {1}", "Página {0} — {1} (Roda do mouse para zoom, clique duplo para ajustar)",
                "{0} páginas", "Novo Tab — Selecionar imagens", "Carregar Tabs — Selecionar imagens", "Abrir Tab — Selecionar projeto",
                "Salvar Tab", "Imagens suportadas", "Todos os arquivos", "Arquivo de projeto LeTab",
                "Alterações não salvas", "Há alterações não salvas no projeto. Deseja salvar antes de continuar?",
                "Cancelar", "Continuar sem salvar", "Salvar",
                "Excluir página", "Excluir página {0}", "Esta página será removida e a numeração será atualizada. Continuar?",
                "Algumas imagens não puderam ser importadas", "{0} imagem(ns) adicionada(s). {1} arquivo(s) não pôde(ram) ser lido(s):", "{0} arquivo(s) não lido(s):", "OK",
                "Não foi possível abrir o projeto", "O arquivo .ltab não pôde ser aberto:\n\n{0}",
                "Erro ao salvar", "Não foi possível salvar o projeto.\n\n{0}",
                "Erro de permissão", "Sem permissão para salvar neste local.",
                "Erro inesperado ao salvar:\n\n{0}",
                "Verificar ordem das páginas", "Verificar ordem antes de importar",
                "O Windows pode ordenar arquivos alfabeticamente. Reordene com os botões ou arrastando.",
                "↑ Subir", "↓ Descer", "Remover", "Importar", "Arraste para reordenar",
                "Traduções feitas com IA");

            all["ru"] = Create(
                "Файл", "Настройки", "Новый таб", "Загрузить табы", "Открыть таб", "Сохранить таб", "Сохранить как...", "Выход",
                "Видимые страницы", "Шаг переключения", "Язык (переводы сделаны ИИ)",
                "{0} стр.", "{0} стр.", "{0} (По умолчанию)", "Сбросить по умолчанию",
                "Скрыть панель", "Показать панель", "Скрыть панель превью", "Показать панель превью",
                "Удобный просмотр изображений гитарных табов без лишнего",
                "Импортируйте изображения", "Открыть проект .ltab",
                "Табы", "Пока нет табов, добавьте чтобы начать",
                "В начало (Home)", "Назад (Стрелка влево)", "Вперёд (Стрелка вправо)", "В конец (End)",
                "Переместить выше", "Переместить ниже", "Удалить", "Действия со страницей",
                "Страница {0} — {1}", "Страница {0} — {1} (Колесо — масштаб, двойной щелчок — сброс)",
                "{0} стр.", "Новый таб — выберите изображения", "Загрузить табы — выберите изображения", "Открыть таб — выберите проект",
                "Сохранить таб", "Поддерживаемые изображения", "Все файлы", "Файл проекта LeTab",
                "Несохранённые изменения", "В проекте есть несохранённые изменения. Сохранить перед продолжением?",
                "Отмена", "Продолжить без сохранения", "Сохранить",
                "Удалить страницу", "Удалить страницу {0}", "Страница будет удалена, нумерация обновится. Продолжить?",
                "Некоторые изображения не удалось импортировать", "Добавлено: {0}. Не удалось прочитать: {1}:", "Не удалось прочитать: {0}:", "ОК",
                "Не удалось открыть проект", "Файл .ltab не удалось открыть:\n\n{0}",
                "Ошибка сохранения", "Не удалось сохранить проект.\n\n{0}",
                "Ошибка доступа", "Нет прав для сохранения в эту папку.",
                "Непредвиденная ошибка при сохранении:\n\n{0}",
                "Проверить порядок страниц", "Проверьте порядок перед импортом",
                "Windows может возвращать файлы по алфавиту. Измените порядок стрелками или перетаскиванием.",
                "↑ Вверх", "↓ Вниз", "Убрать", "Импорт", "Перетащите для сортировки",
                "Переводы сделаны ИИ");

            all["ja"] = Create(
                "ファイル", "設定", "新規タブ", "画像を追加", "開く", "保存", "名前を付けて保存...", "終了",
                "同時表示ページ数", "ページ送り幅", "言語 (AIによる翻訳)",
                "{0} ページ", "{0} ページ", "{0} (既定)", "既定に戻す",
                "パネルを隠す", "パネルを表示", "プレビューパネルを隠す", "プレビューパネルを表示",
                "ギタータブ画像をシンプルに集中して表示",
                "画像を読み込んで開始", ".ltab プロジェクトを開く",
                "タブ一覧", "まだタブがありません。追加して開始してください",
                "先頭へ (Home)", "前へ (←)", "次へ (→)", "末尾へ (End)",
                "上へ移動", "下へ移動", "削除", "ページ操作",
                "ページ {0} — {1}", "ページ {0} — {1} (ホイールでズーム、ダブルクリックでリセット)",
                "{0} ページ", "新規タブ — 画像を選択", "画像を追加 — 画像を選択", "開く — プロジェクトを選択",
                "保存", "対応画像", "すべてのファイル", "LeTab プロジェクトファイル",
                "未保存の変更", "保存されていない変更があります。続行する前に保存しますか？",
                "キャンセル", "保存せず続行", "保存",
                "ページ削除", "ページ {0} を削除", "このページを削除し、番号を振り直します。よろしいですか？",
                "一部の画像を読み込めませんでした", "{0} 件追加しました。{1} 件読み込めませんでした:", "{0} 件読み込めませんでした:", "OK",
                "プロジェクトを開けません", ".ltab ファイルを開けませんでした:\n\n{0}",
                "保存エラー", "プロジェクトを保存できませんでした。\n\n{0}",
                "アクセス拒否", "この場所への保存権限がありません。",
                "保存中に予期しないエラーが発生しました:\n\n{0}",
                "ページ順を確認", "読み込み前に順序を確認",
                "Windowsではファイルが名前順になる場合があります。ボタンまたはドラッグで並べ替えてください。",
                "↑ 上へ", "↓ 下へ", "除外", "読み込む", "ドラッグして並べ替え",
                "AIによる翻訳");

            all["ko"] = Create(
                "파일", "설정", "새 탭", "이미지 추가", "열기", "저장", "다른 이름으로 저장...", "종료",
                "동시 표시 페이지 수", "페이지 이동 간격", "언어 (AI 번역)",
                "{0} 페이지", "{0} 페이지", "{0} (기본값)", "기본값으로 재설정",
                "패널 숨기기", "패널 표시", "미리보기 패널 숨기기", "미리보기 패널 표시",
                "기타 타브 이미지를 깔끔하고 방해 없이 보기",
                "이미지를 불러와 시작하기", "저장된 .ltab 프로젝트 열기",
                "타브 목록", "아직 타브가 없습니다. 추가하여 시작하세요",
                "처음으로 (Home)", "이전 (←)", "다음 (→)", "끝으로 (End)",
                "위로 이동", "아래로 이동", "삭제", "페이지 작업",
                "페이지 {0} — {1}", "페이지 {0} — {1} (휠로 확대/축소, 더블 클릭으로 초기화)",
                "{0} 페이지", "새 탭 — 이미지 선택", "이미지 추가 — 이미지 선택", "열기 — 프로젝트 선택",
                "저장", "지원 이미지", "모든 파일", "LeTab 프로젝트 파일",
                "저장되지 않은 변경 사항", "저장되지 않은 변경 사항이 있습니다. 계속하기 전에 저장하시겠습니까?",
                "취소", "저장하지 않고 계속", "저장",
                "페이지 삭제", "페이지 {0} 삭제", "이 페이지를 삭제하고 번호를 다시 매깁니다. 계속하시겠습니까?",
                "일부 이미지를 불러오지 못했습니다", "{0}개 추가됨. {1}개 읽을 수 없음:", "{0}개 읽을 수 없음:", "확인",
                "프로젝트를 열 수 없음", ".ltab 파일을 열 수 없습니다:\n\n{0}",
                "저장 오류", "프로젝트를 저장할 수 없습니다.\n\n{0}",
                "권한 오류", "이 위치에 저장할 권한이 없습니다.",
                "저장 중 예기치 않은 오류가 발생했습니다:\n\n{0}",
                "페이지 순서 확인", "불러오기 전 순서 확인",
                "Windows는 파일을 알파벳순으로 반환할 수 있습니다. 버튼이나 드래그로 순서를 조정하세요.",
                "↑ 위로", "↓ 아래로", "제외", "불러오기", "드래그하여 순서 변경",
                "AI 번역");

            all["zh"] = Create(
                "文件", "设置", "新建谱集", "导入图片", "打开谱集", "保存", "另存为...", "退出",
                "同时显示页数", "翻页步长", "语言 (AI 翻译)",
                "{0} 页", "{0} 页", "{0} (默认)", "恢复默认",
                "隐藏面板", "显示面板", "隐藏右侧预览面板", "显示右侧预览面板",
                "简洁无干扰地查看吉他谱图片",
                "导入图片开始使用", "打开已保存的 .ltab 项目",
                "谱页", "暂无谱页，请先添加",
                "第一页 (Home)", "上一组 (←)", "下一组 (→)", "最后一页 (End)",
                "上移", "下移", "删除", "页面操作",
                "第 {0} 页 — {1}", "第 {0} 页 — {1} (滚轮缩放，双击重置)",
                "{0} 页", "新建谱集 — 选择图片", "导入图片 — 选择图片", "打开谱集 — 选择项目",
                "保存谱集", "支持的图片", "所有文件", "LeTab 项目文件",
                "未保存的更改", "当前项目有未保存的更改，是否先保存再继续？",
                "取消", "不保存继续", "保存",
                "删除页面", "删除第 {0} 页", "此页将被移除并重新编号，是否继续？",
                "部分图片无法导入", "已成功添加 {0} 张。{1} 个文件无法读取：", "{0} 个文件无法读取：", "确定",
                "无法打开项目", "无法打开所选的 .ltab 文件：\n\n{0}",
                "保存错误", "无法保存项目，请检查磁盘空间或权限。\n\n{0}",
                "权限错误", "无权保存到此位置。",
                "保存时发生意外错误：\n\n{0}",
                "检查页面顺序", "导入前检查页面顺序",
                "Windows 可能按字母顺序返回文件，可通过按钮或拖放调整顺序。",
                "↑ 上移", "↓ 下移", "移除", "导入", "拖动排序",
                "AI 翻译");

            all["pl"] = Create(
                "Plik", "Ustawienia", "Nowy Tab", "Wczytaj Taby", "Otwórz Tab", "Zapisz Tab", "Zapisz jako...", "Wyjdź",
                "Widoczne strony", "Skok strony", "Język (tłumaczenia wykonane przez AI)",
                "{0} Strona", "{0} Strony", "{0} (Domyślne)", "Przywróć domyślne",
                "Ukryj panel", "Pokaż panel", "Ukryj panel podglądu", "Pokaż panel podglądu",
                "Przeglądaj tabulatury gitarowe prosto i bez rozpraszaczy",
                "Zaimportuj obrazy, aby zacząć", "Otwórz zapisany projekt .ltab",
                "Taby", "Brak tabów — dodaj, aby rozpocząć",
                "Pierwsza strona (Home)", "Wstecz (←)", "Dalej (→)", "Ostatnia strona (End)",
                "Przesuń w górę", "Przesuń w dół", "Usuń", "Akcje strony",
                "Strona {0} — {1}", "Strona {0} — {1} (Kółko: zoom, podwójne kliknięcie: reset)",
                "{0} str.", "Nowy Tab — Wybierz obrazy", "Wczytaj Taby — Wybierz obrazy", "Otwórz Tab — Wybierz projekt",
                "Zapisz Tab", "Obsługiwane obrazy", "Wszystkie pliki", "Plik projektu LeTab",
                "Niezapisane zmiany", "Projekt zawiera niezapisane zmiany. Zapisać przed kontynuowaniem?",
                "Anuluj", "Kontynuuj bez zapisywania", "Zapisz",
                "Usuń stronę", "Usuń stronę {0}", "Ta strona zostanie usunięta, a numery zaktualizowane. Kontynuować?",
                "Niektóre obrazy nie zostały zaimportowane", "Dodano: {0}. Nie udało się odczytać: {1}:", "Nie udało się odczytać: {0}:", "OK",
                "Nie można otworzyć projektu", "Nie udało się otworzyć pliku .ltab:\n\n{0}",
                "Błąd zapisu", "Nie udało się zapisać projektu.\n\n{0}",
                "Brak uprawnień", "Nie masz uprawnień do zapisu w tej lokalizacji.",
                "Nieoczekiwany błąd podczas zapisu:\n\n{0}",
                "Sprawdź kolejność stron", "Sprawdź kolejność przed importem",
                "Windows może zwrócić pliki alfabetycznie. Zmień kolejność przyciskami lub przeciągając.",
                "↑ W górę", "↓ W dół", "Usuń", "Importuj", "Przeciągnij, aby zmienić kolejność",
                "Tłumaczenia wykonane przez AI");

            all["nl"] = Create(
                "Bestand", "Instellingen", "Nieuwe Tab", "Tabs laden", "Tab openen", "Tab opslaan", "Opslaan als...", "Afsluiten",
                "Zichtbare pagina's", "Paginastap", "Taal (vertalingen gemaakt met AI)",
                "{0} Pagina", "{0} Pagina's", "{0} (Standaard)", "Standaard herstellen",
                "Paneel verbergen", "Paneel tonen", "Voorbeeldpaneel verbergen", "Voorbeeldpaneel tonen",
                "Bekijk gitaartab-afbeeldingen eenvoudig en zonder afleiding",
                "Importeer afbeeldingen om te starten", "Open een opgeslagen .ltab-project",
                "Tabs", "Nog geen tabs, voeg er een toe om te starten",
                "Eerste pagina (Home)", "Vorige (←)", "Volgende (→)", "Laatste pagina (End)",
                "Omhoog verplaatsen", "Omlaag verplaatsen", "Verwijderen", "Pagina-acties",
                "Pagina {0} — {1}", "Pagina {0} — {1} (Muiswiel voor zoom, dubbelklik om te herstellen)",
                "{0} pagina's", "Nieuwe Tab — Afbeeldingen kiezen", "Tabs laden — Afbeeldingen kiezen", "Tab openen — Project kiezen",
                "Tab opslaan", "Ondersteunde afbeeldingen", "Alle bestanden", "LeTab-projectbestand",
                "Niet-opgeslagen wijzigingen", "Er zijn niet-opgeslagen wijzigingen. Wilt u opslaan voordat u doorgaat?",
                "Annuleren", "Doorgaan zonder opslaan", "Opslaan",
                "Pagina verwijderen", "Pagina {0} verwijderen", "Deze pagina wordt verwijderd en de overige nummers bijgewerkt. Doorgaan?",
                "Sommige afbeeldingen konden niet worden geïmporteerd", "{0} toegevoegd. {1} niet leesbaar:", "{0} niet leesbaar:", "OK",
                "Kan project niet openen", "Het .ltab-bestand kon niet worden geopend:\n\n{0}",
                "Opslagfout", "Kan project niet opslaan.\n\n{0}",
                "Toegang geweigerd", "Geen toestemming om op deze locatie op te slaan.",
                "Onverwachte fout bij opslaan:\n\n{0}",
                "Paginavolgorde controleren", "Volgorde controleren voor import",
                "Windows kan bestanden alfabetisch teruggeven. Herschik met knoppen of slepen.",
                "↑ Omhoog", "↓ Omlaag", "Verwijderen", "Importeren", "Sleep om te herschikken",
                "Vertalingen gemaakt met AI");

            return all;
        }

        private static Dictionary<string, string> Create(
            string menuFile, string menuSettings, string newTab, string loadTabs, string openTab, string saveTab, string saveAs, string exit,
            string visiblePages, string pageStep, string languageMenu,
            string onePageFmt, string multiPageFmt, string defaultFmt, string resetDefault,
            string hidePanel, string showPanel, string hidePanelTip, string showPanelTip,
            string welcomeSubtitle, string welcomeNewSub, string welcomeOpenSub,
            string tabsHeader, string emptyTabs,
            string navFirst, string navPrev, string navNext, string navLast,
            string moveUp, string moveDown, string delete, string pageActions,
            string thumbTipFmt, string viewportTipFmt,
            string pageCountFmt, string dlgNewTitle, string dlgLoadTitle, string dlgOpenTitle,
            string dlgSaveTitle, string supportedImages, string allFiles, string ltabProjectFile,
            string unsavedTitle, string unsavedBody, string cancel, string discard, string save,
            string deleteTitle, string deletePageTitleFmt, string deleteBody,
            string importErrTitle, string importErrSomeFmt, string importErrAllFmt, string ok,
            string openErrTitle, string openErrBodyFmt,
            string saveErrTitle, string saveErrBodyFmt,
            string permErrTitle, string permErrBody, string unexpectedSaveErrFmt,
            string orderTitle, string orderHeading, string orderSub,
            string orderUp, string orderDown, string orderRemove, string orderImport, string orderDragTip,
            string aiNotice)
        {
            Dictionary<string, string> d = new Dictionary<string, string>();
            d["menu_file"] = menuFile;
            d["menu_settings"] = menuSettings;
            d["new_tab"] = newTab;
            d["load_tabs"] = loadTabs;
            d["open_tab"] = openTab;
            d["save_tab"] = saveTab;
            d["save_as"] = saveAs;
            d["exit"] = exit;
            d["visible_pages"] = visiblePages;
            d["page_step"] = pageStep;
            d["language_menu"] = languageMenu;
            d["one_page_fmt"] = onePageFmt;
            d["multi_page_fmt"] = multiPageFmt;
            d["default_fmt"] = defaultFmt;
            d["reset_default"] = resetDefault;
            d["hide_panel"] = hidePanel;
            d["show_panel"] = showPanel;
            d["hide_panel_tip"] = hidePanelTip;
            d["show_panel_tip"] = showPanelTip;
            d["welcome_subtitle"] = welcomeSubtitle;
            d["welcome_new_sub"] = welcomeNewSub;
            d["welcome_open_sub"] = welcomeOpenSub;
            d["tabs_header"] = tabsHeader;
            d["empty_tabs"] = emptyTabs;
            d["nav_first"] = navFirst;
            d["nav_prev"] = navPrev;
            d["nav_next"] = navNext;
            d["nav_last"] = navLast;
            d["move_up"] = moveUp;
            d["move_down"] = moveDown;
            d["delete"] = delete;
            d["page_actions"] = pageActions;
            d["thumb_tip_fmt"] = thumbTipFmt;
            d["viewport_tip_fmt"] = viewportTipFmt;
            d["page_count_fmt"] = pageCountFmt;
            d["dlg_new_title"] = dlgNewTitle;
            d["dlg_load_title"] = dlgLoadTitle;
            d["dlg_open_title"] = dlgOpenTitle;
            d["dlg_save_title"] = dlgSaveTitle;
            d["supported_images"] = supportedImages;
            d["all_files"] = allFiles;
            d["ltab_project_file"] = ltabProjectFile;
            d["unsaved_title"] = unsavedTitle;
            d["unsaved_body"] = unsavedBody;
            d["cancel"] = cancel;
            d["discard"] = discard;
            d["save"] = save;
            d["delete_title"] = deleteTitle;
            d["delete_page_title_fmt"] = deletePageTitleFmt;
            d["delete_body"] = deleteBody;
            d["import_err_title"] = importErrTitle;
            d["import_err_some_fmt"] = importErrSomeFmt;
            d["import_err_all_fmt"] = importErrAllFmt;
            d["ok"] = ok;
            d["open_err_title"] = openErrTitle;
            d["open_err_body_fmt"] = openErrBodyFmt;
            d["save_err_title"] = saveErrTitle;
            d["save_err_body_fmt"] = saveErrBodyFmt;
            d["perm_err_title"] = permErrTitle;
            d["perm_err_body"] = permErrBody;
            d["unexpected_save_err_fmt"] = unexpectedSaveErrFmt;
            d["order_title"] = orderTitle;
            d["order_heading"] = orderHeading;
            d["order_sub"] = orderSub;
            d["order_up"] = orderUp;
            d["order_down"] = orderDown;
            d["order_remove"] = orderRemove;
            d["order_import"] = orderImport;
            d["order_drag_tip"] = orderDragTip;
            d["ai_notice"] = aiNotice;
            return d;
        }
    }
}
