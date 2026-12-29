using System;
using System.Collections.Generic;
using System.Windows.Media.Imaging;

namespace LeTab.Models
{
    public class PageViewState
    {
        public double Zoom { get; set; }
        public double OffsetX { get; set; }
        public double OffsetY { get; set; }

        public PageViewState()
        {
            Zoom = 1.0;
            OffsetX = 0.0;
            OffsetY = 0.0;
        }

        public void Reset()
        {
            Zoom = 1.0;
            OffsetX = 0.0;
            OffsetY = 0.0;
        }
    }

    public class PageItem
    {
        public string Id { get; set; }
        public string ImagePathInProject { get; set; }
        public string OriginalFileName { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public byte[] ImageBytes { get; set; }
        public string Extension { get; set; }
        public BitmapSource FullImage { get; set; }
        public BitmapSource Thumbnail { get; set; }
        public PageViewState ViewState { get; set; }

        public PageItem()
        {
            Id = Guid.NewGuid().ToString("N");
            Extension = ".jpg";
            ViewState = new PageViewState();
        }
    }

    public class Project
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<PageItem> Pages { get; set; }
        public string FilePath { get; set; }
        public bool IsDirty { get; set; }
        public int LastFirstVisibleIndex { get; set; }

        public Project()
        {
            Id = Guid.NewGuid().ToString("N");
            Name = "Yeni Tab";
            Pages = new List<PageItem>();
            FilePath = null;
            IsDirty = false;
            LastFirstVisibleIndex = 0;
        }
    }
}
