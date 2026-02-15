using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using PATATAG_PINEZ_TASKER_APP.MVVM.Models;
using PropertyChanged;

namespace PATATAG_PINEZ_TASKER_APP.MVVM.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    public class MainViewModel
    {
        public ObservableCollection<Category> Categories { get; set; } = new();
        public ObservableCollection<MyTask> Tasks { get; set; } = new();
        public ObservableCollection<MyTask> FilteredTasks { get; set; } = new();

        private Category _selectedCategory;
        public Category SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (_selectedCategory != value)
                {
                    _selectedCategory = value;
                    RefreshTasks();
                }
            }
        }

        private bool _showPending = true;
        public bool ShowPending
        {
            get => _showPending;
            set
            {
                if (_showPending != value)
                {
                    _showPending = value;
                    RefreshTasks();
                }
            }
        }

        public MainViewModel()
        {
            FillData();
            UpdateData();
            RefreshTasks();
        }

        private void FillData()
        {
            Categories = new ObservableCollection<Category>
            {
                new Category { Id = 1, CategoryName = ".NET MAUI Course", Color = "#CF14DF" },
                new Category { Id = 2, CategoryName = "Tutorials", Color = "#df6f14" },
                new Category { Id = 3, CategoryName = "Shopping", Color = "#14df80" }
            };

            Tasks = new ObservableCollection<MyTask>
            {
                new MyTask { TaskName = "Upload exercise files", Completed = false, CategoryId = 1 },
                new MyTask { TaskName = "Plan next course", Completed = false, CategoryId = 1 },
                new MyTask { TaskName = "Upload new ASP.NET video on YouTube", Completed = false, CategoryId = 2 },
                new MyTask { TaskName = "Fix Settings.cs class of the project", Completed = false, CategoryId = 2 },
                new MyTask { TaskName = "Update github repository", Completed = true, CategoryId = 2 },
                new MyTask { TaskName = "Buy eggs", Completed = false, CategoryId = 3 },
                new MyTask { TaskName = "Go for the pepperoni pizza", Completed = false, CategoryId = 3 },
            };
        }

        public void UpdateData()
        {
            foreach (var c in Categories)
            {
                var tasks = Tasks.Where(t => t.CategoryId == c.Id).ToList();
                var completed = tasks.Count(t => t.Completed);
                var notCompleted = tasks.Count(t => !t.Completed);

                c.PendingTasks = notCompleted;
                c.Percentage = tasks.Count > 0 ? (float)completed / tasks.Count : 0f;
            }

            foreach (var t in Tasks)
                t.TaskColor = Categories.FirstOrDefault(c => c.Id == t.CategoryId)?.Color;
        }

        private static Page? GetCurrentPage()
        {
            var app = Application.Current;
            if (app == null) return null;
            return app.Windows.FirstOrDefault()?.Page;
        }

        public async Task EditTask(MyTask task)
        {
            if (task == null) return;

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                var page = GetCurrentPage();
                if (page == null) return;

                var result = await page.DisplayPromptAsync(
                    "Edit Task", "Update task name:", initialValue: task.TaskName);

                if (!string.IsNullOrWhiteSpace(result))
                {
                    task.TaskName = result;
                    // Optional if UI isn’t updating (depends on your model):
                    RefreshTasks();
                }
            });
        }

        public async Task DeleteTask(MyTask task)
        {
            if (task == null) return;

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                var page = GetCurrentPage();
                if (page == null) return;

                bool confirm = await page.DisplayAlert("Delete", "Delete this task?", "Yes", "No");
                if (!confirm) return;

                Tasks.Remove(task);
                UpdateData();
                RefreshTasks();
            });
        }

        public void RefreshTasks()
        {
            FilteredTasks.Clear();

            var filtered = Tasks.AsEnumerable();

            if (SelectedCategory != null)
                filtered = filtered.Where(t => t.CategoryId == SelectedCategory.Id);

            filtered = ShowPending
                ? filtered.Where(t => !t.Completed)
                : filtered.Where(t => t.Completed);

            foreach (var task in filtered)
                FilteredTasks.Add(task);
        }
    }
}