using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using LeTab.Models;
using LeTab.Services;
using Localization = LeTab.Services.Localization;
using Microsoft.Win32;

namespace LeTab.UI
{
    public enum UnsavedDecision
    {
        Save,
        Discard,
        Cancel
    }

    public partial class MainWindow : Window
    {
        private readonly SettingsManager _settingsManager;
        private readonly AppSettings _settings;
        private readonly ImageService _imageService;
        private readonly ProjectSerializer _serializer;
        private readonly ProjectManager _projectManager;
        private readonly NavigationController _navigation;

        private readonly List<PageViewport> _activeViewports;
        private readonly List<Border> _thumbnailCards;

        private readonly SolidColorBrush _thumbBorderActive;
        private readonly SolidColorBrush _thumbBorderInactive;
        private readonly SolidColorBrush _thumbCardBg;
        private readonly SolidColorBrush _badgeBg;
        private readonly SolidColorBrush _badgeFg;
        private readonly SolidColorBrush _badgeActiveBg;
        private readonly SolidColorBrush _badgeActiveFg;

        private string _pendingInitialProjectPath;
        private bool _isPreviewPanelVisible = true;

        public MainWindow()
            : this(null)
        {
        }

        public MainWindow(string initialProjectPath)
        {
            InitializeComponent();

            _settingsManager = new SettingsManager();
            _settings = _settingsManager.Load();
            Localization.SetLanguage(_settings.Language);
            _imageService = new ImageService();
            _serializer = new ProjectSerializer(_imageService);
            _projectManager = new ProjectManager();
            _navigation = new NavigationController(_settings);

            _activeViewports = new List<PageViewport>();
            _thumbnailCards = new List<Border>();

            _thumbBorderActive = new SolidColorBrush(Color.FromRgb(245, 197, 24));   // #F5C518
            _thumbBorderInactive = new SolidColorBrush(Color.FromRgb(42, 48, 58));   // #2A303A
            _thumbCardBg = new SolidColorBrush(Color.FromRgb(28, 32, 39));           // #1C2027
            _badgeBg = new SolidColorBrush(Color.FromArgb(220, 14, 16, 20));
            _badgeFg = new SolidColorBrush(Color.FromRgb(236, 239, 244));
            _badgeActiveBg = new SolidColorBrush(Color.FromRgb(245, 197, 24));
            _badgeActiveFg = new SolidColorBrush(Color.FromRgb(20, 22, 26));

            _thumbBorderActive.Freeze();
            _thumbBorderInactive.Freeze();
            _thumbCardBg.Freeze();
            _badgeBg.Freeze();
            _badgeFg.Freeze();
            _badgeActiveBg.Freeze();
            _badgeActiveFg.Freeze();

            _pendingInitialProjectPath = initialProjectPath;
            _projectManager.ProjectChanged += OnProjectChanged;

            ApplyLocalization();
            RebuildSettingsMenus();
            RefreshUI(true);

            this.Loaded += OnMainWindowLoaded;
        }

