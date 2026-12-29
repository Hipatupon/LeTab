using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using LeTab.Services;
using Localization = LeTab.Services.Localization;

namespace LeTab.UI
{
    public class ImportOrderItem
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string FolderPath { get; set; }
        public int OrderNumber { get; set; }
    }

    public partial class ImportOrderDialog : Window
    {
        private readonly ObservableCollection<ImportOrderItem> _items;
        private Point _dragStartPoint;

        public ImportOrderDialog(IEnumerable<string> filePaths)
        {
            InitializeComponent();

            this.Title = Localization.Get("order_title");
            HeadingText.Text = Localization.Get("order_heading");
            SubHeadingText.Text = Localization.Get("order_sub");
            MoveUpButton.Content = Localization.Get("order_up");
            MoveDownButton.Content = Localization.Get("order_down");
            RemoveButton.Content = Localization.Get("order_remove");
            CancelButton.Content = Localization.Get("cancel");
            ImportButton.Content = Localization.Get("order_import");

            _items = new ObservableCollection<ImportOrderItem>();
            if (filePaths != null)
            {
                foreach (string path in filePaths)
                {
                    ImportOrderItem item = new ImportOrderItem();
                    item.FilePath = path;
                    item.FileName = Path.GetFileName(path);
                    item.FolderPath = Path.GetDirectoryName(path);
                    _items.Add(item);
                }
            }

            Renumber();
            FileListBox.ItemsSource = _items;
            FileListBox.SelectionChanged += OnSelectionChanged;
            if (_items.Count > 0)
            {
                FileListBox.SelectedIndex = 0;
            }
            UpdateButtonStates();
        }

        public List<string> OrderedFilePaths
        {
            get
            {
                List<string> paths = new List<string>();
                foreach (ImportOrderItem item in _items)
                {
                    paths.Add(item.FilePath);
                }
                return paths;
            }
        }

        private void Renumber()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].OrderNumber = i + 1;
            }
            if (FileListBox != null)
            {
                FileListBox.Items.Refresh();
            }
        }

        private void UpdateButtonStates()
        {
            int idx = FileListBox.SelectedIndex;
            MoveUpButton.IsEnabled = idx > 0;
            MoveDownButton.IsEnabled = idx >= 0 && idx < _items.Count - 1;
            RemoveButton.IsEnabled = idx >= 0;
            ImportButton.IsEnabled = _items.Count > 0;
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateButtonStates();
        }

        private void OnMoveUpClick(object sender, RoutedEventArgs e)
        {
            int idx = FileListBox.SelectedIndex;
            if (idx <= 0) return;

            ImportOrderItem item = _items[idx];
            _items.RemoveAt(idx);
            _items.Insert(idx - 1, item);
            Renumber();
            FileListBox.SelectedIndex = idx - 1;
            FileListBox.ScrollIntoView(item);
            UpdateButtonStates();
        }

        private void OnMoveDownClick(object sender, RoutedEventArgs e)
        {
            int idx = FileListBox.SelectedIndex;
            if (idx < 0 || idx >= _items.Count - 1) return;

            ImportOrderItem item = _items[idx];
            _items.RemoveAt(idx);
            _items.Insert(idx + 1, item);
            Renumber();
            FileListBox.SelectedIndex = idx + 1;
            FileListBox.ScrollIntoView(item);
            UpdateButtonStates();
        }

        private void OnRemoveClick(object sender, RoutedEventArgs e)
        {
            int idx = FileListBox.SelectedIndex;
            if (idx < 0) return;

            _items.RemoveAt(idx);
            Renumber();
            if (_items.Count > 0)
            {
                FileListBox.SelectedIndex = Math.Min(idx, _items.Count - 1);
            }
            UpdateButtonStates();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void OnImportClick(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        private void OnListMouseDown(object sender, MouseButtonEventArgs e)
        {
            _dragStartPoint = e.GetPosition(null);
        }

        private void OnListMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed)
            {
                return;
            }

            Point current = e.GetPosition(null);
            Vector diff = _dragStartPoint - current;
            if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
            {
                ListBoxItem listBoxItem = FindAncestor<ListBoxItem>((DependencyObject)e.OriginalSource);
                if (listBoxItem == null) return;

                ImportOrderItem data = listBoxItem.DataContext as ImportOrderItem;
                if (data == null) return;

                DragDrop.DoDragDrop(listBoxItem, data, DragDropEffects.Move);
            }
        }

        private void OnListDragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(ImportOrderItem)))
            {
                e.Effects = DragDropEffects.Move;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void OnListDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(ImportOrderItem)))
            {
                return;
            }

            ImportOrderItem droppedData = e.Data.GetData(typeof(ImportOrderItem)) as ImportOrderItem;
            if (droppedData == null) return;

            ListBoxItem targetItem = FindAncestor<ListBoxItem>((DependencyObject)e.OriginalSource);
            int oldIndex = _items.IndexOf(droppedData);
            if (oldIndex < 0) return;

            int newIndex;
            if (targetItem != null && targetItem.DataContext is ImportOrderItem)
            {
                newIndex = _items.IndexOf((ImportOrderItem)targetItem.DataContext);
            }
            else
            {
                newIndex = _items.Count - 1;
            }

            if (newIndex < 0 || newIndex == oldIndex) return;

            _items.RemoveAt(oldIndex);
            _items.Insert(newIndex, droppedData);
            Renumber();
            FileListBox.SelectedIndex = newIndex;
            UpdateButtonStates();
        }

        private static T FindAncestor<T>(DependencyObject current) where T : DependencyObject
        {
            while (current != null)
            {
                if (current is T)
                {
                    return (T)current;
                }
                current = System.Windows.Media.VisualTreeHelper.GetParent(current);
            }
            return null;
        }
    }
}
