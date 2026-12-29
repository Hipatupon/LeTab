using System;
using LeTab.Models;

namespace LeTab.Services
{
    public class NavigationController
    {
        private int _visiblePageCount;
        private int _pageStep;
        private bool _pageStepIsManual;
        private int _firstVisibleIndex;

        public NavigationController(AppSettings settings)
        {
            if (settings == null)
            {
                settings = new AppSettings();
            }

            settings.Normalize();
            _visiblePageCount = settings.VisiblePageCount;
            _pageStepIsManual = settings.PageStepIsManual;
            _pageStep = settings.PageStep;
            _firstVisibleIndex = 0;
        }

        public int VisiblePageCount
        {
            get { return _visiblePageCount; }
        }

        public int PageStep
        {
            get { return _pageStep; }
        }

        public bool PageStepIsManual
        {
            get { return _pageStepIsManual; }
        }

        public int FirstVisibleIndex
        {
            get { return _firstVisibleIndex; }
        }

        public void SetVisiblePageCount(int newCount, int totalPages)
        {
            _visiblePageCount = AppSettings.Clamp(newCount, AppSettings.MinVisiblePages, AppSettings.MaxVisiblePages);

            if (!_pageStepIsManual)
            {
                _pageStep = AppSettings.GetDefaultPageStep(_visiblePageCount);
            }
            else
            {
                _pageStep = AppSettings.Clamp(_pageStep, 1, AppSettings.GetMaxPageStep(_visiblePageCount));
            }

            ClampForPageCount(totalPages);
        }

        public void SetPageStep(int newStep)
        {
            _pageStep = AppSettings.Clamp(newStep, 1, AppSettings.GetMaxPageStep(_visiblePageCount));
            _pageStepIsManual = true;
        }

        public void ResetPageStepToDefault()
        {
            _pageStep = AppSettings.GetDefaultPageStep(_visiblePageCount);
            _pageStepIsManual = false;
        }

        public int GetMaxFirstIndex(int totalPages)
        {
            if (totalPages <= 0)
            {
                return 0;
            }
            return Math.Max(0, totalPages - _visiblePageCount);
        }

        public int GetEffectiveVisibleCount(int totalPages)
        {
            if (totalPages <= 0)
            {
                return 0;
            }
            return Math.Min(_visiblePageCount, totalPages);
        }

        public void ClampForPageCount(int totalPages)
        {
            int maxFirst = GetMaxFirstIndex(totalPages);
            _firstVisibleIndex = AppSettings.Clamp(_firstVisibleIndex, 0, maxFirst);
        }

        public void SetFirstVisibleIndex(int index, int totalPages)
        {
            int maxFirst = GetMaxFirstIndex(totalPages);
            _firstVisibleIndex = AppSettings.Clamp(index, 0, maxFirst);
        }

        public void GoFirst()
        {
            _firstVisibleIndex = 0;
        }

        public void GoLast(int totalPages)
        {
            _firstVisibleIndex = GetMaxFirstIndex(totalPages);
        }

        public void GoNext(int totalPages)
        {
            int maxFirst = GetMaxFirstIndex(totalPages);
            _firstVisibleIndex = AppSettings.Clamp(_firstVisibleIndex + _pageStep, 0, maxFirst);
        }

        public void GoPrevious(int totalPages)
        {
            int maxFirst = GetMaxFirstIndex(totalPages);
            _firstVisibleIndex = AppSettings.Clamp(_firstVisibleIndex - _pageStep, 0, maxFirst);
        }

        /// <summary>
        /// Tıklanan sayfayı görüntü grubunun ilk sayfası yapar.
        /// Son grupta boş alan oluşmaması için gerekiyorsa geriye kaydırır.
        /// </summary>
        public void SelectPage(int pageIndex, int totalPages)
        {
            if (totalPages <= 0)
            {
                _firstVisibleIndex = 0;
                return;
            }

            int clampedTarget = AppSettings.Clamp(pageIndex, 0, totalPages - 1);
            int maxFirst = GetMaxFirstIndex(totalPages);
            _firstVisibleIndex = Math.Min(clampedTarget, maxFirst);
        }

        public bool IsPageVisible(int pageIndex, int totalPages)
        {
            if (totalPages <= 0 || pageIndex < 0 || pageIndex >= totalPages)
            {
                return false;
            }

            int count = GetEffectiveVisibleCount(totalPages);
            return pageIndex >= _firstVisibleIndex && pageIndex < _firstVisibleIndex + count;
        }

        public bool CanGoBack(int totalPages)
        {
            return totalPages > 0 && _firstVisibleIndex > 0;
        }

        public bool CanGoForward(int totalPages)
        {
            return totalPages > 0 && _firstVisibleIndex < GetMaxFirstIndex(totalPages);
        }

        public void ExportToSettings(AppSettings settings)
        {
            if (settings == null)
            {
                return;
            }

            settings.VisiblePageCount = _visiblePageCount;
            settings.PageStep = _pageStep;
            settings.PageStepIsManual = _pageStepIsManual;
            settings.Normalize();
        }
    }
}
