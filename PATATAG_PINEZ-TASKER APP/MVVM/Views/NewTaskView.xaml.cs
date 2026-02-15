using System;
using System.Linq;
using PATATAG_PINEZ_TASKER_APP.MVVM.Models;
using PATATAG_PINEZ_TASKER_APP.MVVM.ViewModels;
using Microsoft.Maui.Controls;

namespace PATATAG_PINEZ_TASKER_APP.MVVM.Views
{
    public partial class NewTaskView : ContentPage
    {
        public NewTaskView()
        {
            InitializeComponent();
        }

        // ================= ADD CATEGORY =================
        private async void AddCategory_Clicked(object sender, EventArgs e)
        {
            var vm = BindingContext as NewTaskViewModel;

            string categoryName = await DisplayPromptAsync(
                "New Category",
                "Enter category name:",
                "Add",
                "Cancel",
                maxLength: 20);

            // Prevent empty category
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                await DisplayAlert("Invalid Input", "Category name cannot be empty.", "OK");
                return;
            }

            var random = new Random();

            var newCategory = new Category
            {
                Id = vm.Categories.Any() ? vm.Categories.Max(x => x.Id) + 1 : 1,
                CategoryName = categoryName,
                Color = Color.FromRgb(
                    random.Next(50, 255),
                    random.Next(50, 255),
                    random.Next(50, 255)).ToHex(),
                PendingTasks = 0,
                Percentage = 0f
            };

            // Add to ObservableCollection (MainView sees this immediately)
            vm.Categories.Add(newCategory);
        }

        // ================= EDIT CATEGORY =================
        private async void EditCategory_Clicked(object sender, EventArgs e)
        {
            if (sender is ImageButton btn && btn.BindingContext is Category category)
            {
                string newName = await DisplayPromptAsync(
                    "Edit Category",
                    "Update category name:",
                    initialValue: category.CategoryName,
                    maxLength: 20);

                if (string.IsNullOrWhiteSpace(newName))
                {
                    await DisplayAlert("Invalid Input", "Category name cannot be empty.", "OK");
                    return;
                }

                category.CategoryName = newName;
            }
        }

        // ================= DELETE CATEGORY =================
        private async void DeleteCategory_Clicked(object sender, EventArgs e)
        {
            if (sender is ImageButton btn && btn.BindingContext is Category category)
            {
                var vm = BindingContext as NewTaskViewModel;

                bool confirm = await DisplayAlert(
                    "Delete Category",
                    $"Delete \"{category.CategoryName}\" and all its tasks?",
                    "Yes",
                    "No");

                if (confirm)
                {
                    // Remove tasks under this category
                    var tasksToRemove = vm.Tasks.Where(t => t.CategoryId == category.Id).ToList();
                    foreach (var task in tasksToRemove)
                        vm.Tasks.Remove(task);

                    vm.Categories.Remove(category);
                }
            }
        }

        // ================= ADD TASK BUTTON =================
        private async void AddTask_Clicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.BindingContext is Category category)
            {
                var vm = BindingContext as NewTaskViewModel;

                string taskName = await DisplayPromptAsync(
                    "New Task",
                    $"Add task to \"{category.CategoryName}\"",
                    "Add",
                    "Cancel",
                    maxLength: 40);

                if (string.IsNullOrWhiteSpace(taskName))
                {
                    await DisplayAlert("Invalid Input", "Task name cannot be empty.", "OK");
                    return;
                }

                var newTask = new MyTask
                {
                    TaskName = taskName,
                    CategoryId = category.Id,
                    TaskColor = category.Color,
                    Completed = false
                };

                vm.Tasks.Add(newTask);

                // Update category counts
                category.PendingTasks++;

                int totalTasks = vm.Tasks.Count(t => t.CategoryId == category.Id);
                int completedTasks = vm.Tasks.Count(t => t.CategoryId == category.Id && t.Completed);

                category.Percentage = totalTasks == 0
                    ? 0f
                    : (float)(totalTasks - completedTasks) / totalTasks;
            }
        }

    }
}
