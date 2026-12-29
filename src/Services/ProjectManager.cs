using System;
using System.Collections.Generic;
using LeTab.Models;

namespace LeTab.Services
{
    public class ProjectManager
    {
        private Project _currentProject;

        public event EventHandler ProjectChanged;

        public Project CurrentProject
        {
            get { return _currentProject; }
        }

        public bool HasProject
        {
            get { return _currentProject != null && _currentProject.Pages.Count > 0; }
        }

        public bool HasOpenProjectObject
        {
            get { return _currentProject != null; }
        }

        public int PageCount
        {
            get { return _currentProject == null ? 0 : _currentProject.Pages.Count; }
        }

        public bool IsDirty
        {
            get { return _currentProject != null && _currentProject.IsDirty; }
        }

        public void SetNewProject(List<PageItem> pages, string name)
        {
            Project project = new Project();
            project.Name = string.IsNullOrWhiteSpace(name) ? "Yeni Tab" : name;
            project.FilePath = null;
            if (pages != null && pages.Count > 0)
            {
                project.Pages.AddRange(pages);
                project.IsDirty = true;
            }
            else
            {
                project.IsDirty = false;
            }
            _currentProject = project;
            RaiseProjectChanged();
        }

        public void LoadProject(Project project)
        {
            _currentProject = project;
            if (_currentProject != null)
            {
                _currentProject.IsDirty = false;
            }
            RaiseProjectChanged();
        }

        public void CloseProject()
        {
            _currentProject = null;
            RaiseProjectChanged();
        }

        public void AddPages(IEnumerable<PageItem> pages)
        {
            if (pages == null)
            {
                return;
            }

            bool addedAny = false;
            if (_currentProject == null)
            {
                _currentProject = new Project();
            }

            foreach (PageItem page in pages)
            {
                if (page != null)
                {
                    _currentProject.Pages.Add(page);
                    addedAny = true;
                }
            }

            if (addedAny)
            {
                _currentProject.IsDirty = true;
                RaiseProjectChanged();
            }
        }

        public bool DeletePage(int index)
        {
            if (_currentProject == null || index < 0 || index >= _currentProject.Pages.Count)
            {
                return false;
            }

            _currentProject.Pages.RemoveAt(index);
            if (_currentProject.Pages.Count == 0)
            {
                // Son sayfa silindiğinde başlangıç/boş proje görünümüne dönülür.
                _currentProject = null;
            }
            else
            {
                _currentProject.IsDirty = true;
            }

            RaiseProjectChanged();
            return true;
        }

        public bool MovePageUp(int index)
        {
            if (_currentProject == null || index <= 0 || index >= _currentProject.Pages.Count)
            {
                return false;
            }

            PageItem temp = _currentProject.Pages[index - 1];
            _currentProject.Pages[index - 1] = _currentProject.Pages[index];
            _currentProject.Pages[index] = temp;
            _currentProject.IsDirty = true;
            RaiseProjectChanged();
            return true;
        }

        public bool MovePageDown(int index)
        {
            if (_currentProject == null || index < 0 || index >= _currentProject.Pages.Count - 1)
            {
                return false;
            }

            PageItem temp = _currentProject.Pages[index + 1];
            _currentProject.Pages[index + 1] = _currentProject.Pages[index];
            _currentProject.Pages[index] = temp;
            _currentProject.IsDirty = true;
            RaiseProjectChanged();
            return true;
        }

        public void MarkSaved()
        {
            if (_currentProject != null)
            {
                _currentProject.IsDirty = false;
                RaiseProjectChanged();
            }
        }

        private void RaiseProjectChanged()
        {
            EventHandler handler = ProjectChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
