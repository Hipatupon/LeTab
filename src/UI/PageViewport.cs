using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using LeTab.Models;
using LeTab.Services;
using Localization = LeTab.Services.Localization;

namespace LeTab.UI
{
    /// <summary>
    /// Tek bir tab sayfasını alana sığdırarak gösteren, imleç merkezli yakınlaştırma
    /// ve yakınlaştırılmışken sol tuşla sürükleme destekleyen görüntü bileşeni.
    /// </summary>
    public class PageViewport : Border
    {
        private const double MinZoom = 1.0;
        private const double MaxZoom = 8.0;
        private const double ZoomStepFactor = 1.18;

        private readonly Grid _rootGrid;
        private readonly Canvas _canvas;
        private readonly Image _image;
        private readonly Border _pageBadge;
        private readonly TextBlock _pageBadgeText;
        private readonly Border _zoomBadge;
        private readonly TextBlock _zoomBadgeText;

        private PageItem _page;
        private bool _isPanning;
        private Point _panStartMouse;
        private double _panStartOffsetX;
        private double _panStartOffsetY;

        public PageViewport()
        {
            this.Background = new SolidColorBrush(Color.FromRgb(20, 23, 28));
            this.BorderBrush = new SolidColorBrush(Color.FromRgb(42, 48, 58));
            this.BorderThickness = new Thickness(1);
            this.CornerRadius = new CornerRadius(8);
            this.ClipToBounds = true;
            this.SnapsToDevicePixels = true;

            _rootGrid = new Grid();
            _rootGrid.ClipToBounds = true;
            _rootGrid.Background = Brushes.Transparent;

            _canvas = new Canvas();
            _canvas.ClipToBounds = true;
            _canvas.Background = Brushes.Transparent;

            _image = new Image();
            _image.Stretch = Stretch.Fill;
            RenderOptions.SetBitmapScalingMode(_image, BitmapScalingMode.HighQuality);
            _canvas.Children.Add(_image);

            _rootGrid.Children.Add(_canvas);

            // Sol üst sayfa sıra numarası etiketi
            _pageBadge = new Border();
            _pageBadge.Background = new SolidColorBrush(Color.FromArgb(215, 16, 18, 22));
            _pageBadge.BorderBrush = new SolidColorBrush(Color.FromArgb(160, 62, 70, 84));
            _pageBadge.BorderThickness = new Thickness(1);
            _pageBadge.CornerRadius = new CornerRadius(6);
            _pageBadge.Padding = new Thickness(9, 3, 9, 3);
            _pageBadge.Margin = new Thickness(10, 10, 0, 0);
            _pageBadge.HorizontalAlignment = HorizontalAlignment.Left;
            _pageBadge.VerticalAlignment = VerticalAlignment.Top;
            _pageBadge.IsHitTestVisible = false;

            _pageBadgeText = new TextBlock();
            _pageBadgeText.Foreground = new SolidColorBrush(Color.FromRgb(240, 243, 248));
            _pageBadgeText.FontFamily = new FontFamily("Segoe UI");
            _pageBadgeText.FontSize = 13;
            _pageBadgeText.FontWeight = FontWeights.SemiBold;
            _pageBadge.Child = _pageBadgeText;
            _rootGrid.Children.Add(_pageBadge);

            // Sağ üst yakınlaştırma oranı etiketi (yalnızca > %100 iken görünür)
            _zoomBadge = new Border();
            _zoomBadge.Background = new SolidColorBrush(Color.FromArgb(215, 16, 18, 22));
            _zoomBadge.BorderBrush = new SolidColorBrush(Color.FromArgb(160, 245, 197, 24));
            _zoomBadge.BorderThickness = new Thickness(1);
            _zoomBadge.CornerRadius = new CornerRadius(6);
            _zoomBadge.Padding = new Thickness(8, 3, 8, 3);
            _zoomBadge.Margin = new Thickness(0, 10, 10, 0);
            _zoomBadge.HorizontalAlignment = HorizontalAlignment.Right;
            _zoomBadge.VerticalAlignment = VerticalAlignment.Top;
            _zoomBadge.Visibility = Visibility.Collapsed;
            _zoomBadge.IsHitTestVisible = false;

            _zoomBadgeText = new TextBlock();
            _zoomBadgeText.Foreground = new SolidColorBrush(Color.FromRgb(245, 197, 24));
            _zoomBadgeText.FontFamily = new FontFamily("Segoe UI");
            _zoomBadgeText.FontSize = 11.5;
            _zoomBadgeText.FontWeight = FontWeights.SemiBold;
            _zoomBadge.Child = _zoomBadgeText;
            _rootGrid.Children.Add(_zoomBadge);

            this.Child = _rootGrid;

            this.SizeChanged += OnViewportSizeChanged;
            this.PreviewMouseWheel += OnViewportMouseWheel;
            this.MouseLeftButtonDown += OnViewportMouseLeftButtonDown;
            this.MouseMove += OnViewportMouseMove;
            this.MouseLeftButtonUp += OnViewportMouseLeftButtonUp;
            this.LostMouseCapture += OnViewportLostMouseCapture;
        }

