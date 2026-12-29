using System;

namespace LeTab.Models
{
    public class AppSettings
    {
        public const int MinVisiblePages = 1;
        public const int MaxVisiblePages = 4;
        public const int DefaultVisiblePages = 3;
        public const int MaxPageStep = 3;

        public int VisiblePageCount { get; set; }
        public int PageStep { get; set; }
        public bool PageStepIsManual { get; set; }
        public string Theme { get; set; }
        public string Language { get; set; }

        public AppSettings()
        {
            VisiblePageCount = DefaultVisiblePages;
            PageStep = GetDefaultPageStep(DefaultVisiblePages);
            PageStepIsManual = false;
            Theme = "dark";
            Language = "en";
        }

        public static int GetDefaultPageStep(int visiblePageCount)
        {
            int clamped = Clamp(visiblePageCount, MinVisiblePages, MaxVisiblePages);
            return (clamped + 1) / 2;
        }

        public static int GetMaxPageStep(int visiblePageCount)
        {
            int clamped = Clamp(visiblePageCount, MinVisiblePages, MaxVisiblePages);
            return Math.Min(clamped, MaxPageStep);
        }

        public void Normalize()
        {
            VisiblePageCount = Clamp(VisiblePageCount, MinVisiblePages, MaxVisiblePages);

            if (!PageStepIsManual)
            {
                PageStep = GetDefaultPageStep(VisiblePageCount);
            }
            else
            {
                PageStep = Clamp(PageStep, 1, GetMaxPageStep(VisiblePageCount));
            }

            if (string.IsNullOrWhiteSpace(Theme))
            {
                Theme = "dark";
            }

            if (string.IsNullOrWhiteSpace(Language))
            {
                Language = "en";
            }
        }

        public AppSettings Clone()
        {
            AppSettings copy = new AppSettings();
            copy.VisiblePageCount = this.VisiblePageCount;
            copy.PageStep = this.PageStep;
            copy.PageStepIsManual = this.PageStepIsManual;
            copy.Theme = this.Theme;
            copy.Language = this.Language;
            return copy;
        }

        internal static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