        private void OnMainWindowLoaded(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_pendingInitialProjectPath))
            {
                string path = _pendingInitialProjectPath;
                _pendingInitialProjectPath = null;
                OpenProjectFromPath(path);
            }
        }

        /// <summary>
        /// Test/önizleme amacıyla doğrudan proje yüklemeye izin verir.
        /// </summary>
        public void LoadProjectForPreview(Project project, int firstVisibleIndex)
        {
            _projectManager.LoadProject(project);
            _navigation.SetFirstVisibleIndex(firstVisibleIndex, _projectManager.PageCount);
            RefreshUI(true);
        }

        private void OnProjectChanged(object sender, EventArgs e)
        {
            _navigation.ClampForPageCount(_projectManager.PageCount);
            RefreshUI(false);
        }

        private void ApplyLocalization()
        {
            FileMenu.Header = Localization.Get("menu_file");
            NewTabMenuItem.Header = Localization.Get("new_tab");
            LoadTabsMenuItem.Header = Localization.Get("load_tabs");
            OpenTabMenuItem.Header = Localization.Get("open_tab");
            SaveMenuItem.Header = Localization.Get("save_tab");
            SaveAsMenuItem.Header = Localization.Get("save_as");
            ExitMenuItem.Header = Localization.Get("exit");

            SettingsMenu.Header = Localization.Get("menu_settings");
            VisibleCountMenu.Header = Localization.Get("visible_pages");
            Visible1Item.Header = Localization.Format("one_page_fmt", 1);
            Visible2Item.Header = Localization.Format("multi_page_fmt", 2);
            Visible3Item.Header = Localization.Format("multi_page_fmt", 3);
            Visible4Item.Header = Localization.Format("multi_page_fmt", 4);
            PageStepMenu.Header = Localization.Get("page_step");
            LanguageMenu.Header = Localization.Get("language_menu");

            WelcomeSubtitleText.Text = Localization.Get("welcome_subtitle");
            WelcomeNewTitleText.Text = Localization.Get("new_tab");
            WelcomeNewSubText.Text = Localization.Get("welcome_new_sub");
            WelcomeNewButton.ToolTip = Localization.Get("welcome_new_sub");
            WelcomeOpenTitleText.Text = Localization.Get("open_tab");
            WelcomeOpenSubText.Text = Localization.Get("welcome_open_sub");
            WelcomeOpenButton.ToolTip = Localization.Get("welcome_open_sub");

            TabsHeaderText.Text = Localization.Get("tabs_header");
            EmptyTabsText.Text = Localization.Get("empty_tabs");

            FirstButton.ToolTip = Localization.Get("nav_first");
            PrevButton.ToolTip = Localization.Get("nav_prev");
            NextButton.ToolTip = Localization.Get("nav_next");
            LastButton.ToolTip = Localization.Get("nav_last");

            UpdatePreviewToggleLabel();
            UpdateWindowTitle();
        }

        private void UpdatePreviewToggleLabel()
        {
            if (_isPreviewPanelVisible)
            {
                TogglePreviewPanelText.Text = Localization.Get("hide_panel");
                TogglePreviewPanelButton.ToolTip = Localization.Get("hide_panel_tip");
            }
            else
            {
                TogglePreviewPanelText.Text = Localization.Get("show_panel");
                TogglePreviewPanelButton.ToolTip = Localization.Get("show_panel_tip");
            }
        }

        private void RebuildSettingsMenus()
        {
            int visible = _navigation.VisiblePageCount;
            Visible1Item.IsChecked = (visible == 1);
            Visible2Item.IsChecked = (visible == 2);
            Visible3Item.IsChecked = (visible == 3);
            Visible4Item.IsChecked = (visible == 4);

            PageStepMenu.Items.Clear();
            int defaultStep = AppSettings.GetDefaultPageStep(visible);
            int maxStep = AppSettings.GetMaxPageStep(visible);
            for (int step = 1; step <= maxStep; step++)
            {
                MenuItem item = new MenuItem();
                string label = (step == defaultStep)
                    ? Localization.Format("default_fmt", step)
                    : string.Format("{0}", step);
                item.Header = label;
                item.Tag = step;
                item.IsCheckable = true;
                item.IsChecked = (_navigation.PageStep == step);
                item.Click += OnPageStepClick;
                PageStepMenu.Items.Add(item);
            }

            Separator sep = new Separator();
            sep.Style = (Style)FindResource("DarkMenuSeparator");
            PageStepMenu.Items.Add(sep);

            MenuItem resetItem = new MenuItem();
            resetItem.Header = Localization.Get("reset_default");
            resetItem.IsEnabled = _navigation.PageStepIsManual;
            resetItem.Click += OnResetPageStepClick;
            PageStepMenu.Items.Add(resetItem);

            // Dil alt menüsü
            LanguageMenu.Items.Clear();
            foreach (LanguageOption lang in Localization.Languages)
            {
                MenuItem langItem = new MenuItem();
                langItem.Header = lang.NativeName;
                langItem.Tag = lang.Code;
                langItem.IsCheckable = true;
                langItem.IsChecked = string.Equals(Localization.CurrentLanguage, lang.Code, StringComparison.OrdinalIgnoreCase);
                langItem.Click += OnLanguageSelectClick;
                LanguageMenu.Items.Add(langItem);
            }
        }

        private void OnLanguageSelectClick(object sender, RoutedEventArgs e)
        {
            MenuItem item = sender as MenuItem;
            if (item == null || item.Tag == null) return;

            string code = item.Tag.ToString();
            Localization.SetLanguage(code);
            _settings.Language = Localization.CurrentLanguage;
            SaveCurrentSettings();
            ApplyLocalization();
            RebuildSettingsMenus();
            RefreshUI(false);
        }

        private void SaveCurrentSettings()
        {
            _navigation.ExportToSettings(_settings);
            _settingsManager.Save(_settings);
        }

        private void RefreshUI(bool scrollActiveThumbnail)
        {
            bool hasPages = _projectManager.HasProject;
            int totalPages = _projectManager.PageCount;

            SaveMenuItem.IsEnabled = hasPages;
            SaveAsMenuItem.IsEnabled = hasPages;

            UpdateWindowTitle();

            if (!hasPages)
            {
                WelcomeView.Visibility = Visibility.Visible;
                ViewerView.Visibility = Visibility.Collapsed;
                ThumbnailsEmptyState.Visibility = Visibility.Visible;
                ThumbnailsScrollViewer.Visibility = Visibility.Collapsed;
                PageCountBadge.Visibility = Visibility.Collapsed;
                PagesHostGrid.Children.Clear();
                PagesHostGrid.ColumnDefinitions.Clear();
                _activeViewports.Clear();
                ThumbnailsPanel.Children.Clear();
                _thumbnailCards.Clear();
                return;
            }

            WelcomeView.Visibility = Visibility.Collapsed;
            ViewerView.Visibility = Visibility.Visible;
            ThumbnailsEmptyState.Visibility = Visibility.Collapsed;
            ThumbnailsScrollViewer.Visibility = Visibility.Visible;
            PageCountBadge.Visibility = Visibility.Visible;
            PageCountBadgeText.Text = totalPages.ToString();

            _navigation.ClampForPageCount(totalPages);
            RenderActivePages();
            RenderThumbnails(scrollActiveThumbnail);
            UpdateNavigationControls();
        }

        private void UpdateWindowTitle()
        {
            if (!_projectManager.HasProject)
            {
                this.Title = "LeTab";
                ProjectStatusText.Text = "";
                return;
            }

            Project project = _projectManager.CurrentProject;
            string name = string.IsNullOrWhiteSpace(project.Name) ? "Yeni Tab" : project.Name;
            string dirtyMark = project.IsDirty ? " *" : "";
            this.Title = string.Format("LeTab — {0}{1}", name, dirtyMark);
            ProjectStatusText.Text = string.Format("{0}{1}  •  {2}", name, dirtyMark, Localization.Format("page_count_fmt", project.Pages.Count));
        }

        private void RenderActivePages()
        {
            Project project = _projectManager.CurrentProject;
            if (project == null || project.Pages.Count == 0)
            {
                return;
            }

            int total = project.Pages.Count;
            int first = _navigation.FirstVisibleIndex;
            int count = _navigation.GetEffectiveVisibleCount(total);

            // Sütun sayısı değiştiyse yeniden kur
            if (PagesHostGrid.ColumnDefinitions.Count != count)
            {
                PagesHostGrid.Children.Clear();
                PagesHostGrid.ColumnDefinitions.Clear();
                _activeViewports.Clear();

                for (int i = 0; i < count; i++)
                {
                    ColumnDefinition col = new ColumnDefinition();
                    col.Width = new GridLength(1, GridUnitType.Star);
                    PagesHostGrid.ColumnDefinitions.Add(col);

                    PageViewport viewport = new PageViewport();
                    viewport.Margin = new Thickness(5, 0, 5, 0);
                    Grid.SetColumn(viewport, i);
                    PagesHostGrid.Children.Add(viewport);
                    _activeViewports.Add(viewport);
                }
            }

            for (int i = 0; i < count; i++)
            {
                int pageIndex = first + i;
                _activeViewports[i].SetPage(project.Pages[pageIndex], pageIndex + 1);
            }
        }

        private void RenderThumbnails(bool scrollIntoView)
        {
            Project project = _projectManager.CurrentProject;
            if (project == null)
            {
                return;
            }

            int total = project.Pages.Count;
            ThumbnailsPanel.Children.Clear();
            _thumbnailCards.Clear();

            Border firstActiveCard = null;
            Border lastActiveCard = null;

            for (int i = 0; i < total; i++)
            {
                int pageIndex = i;
                PageItem page = project.Pages[i];
                bool isActive = _navigation.IsPageVisible(i, total);

                Border card = CreateThumbnailCard(page, pageIndex, total, isActive);
                ThumbnailsPanel.Children.Add(card);
                _thumbnailCards.Add(card);

                if (isActive)
                {
                    if (firstActiveCard == null)
                    {
                        firstActiveCard = card;
                    }
                    lastActiveCard = card;
                }
            }

            if (scrollIntoView && firstActiveCard != null)
            {
                ScrollActiveThumbnailsIntoView(firstActiveCard, lastActiveCard);
            }
        }

        private void ScrollActiveThumbnailsIntoView(Border firstActiveCard, Border lastActiveCard)
        {
            if (firstActiveCard == null || ThumbnailsScrollViewer == null || ThumbnailsPanel == null)
            {
                return;
            }

            // Kart yerleşimi güncellenmişse doğrudan ilk aktif kartı üste hizalayarak tüm grubu göster.
            this.Dispatcher.BeginInvoke(new Action(delegate
            {
                try
                {
                    if (!ThumbnailsPanel.IsAncestorOf(firstActiveCard))
                    {
                        return;
                    }
                    Point topLeft = firstActiveCard.TranslatePoint(new Point(0, 0), ThumbnailsPanel);
                    double targetOffset = Math.Max(0, topLeft.Y - 6);
                    ThumbnailsScrollViewer.ScrollToVerticalOffset(targetOffset);
                }
                catch
                {
                    firstActiveCard.BringIntoView();
                }
            }), System.Windows.Threading.DispatcherPriority.Loaded);
        }

        private void UpdateThumbnailHighlights(bool scrollIntoView)
        {
            Project project = _projectManager.CurrentProject;
            if (project == null) return;
            int total = project.Pages.Count;

            Border firstActiveCard = null;
            Border lastActiveCard = null;

            for (int i = 0; i < _thumbnailCards.Count && i < total; i++)
            {
                bool isActive = _navigation.IsPageVisible(i, total);
                Border card = _thumbnailCards[i];
                card.BorderBrush = isActive ? _thumbBorderActive : _thumbBorderInactive;
                card.BorderThickness = isActive ? new Thickness(3) : new Thickness(1);
                card.Padding = isActive ? new Thickness(2) : new Thickness(4);

                Grid inner = card.Child as Grid;
                if (inner != null && inner.Children.Count > 1)
                {
                    Border numBadge = inner.Children[1] as Border;
                    if (numBadge != null)
                    {
                        numBadge.Background = isActive ? _badgeActiveBg : _badgeBg;
                        TextBlock tb = numBadge.Child as TextBlock;
                        if (tb != null)
                        {
                            tb.Foreground = isActive ? _badgeActiveFg : _badgeFg;
                        }
                    }
                }

                if (isActive)
                {
                    if (firstActiveCard == null)
                    {
                        firstActiveCard = card;
                    }
                    lastActiveCard = card;
                }
            }

            if (scrollIntoView && firstActiveCard != null)
            {
                ScrollActiveThumbnailsIntoView(firstActiveCard, lastActiveCard);
            }
        }

        private Border CreateThumbnailCard(PageItem page, int pageIndex, int totalPages, bool isActive)
        {
            Border card = new Border();
            card.Background = _thumbCardBg;
            card.BorderBrush = isActive ? _thumbBorderActive : _thumbBorderInactive;
            card.BorderThickness = isActive ? new Thickness(3) : new Thickness(1);
            card.CornerRadius = new CornerRadius(7);
            card.Margin = new Thickness(0, 0, 0, 9);
            card.Padding = isActive ? new Thickness(2) : new Thickness(4);
            card.Cursor = Cursors.Hand;
            card.SnapsToDevicePixels = true;
            card.ClipToBounds = true;
            card.Tag = pageIndex;
            card.ToolTip = Localization.Format("thumb_tip_fmt", pageIndex + 1, page.OriginalFileName ?? "");

            Grid inner = new Grid();
            inner.MinHeight = 86;

            // Küçük önizleme görseli
            Image img = new Image();
            img.Source = page.Thumbnail ?? page.FullImage;
            img.Stretch = Stretch.Uniform;
            img.MaxHeight = 205;
            RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.HighQuality);
            img.HorizontalAlignment = HorizontalAlignment.Center;
            img.VerticalAlignment = VerticalAlignment.Center;
            inner.Children.Add(img);

            // Sol üst sayfa sıra numarası
            Border numBadge = new Border();
            numBadge.Background = isActive ? _badgeActiveBg : _badgeBg;
            numBadge.CornerRadius = new CornerRadius(5);
            numBadge.Padding = new Thickness(7, 2, 7, 2);
            numBadge.Margin = new Thickness(4, 4, 0, 0);
            numBadge.HorizontalAlignment = HorizontalAlignment.Left;
            numBadge.VerticalAlignment = VerticalAlignment.Top;
            numBadge.IsHitTestVisible = false;

            TextBlock numText = new TextBlock();
            numText.Text = (pageIndex + 1).ToString();
            numText.FontSize = 11.5;
            numText.FontWeight = FontWeights.Bold;
            numText.Foreground = isActive ? _badgeActiveFg : _badgeFg;
            numBadge.Child = numText;
            inner.Children.Add(numBadge);

            // Sağ üst üç nokta menü butonu
            Button menuBtn = CreateThreeDotButton(pageIndex, totalPages);
            menuBtn.HorizontalAlignment = HorizontalAlignment.Right;
            menuBtn.VerticalAlignment = VerticalAlignment.Top;
            menuBtn.Margin = new Thickness(0, 4, 4, 0);
            inner.Children.Add(menuBtn);

            card.Child = inner;

            // Karta tıklanınca seçili sayfayı ilk görünür sayfa yap
            card.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs args)
            {
                if (args.OriginalSource is DependencyObject)
                {
                    if (IsDescendantOfButton((DependencyObject)args.OriginalSource))
                    {
                        return;
                    }
                }
                _navigation.SelectPage(pageIndex, _projectManager.PageCount);
                RenderActivePages();
                UpdateThumbnailHighlights(true);
                UpdateNavigationControls();
            };

            return card;
        }

        private Button CreateThreeDotButton(int pageIndex, int totalPages)
        {
            Button btn = new Button();
            btn.Width = 26;
            btn.Height = 26;
            btn.Cursor = Cursors.Hand;
            btn.ToolTip = Localization.Get("page_actions");
            btn.FocusVisualStyle = null;
            btn.Background = new SolidColorBrush(Color.FromArgb(215, 16, 18, 22));
            btn.BorderBrush = new SolidColorBrush(Color.FromArgb(180, 62, 70, 84));
            btn.BorderThickness = new Thickness(1);

            TextBlock dots = new TextBlock();
            dots.Text = "⋮";
            dots.FontSize = 15;
            dots.FontWeight = FontWeights.Bold;
            dots.Foreground = new SolidColorBrush(Color.FromRgb(236, 239, 244));
            dots.HorizontalAlignment = HorizontalAlignment.Center;
            dots.VerticalAlignment = VerticalAlignment.Center;
            dots.Margin = new Thickness(0, -1, 0, 0);
            btn.Content = dots;

            // Sade koyu şablon
            ControlTemplate template = new ControlTemplate(typeof(Button));
            FrameworkElementFactory borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            borderFactory.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Button.BorderBrushProperty));
            borderFactory.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Button.BorderThicknessProperty));
            borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(5));

            FrameworkElementFactory contentFactory = new FrameworkElementFactory(typeof(ContentPresenter));
            contentFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            contentFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            borderFactory.AppendChild(contentFactory);
            template.VisualTree = borderFactory;
            btn.Template = template;

            // Sağ üst menü
            ContextMenu menu = new ContextMenu();

            MenuItem moveUpItem = new MenuItem();
            moveUpItem.Header = Localization.Get("move_up");
            moveUpItem.IsEnabled = (pageIndex > 0);
            moveUpItem.Click += delegate(object s, RoutedEventArgs e)
            {
                _projectManager.MovePageUp(pageIndex);
            };
            menu.Items.Add(moveUpItem);

            MenuItem moveDownItem = new MenuItem();
            moveDownItem.Header = Localization.Get("move_down");
            moveDownItem.IsEnabled = (pageIndex < totalPages - 1);
            moveDownItem.Click += delegate(object s, RoutedEventArgs e)
            {
                _projectManager.MovePageDown(pageIndex);
            };
            menu.Items.Add(moveDownItem);

            Separator sep = new Separator();
            sep.Style = (Style)FindResource("DarkMenuSeparator");
            menu.Items.Add(sep);

            MenuItem deleteItem = new MenuItem();
            deleteItem.Header = Localization.Get("delete");
            deleteItem.Foreground = new SolidColorBrush(Color.FromRgb(235, 110, 110));
            deleteItem.Click += delegate(object s, RoutedEventArgs e)
            {
                if (ConfirmDeletePage(pageIndex + 1))
                {
                    _projectManager.DeletePage(pageIndex);
                }
            };
            menu.Items.Add(deleteItem);

            btn.ContextMenu = menu;

            btn.Click += delegate(object s, RoutedEventArgs e)
            {
                e.Handled = true;
                menu.PlacementTarget = btn;
                menu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
                menu.IsOpen = true;
            };

            return btn;
        }

        private static bool IsDescendantOfButton(DependencyObject element)
        {
            while (element != null)
            {
                if (element is Button)
                {
                    return true;
                }
                element = VisualTreeHelper.GetParent(element);
            }
            return false;
        }

        private void UpdateNavigationControls()
        {
            int total = _projectManager.PageCount;
            bool canBack = _navigation.CanGoBack(total);
            bool canFwd = _navigation.CanGoForward(total);

            FirstButton.IsEnabled = canBack;
            PrevButton.IsEnabled = canBack;
            NextButton.IsEnabled = canFwd;
            LastButton.IsEnabled = canFwd;

            if (total <= 0)
            {
                PageRangeText.Text = "";
                return;
            }

            int startNum = _navigation.FirstVisibleIndex + 1;
            int endNum = _navigation.FirstVisibleIndex + _navigation.GetEffectiveVisibleCount(total);
            if (startNum == endNum)
            {
                PageRangeText.Text = string.Format("{0} / {1}", startNum, total);
            }
            else
            {
                PageRangeText.Text = string.Format("{0}–{1} / {2}", startNum, endNum, total);
            }
        }

        #region Menü ve İşlem Olayları

        private void OnNewTabClick(object sender, RoutedEventArgs e)
        {
            if (!ResolveUnsavedChanges())
            {
                return;
            }

            List<string> files = PromptImageFiles(Localization.Get("dlg_new_title"));
            if (files == null || files.Count == 0)
            {
                return;
            }

            ImageImportBatchResult batch = ImportWithFeedback(files);
            if (batch.Pages.Count > 0)
            {
                _navigation.GoFirst();
                _projectManager.SetNewProject(batch.Pages, "Yeni Tab");
            }
        }

        private void OnLoadImagesClick(object sender, RoutedEventArgs e)
        {
            List<string> files = PromptImageFiles(Localization.Get("dlg_load_title"));
            if (files == null || files.Count == 0)
            {
                return;
            }

            ImageImportBatchResult batch = ImportWithFeedback(files);
            if (batch.Pages.Count > 0)
            {
                if (!_projectManager.HasProject)
                {
                    _navigation.GoFirst();
                    _projectManager.SetNewProject(batch.Pages, "Yeni Tab");
                }
                else
                {
                    _projectManager.AddPages(batch.Pages);
                }
            }
        }

        private List<string> PromptImageFiles(string title)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = title;
            dialog.Filter = ImageService.BuildFileDialogFilter();
            dialog.Multiselect = true;
            dialog.CheckFileExists = true;

            bool? ok = dialog.ShowDialog(this);
            if (ok != true || dialog.FileNames == null || dialog.FileNames.Length == 0)
            {
                return null;
            }

            List<string> selected = new List<string>(dialog.FileNames);

            // Windows dosya penceresi seçilen sırayı alfabetik döndürebilir;
            // birden fazla görselde kullanıcıya sırayı kontrol/düzenleme imkânı sun.
            if (selected.Count > 1)
            {
                ImportOrderDialog orderDialog = new ImportOrderDialog(selected);
                orderDialog.Owner = this;
                if (orderDialog.ShowDialog() != true)
                {
                    return null;
                }
                return orderDialog.OrderedFilePaths;
            }

            return selected;
        }

        private ImageImportBatchResult ImportWithFeedback(List<string> files)
        {
            Cursor oldCursor = this.Cursor;
            this.Cursor = Cursors.Wait;
            ImageImportBatchResult batch;
            try
            {
                batch = _imageService.ImportFiles(files);
            }
            finally
            {
                this.Cursor = oldCursor;
            }

            if (batch.Errors.Count > 0)
            {
                ShowImportErrorsDialog(batch.Errors, batch.Pages.Count);
            }

            return batch;
        }

        private void OnOpenProjectClick(object sender, RoutedEventArgs e)
        {
            if (!ResolveUnsavedChanges())
            {
                return;
            }

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = Localization.Get("dlg_open_title");
            dialog.Filter = ProjectSerializer.BuildOpenFileFilter();
            dialog.Multiselect = false;
            dialog.CheckFileExists = true;

            if (dialog.ShowDialog(this) != true || string.IsNullOrWhiteSpace(dialog.FileName))
            {
                return;
            }

            OpenProjectFromPath(dialog.FileName);
        }

        private void OpenProjectFromPath(string filePath)
        {
            Cursor oldCursor = this.Cursor;
            this.Cursor = Cursors.Wait;
            try
            {
                Project loaded = _serializer.Load(filePath);
                _navigation.SetFirstVisibleIndex(loaded.LastFirstVisibleIndex, loaded.Pages.Count);
                _projectManager.LoadProject(loaded);
            }
            catch (Exception ex)
            {
                ShowDarkInfoDialog(
                    Localization.Get("open_err_title"),
                    Localization.Format("open_err_body_fmt", ex.Message),
                    true);
            }
            finally
            {
                this.Cursor = oldCursor;
            }
        }

        private void OnSaveProjectClick(object sender, RoutedEventArgs e)
        {
            SaveCurrentProject(false);
        }

        private void OnSaveProjectAsClick(object sender, RoutedEventArgs e)
        {
            SaveCurrentProject(true);
        }

        private bool SaveCurrentProject(bool forceSaveAs)
        {
            if (!_projectManager.HasProject)
            {
                return false;
            }

            Project project = _projectManager.CurrentProject;
            string targetPath = project.FilePath;

            if (forceSaveAs || string.IsNullOrWhiteSpace(targetPath))
            {
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Title = Localization.Get("dlg_save_title");
                dialog.Filter = ProjectSerializer.BuildSaveFileFilter();
                dialog.DefaultExt = ProjectSerializer.FileExtension;
                dialog.AddExtension = true;
                dialog.FileName = string.IsNullOrWhiteSpace(project.Name) ? "Yeni Tab" : project.Name;

                if (dialog.ShowDialog(this) != true || string.IsNullOrWhiteSpace(dialog.FileName))
                {
                    return false;
                }

                targetPath = dialog.FileName;
            }

            Cursor oldCursor = this.Cursor;
            this.Cursor = Cursors.Wait;
            try
            {
                _serializer.Save(project, targetPath, _navigation.FirstVisibleIndex);
                _projectManager.MarkSaved();
                return true;
            }
            catch (IOException ex)
            {
                ShowDarkInfoDialog(
                    Localization.Get("save_err_title"),
                    Localization.Format("save_err_body_fmt", ex.Message),
                    true);
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                ShowDarkInfoDialog(
                    Localization.Get("perm_err_title"),
                    Localization.Get("perm_err_body"),
                    true);
                return false;
            }
            catch (Exception ex)
            {
                ShowDarkInfoDialog(
                    Localization.Get("save_err_title"),
                    Localization.Format("unexpected_save_err_fmt", ex.Message),
                    true);
                return false;
            }
            finally
            {
                this.Cursor = oldCursor;
            }
        }

        private void OnVisibleCountClick(object sender, RoutedEventArgs e)
        {
            MenuItem item = sender as MenuItem;
            if (item == null || item.Tag == null) return;

            int newCount;
            if (!int.TryParse(item.Tag.ToString(), out newCount)) return;

            _navigation.SetVisiblePageCount(newCount, _projectManager.PageCount);
            SaveCurrentSettings();
            RebuildSettingsMenus();
            if (_projectManager.HasProject)
            {
                RenderActivePages();
                UpdateThumbnailHighlights(true);
                UpdateNavigationControls();
            }
        }

        private void OnPageStepClick(object sender, RoutedEventArgs e)
        {
            MenuItem item = sender as MenuItem;
            if (item == null || item.Tag == null) return;

            int newStep;
            if (!int.TryParse(item.Tag.ToString(), out newStep)) return;

            _navigation.SetPageStep(newStep);
            SaveCurrentSettings();
            RebuildSettingsMenus();
        }

        private void OnResetPageStepClick(object sender, RoutedEventArgs e)
        {
            _navigation.ResetPageStepToDefault();
            SaveCurrentSettings();
            RebuildSettingsMenus();
        }

        private void OnTogglePreviewPanelClick(object sender, RoutedEventArgs e)
        {
            _isPreviewPanelVisible = !_isPreviewPanelVisible;
            if (_isPreviewPanelVisible)
            {
                ThumbnailsColumn.Width = new GridLength(244);
                ThumbnailsPanelHost.Visibility = Visibility.Visible;
                UpdatePreviewToggleLabel();
                if (_projectManager.HasProject)
                {
                    UpdateThumbnailHighlights(true);
                }
            }
            else
            {
                ThumbnailsColumn.Width = new GridLength(0);
                ThumbnailsPanelHost.Visibility = Visibility.Collapsed;
                UpdatePreviewToggleLabel();
            }
        }

        private void OnGoFirstClick(object sender, RoutedEventArgs e)
        {
            if (!_projectManager.HasProject) return;
            _navigation.GoFirst();
            RenderActivePages();
            UpdateThumbnailHighlights(true);
            UpdateNavigationControls();
        }

        private void OnGoPrevClick(object sender, RoutedEventArgs e)
        {
            if (!_projectManager.HasProject) return;
            _navigation.GoPrevious(_projectManager.PageCount);
            RenderActivePages();
            UpdateThumbnailHighlights(true);
            UpdateNavigationControls();
        }

        private void OnGoNextClick(object sender, RoutedEventArgs e)
        {
            if (!_projectManager.HasProject) return;
            _navigation.GoNext(_projectManager.PageCount);
            RenderActivePages();
            UpdateThumbnailHighlights(true);
            UpdateNavigationControls();
        }

        private void OnGoLastClick(object sender, RoutedEventArgs e)
        {
            if (!_projectManager.HasProject) return;
            _navigation.GoLast(_projectManager.PageCount);
            RenderActivePages();
            UpdateThumbnailHighlights(true);
            UpdateNavigationControls();
        }

        private void OnExitClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void OnWindowClosing(object sender, CancelEventArgs e)
        {
            if (!ResolveUnsavedChanges())
            {
                e.Cancel = true;
            }
        }

        private void OnWindowPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (e.Key == Key.N)
                {
                    OnNewTabClick(sender, e);
                    e.Handled = true;
                }
                else if (e.Key == Key.I)
                {
                    OnLoadImagesClick(sender, e);
                    e.Handled = true;
                }
                else if (e.Key == Key.O)
                {
                    OnOpenProjectClick(sender, e);
                    e.Handled = true;
                }
                else if (e.Key == Key.S)
                {
                    OnSaveProjectClick(sender, e);
                    e.Handled = true;
                }
                return;
            }

            if (Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift) && e.Key == Key.S)
            {
                OnSaveProjectAsClick(sender, e);
                e.Handled = true;
                return;
            }

            if (!_projectManager.HasProject || Keyboard.Modifiers != ModifierKeys.None)
            {
                return;
            }

            if (e.Key == Key.Left)
            {
                OnGoPrevClick(sender, e);
                e.Handled = true;
            }
            else if (e.Key == Key.Right)
            {
                OnGoNextClick(sender, e);
                e.Handled = true;
            }
            else if (e.Key == Key.Home)
            {
                OnGoFirstClick(sender, e);
                e.Handled = true;
            }
            else if (e.Key == Key.End)
            {
                OnGoLastClick(sender, e);
                e.Handled = true;
            }
        }

        #endregion

        #region Koyu Tema Diyalog Yardımcıları

        private bool ResolveUnsavedChanges()
        {
            if (!_projectManager.IsDirty)
            {
                return true;
            }

            UnsavedDecision decision = ShowUnsavedDialog();
            if (decision == UnsavedDecision.Cancel)
            {
                return false;
            }
            if (decision == UnsavedDecision.Save)
            {
                return SaveCurrentProject(false);
            }
            return true;
        }

        private UnsavedDecision ShowUnsavedDialog()
        {
            UnsavedDecision result = UnsavedDecision.Cancel;

            Window dialog = CreateModalShell(Localization.Get("unsaved_title"), 460);
            StackPanel root = new StackPanel();
            root.Margin = new Thickness(22);

            TextBlock title = new TextBlock();
            title.Text = Localization.Get("unsaved_title");
            title.FontSize = 16.5;
            title.FontWeight = FontWeights.SemiBold;
            title.Foreground = (Brush)FindResource("TextPrimaryBrush");
            root.Children.Add(title);

            TextBlock body = new TextBlock();
            body.Text = Localization.Get("unsaved_body");
            body.FontSize = 13;
            body.Foreground = (Brush)FindResource("TextSecondaryBrush");
            body.TextWrapping = TextWrapping.Wrap;
            body.Margin = new Thickness(0, 10, 0, 22);
            root.Children.Add(body);

            StackPanel buttons = new StackPanel();
            buttons.Orientation = Orientation.Horizontal;
            buttons.HorizontalAlignment = HorizontalAlignment.Right;

            Button cancelBtn = new Button();
            cancelBtn.Content = Localization.Get("cancel");
            cancelBtn.Style = (Style)FindResource("DarkButton");
            cancelBtn.Margin = new Thickness(0, 0, 8, 0);
            cancelBtn.Click += delegate(object s, RoutedEventArgs e)
            {
                result = UnsavedDecision.Cancel;
                dialog.Close();
            };

            Button discardBtn = new Button();
            discardBtn.Content = Localization.Get("discard");
            discardBtn.Style = (Style)FindResource("DarkButton");
            discardBtn.Margin = new Thickness(0, 0, 8, 0);
            discardBtn.Click += delegate(object s, RoutedEventArgs e)
            {
                result = UnsavedDecision.Discard;
                dialog.Close();
            };

            Button saveBtn = new Button();
            saveBtn.Content = Localization.Get("save");
            saveBtn.Style = (Style)FindResource("AccentButton");
            saveBtn.IsDefault = true;
            saveBtn.MinWidth = 86;
            saveBtn.Click += delegate(object s, RoutedEventArgs e)
            {
                result = UnsavedDecision.Save;
                dialog.Close();
            };

            buttons.Children.Add(cancelBtn);
            buttons.Children.Add(discardBtn);
            buttons.Children.Add(saveBtn);
            root.Children.Add(buttons);

            dialog.Content = root;
            dialog.ShowDialog();
            return result;
        }

        private bool ConfirmDeletePage(int oneBasedPageNumber)
        {
            bool confirmed = false;

            Window dialog = CreateModalShell(Localization.Get("delete_title"), 410);
            StackPanel root = new StackPanel();
            root.Margin = new Thickness(22);

            TextBlock title = new TextBlock();
            title.Text = Localization.Format("delete_page_title_fmt", oneBasedPageNumber);
            title.FontSize = 16;
            title.FontWeight = FontWeights.SemiBold;
            title.Foreground = (Brush)FindResource("TextPrimaryBrush");
            root.Children.Add(title);

            TextBlock body = new TextBlock();
            body.Text = Localization.Get("delete_body");
            body.FontSize = 13;
            body.Foreground = (Brush)FindResource("TextSecondaryBrush");
            body.TextWrapping = TextWrapping.Wrap;
            body.Margin = new Thickness(0, 10, 0, 20);
            root.Children.Add(body);

            StackPanel buttons = new StackPanel();
            buttons.Orientation = Orientation.Horizontal;
            buttons.HorizontalAlignment = HorizontalAlignment.Right;

            Button cancelBtn = new Button();
            cancelBtn.Content = Localization.Get("cancel");
            cancelBtn.Style = (Style)FindResource("DarkButton");
            cancelBtn.Margin = new Thickness(0, 0, 8, 0);
            cancelBtn.Click += delegate(object s, RoutedEventArgs e)
            {
                confirmed = false;
                dialog.Close();
            };

            Button deleteBtn = new Button();
            deleteBtn.Content = Localization.Get("delete");
            deleteBtn.Style = (Style)FindResource("DarkButton");
            deleteBtn.Background = new SolidColorBrush(Color.FromRgb(185, 58, 58));
            deleteBtn.BorderBrush = new SolidColorBrush(Color.FromRgb(210, 75, 75));
            deleteBtn.Foreground = Brushes.White;
            deleteBtn.FontWeight = FontWeights.SemiBold;
            deleteBtn.MinWidth = 76;
            deleteBtn.Click += delegate(object s, RoutedEventArgs e)
            {
                confirmed = true;
                dialog.Close();
            };

            buttons.Children.Add(cancelBtn);
            buttons.Children.Add(deleteBtn);
            root.Children.Add(buttons);

            dialog.Content = root;
            dialog.ShowDialog();
            return confirmed;
        }

        private void ShowImportErrorsDialog(List<ImageImportError> errors, int successCount)
        {
            Window dialog = CreateModalShell(Localization.Get("import_err_title"), 520);
            dialog.MaxHeight = 460;

            Grid root = new Grid();
            root.Margin = new Thickness(22);
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            StackPanel header = new StackPanel();
            TextBlock title = new TextBlock();
            title.Text = Localization.Get("import_err_title");
            title.FontSize = 16;
            title.FontWeight = FontWeights.SemiBold;
            title.Foreground = (Brush)FindResource("TextPrimaryBrush");
            header.Children.Add(title);

            TextBlock sub = new TextBlock();
            sub.Text = successCount > 0
                ? Localization.Format("import_err_some_fmt", successCount, errors.Count)
                : Localization.Format("import_err_all_fmt", errors.Count);
            sub.FontSize = 13;
            sub.Foreground = (Brush)FindResource("TextSecondaryBrush");
            sub.Margin = new Thickness(0, 6, 0, 12);
            header.Children.Add(sub);
            Grid.SetRow(header, 0);
            root.Children.Add(header);

            Border listBox = new Border();
            listBox.Background = (Brush)FindResource("BgPanelBrush");
            listBox.BorderBrush = (Brush)FindResource("BorderSubtleBrush");
            listBox.BorderThickness = new Thickness(1);
            listBox.CornerRadius = new CornerRadius(8);
            listBox.MaxHeight = 240;

            ScrollViewer scroller = new ScrollViewer();
            scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            scroller.Padding = new Thickness(10);

            StackPanel items = new StackPanel();
            foreach (ImageImportError err in errors)
            {
                StackPanel row = new StackPanel();
                row.Margin = new Thickness(0, 0, 0, 9);

                TextBlock nameTb = new TextBlock();
                nameTb.Text = err.FileName;
                nameTb.FontWeight = FontWeights.SemiBold;
                nameTb.FontSize = 12.5;
                nameTb.Foreground = new SolidColorBrush(Color.FromRgb(235, 130, 130));
                nameTb.TextTrimming = TextTrimming.CharacterEllipsis;
                row.Children.Add(nameTb);

                TextBlock reasonTb = new TextBlock();
                reasonTb.Text = err.Reason;
                reasonTb.FontSize = 12;
                reasonTb.Foreground = (Brush)FindResource("TextSecondaryBrush");
                reasonTb.TextWrapping = TextWrapping.Wrap;
                row.Children.Add(reasonTb);

                items.Children.Add(row);
            }

            scroller.Content = items;
            listBox.Child = scroller;
            Grid.SetRow(listBox, 1);
            root.Children.Add(listBox);

            Button okBtn = new Button();
            okBtn.Content = Localization.Get("ok");
            okBtn.Style = (Style)FindResource("AccentButton");
            okBtn.HorizontalAlignment = HorizontalAlignment.Right;
            okBtn.Margin = new Thickness(0, 16, 0, 0);
            okBtn.MinWidth = 88;
            okBtn.IsDefault = true;
            okBtn.Click += delegate(object s, RoutedEventArgs e) { dialog.Close(); };
            Grid.SetRow(okBtn, 2);
            root.Children.Add(okBtn);

            dialog.Content = root;
            dialog.ShowDialog();
        }

        private void ShowDarkInfoDialog(string heading, string message, bool isError)
        {
            Window dialog = CreateModalShell(heading, 440);
            StackPanel root = new StackPanel();
            root.Margin = new Thickness(22);

            TextBlock title = new TextBlock();
            title.Text = heading;
            title.FontSize = 16;
            title.FontWeight = FontWeights.SemiBold;
            title.Foreground = isError
                ? new SolidColorBrush(Color.FromRgb(235, 115, 115))
                : (Brush)FindResource("TextPrimaryBrush");
            root.Children.Add(title);

            TextBlock body = new TextBlock();
            body.Text = message;
            body.FontSize = 13;
            body.Foreground = (Brush)FindResource("TextSecondaryBrush");
            body.TextWrapping = TextWrapping.Wrap;
            body.Margin = new Thickness(0, 10, 0, 20);
            root.Children.Add(body);

            Button okBtn = new Button();
            okBtn.Content = Localization.Get("ok");
            okBtn.Style = (Style)FindResource("AccentButton");
            okBtn.HorizontalAlignment = HorizontalAlignment.Right;
            okBtn.MinWidth = 88;
            okBtn.IsDefault = true;
            okBtn.Click += delegate(object s, RoutedEventArgs e) { dialog.Close(); };
            root.Children.Add(okBtn);

            dialog.Content = root;
            dialog.ShowDialog();
        }

        private Window CreateModalShell(string title, double width)
        {
            Window dialog = new Window();
            dialog.Title = title;
            dialog.Width = width;
            dialog.SizeToContent = SizeToContent.Height;
            dialog.ResizeMode = ResizeMode.NoResize;
            dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            dialog.Owner = this;
            dialog.ShowInTaskbar = false;
            dialog.Background = (Brush)FindResource("BgAppBrush");
            dialog.Foreground = (Brush)FindResource("TextPrimaryBrush");
            dialog.FontFamily = (FontFamily)FindResource("UiFont");
            return dialog;
        }

        #endregion
    }
}