        public PageItem Page
        {
            get { return _page; }
        }

        public void SetPage(PageItem page, int oneBasedPageNumber)
        {
            EndPan();
            _page = page;

            if (_page == null || _page.FullImage == null)
            {
                _image.Source = null;
                _pageBadgeText.Text = "";
                _zoomBadge.Visibility = Visibility.Collapsed;
                this.ToolTip = null;
                return;
            }

            if (_page.ViewState == null)
            {
                _page.ViewState = new PageViewState();
            }

            _image.Source = _page.FullImage;
            _pageBadgeText.Text = oneBasedPageNumber.ToString();
            this.ToolTip = Localization.Format("viewport_tip_fmt",
                oneBasedPageNumber,
                _page.OriginalFileName ?? "");

            UpdateImageLayout();
        }

        public void ResetZoom()
        {
            if (_page == null || _page.ViewState == null)
            {
                return;
            }

            _page.ViewState.Reset();
            UpdateImageLayout();
        }

        private void OnViewportSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateImageLayout();
        }

        private void GetFitDimensions(double viewW, double viewH, out double fitW, out double fitH)
        {
            fitW = 0;
            fitH = 0;
            if (_page == null || _page.FullImage == null || viewW <= 0 || viewH <= 0)
            {
                return;
            }

            double padX = Math.Min(16, viewW * 0.03);
            double padY = Math.Min(16, viewH * 0.03);
            double availW = Math.Max(1, viewW - padX * 2);
            double availH = Math.Max(1, viewH - padY * 2);

            double imgW = _page.FullImage.PixelWidth;
            double imgH = _page.FullImage.PixelHeight;
            if (imgW <= 0 || imgH <= 0)
            {
                return;
            }

            double scale = Math.Min(availW / imgW, availH / imgH);
            fitW = imgW * scale;
            fitH = imgH * scale;
        }

        private void UpdateImageLayout()
        {
            if (_page == null || _page.FullImage == null)
            {
                return;
            }

            double viewW = _canvas.ActualWidth;
            double viewH = _canvas.ActualHeight;
            if (viewW <= 0 || viewH <= 0)
            {
                return;
            }

            double fitW;
            double fitH;
            GetFitDimensions(viewW, viewH, out fitW, out fitH);
            if (fitW <= 0 || fitH <= 0)
            {
                return;
            }

            PageViewState state = _page.ViewState;
            if (state.Zoom < MinZoom) state.Zoom = MinZoom;
            if (state.Zoom > MaxZoom) state.Zoom = MaxZoom;

            double scaledW = fitW * state.Zoom;
            double scaledH = fitH * state.Zoom;

            if (state.Zoom <= 1.001)
            {
                state.Zoom = 1.0;
                state.OffsetX = 0.0;
                state.OffsetY = 0.0;
            }
            else
            {
                double maxOffX = Math.Max(0.0, (scaledW - viewW) * 0.5);
                double maxOffY = Math.Max(0.0, (scaledH - viewH) * 0.5);
                state.OffsetX = Clamp(state.OffsetX, -maxOffX, maxOffX);
                state.OffsetY = Clamp(state.OffsetY, -maxOffY, maxOffY);
            }

            double left = (viewW - scaledW) * 0.5 + state.OffsetX;
            double top = (viewH - scaledH) * 0.5 + state.OffsetY;

            _image.Width = scaledW;
            _image.Height = scaledH;
            Canvas.SetLeft(_image, left);
            Canvas.SetTop(_image, top);

            if (state.Zoom > 1.01)
            {
                _zoomBadgeText.Text = string.Format("{0}%", (int)Math.Round(state.Zoom * 100.0));
                _zoomBadge.Visibility = Visibility.Visible;
                if (!_isPanning)
                {
                    this.Cursor = Cursors.Hand;
                }
            }
            else
            {
                _zoomBadge.Visibility = Visibility.Collapsed;
                this.Cursor = Cursors.Arrow;
            }
        }

        private void OnViewportMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (_page == null || _page.FullImage == null)
            {
                return;
            }

            double viewW = _canvas.ActualWidth;
            double viewH = _canvas.ActualHeight;
            double fitW;
            double fitH;
            GetFitDimensions(viewW, viewH, out fitW, out fitH);
            if (fitW <= 0 || fitH <= 0)
            {
                return;
            }

            PageViewState state = _page.ViewState;
            double oldZoom = state.Zoom;
            double factor = e.Delta > 0 ? ZoomStepFactor : (1.0 / ZoomStepFactor);
            double newZoom = Clamp(oldZoom * factor, MinZoom, MaxZoom);

            if (newZoom <= 1.01)
            {
                state.Reset();
                UpdateImageLayout();
                e.Handled = true;
                return;
            }

            if (Math.Abs(newZoom - oldZoom) < 0.0001)
            {
                e.Handled = true;
                return;
            }

            Point mousePos = e.GetPosition(_canvas);
            double oldScaledW = fitW * oldZoom;
            double oldScaledH = fitH * oldZoom;
            double oldLeft = (viewW - oldScaledW) * 0.5 + state.OffsetX;
            double oldTop = (viewH - oldScaledH) * 0.5 + state.OffsetY;

            // İmlecin görsel üzerindeki göreli konumu
            double u = (mousePos.X - oldLeft) / oldScaledW;
            double v = (mousePos.Y - oldTop) / oldScaledH;

            double newScaledW = fitW * newZoom;
            double newScaledH = fitH * newZoom;
            double newLeft = mousePos.X - u * newScaledW;
            double newTop = mousePos.Y - v * newScaledH;

            state.Zoom = newZoom;
            state.OffsetX = newLeft + newScaledW * 0.5 - viewW * 0.5;
            state.OffsetY = newTop + newScaledH * 0.5 - viewH * 0.5;

            UpdateImageLayout();
            e.Handled = true;
        }

        private void OnViewportMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (_page == null || _page.FullImage == null)
            {
                return;
            }

            if (e.ClickCount == 2)
            {
                ResetZoom();
                e.Handled = true;
                return;
            }

            // Yakınlaştırılmamışken sürükleme yapılmaz
            if (_page.ViewState.Zoom <= 1.01)
            {
                return;
            }

            _isPanning = true;
            _panStartMouse = e.GetPosition(_canvas);
            _panStartOffsetX = _page.ViewState.OffsetX;
            _panStartOffsetY = _page.ViewState.OffsetY;
            this.Cursor = Cursors.SizeAll;
            this.CaptureMouse();
            e.Handled = true;
        }

        private void OnViewportMouseMove(object sender, MouseEventArgs e)
        {
            if (!_isPanning || _page == null)
            {
                return;
            }

            Point current = e.GetPosition(_canvas);
            _page.ViewState.OffsetX = _panStartOffsetX + (current.X - _panStartMouse.X);
            _page.ViewState.OffsetY = _panStartOffsetY + (current.Y - _panStartMouse.Y);
            UpdateImageLayout();
        }

        private void OnViewportMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_isPanning)
            {
                EndPan();
                e.Handled = true;
            }
        }

        private void OnViewportLostMouseCapture(object sender, MouseEventArgs e)
        {
            EndPan();
        }

        private void EndPan()
        {
            if (!_isPanning)
            {
                return;
            }

            _isPanning = false;
            if (this.IsMouseCaptured)
            {
                this.ReleaseMouseCapture();
            }

            if (_page != null && _page.ViewState != null && _page.ViewState.Zoom > 1.01)
            {
                this.Cursor = Cursors.Hand;
            }
            else
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private static double Clamp(double value, double min, double max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
