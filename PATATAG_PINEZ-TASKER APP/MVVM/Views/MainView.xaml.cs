using System;
using System.Linq;
using PATATAG_PINEZ_TASKER_APP.MVVM.Models;
using PATATAG_PINEZ_TASKER_APP.MVVM.ViewModels;
using Microsoft.Maui.Controls;

namespace PATATAG_PINEZ_TASKER_APP.MVVM.Views
{
    public partial class MainView : ContentPage
    {
        public MainViewModel MainViewModel { get; set; }

        private bool _isSegmentAnimating;

        private NewTaskViewModel _newTaskViewModel;

        public MainView()
        {
            InitializeComponent();

            // Initialize and bind MainViewModel
            MainViewModel = new MainViewModel();
            BindingContext = MainViewModel;

            MainViewModel.ShowPending = true;
            MainViewModel.SelectedCategory = null;
        }

        // ================= FLOATING "+" BUTTON =================
        private async void Button_Clicked(object sender, EventArgs e)
        {
            if (_newTaskViewModel == null)
            {
                _newTaskViewModel = new NewTaskViewModel
                {
                    Tasks = MainViewModel.Tasks,
                    Categories = MainViewModel.Categories
                };
            }

            var newTaskView = new NewTaskView
            {
                BindingContext = _newTaskViewModel
            };

            await Navigation.PushAsync(newTaskView);
        }

        // ================= EDIT & DELETE TASK =================
        private void Edit_Clicked(object sender, EventArgs e)
        {
            if (sender is ImageButton btn && btn.BindingContext is MyTask task)
            {
                MainViewModel.EditTask(task);
            }
        }

        private void Delete_Clicked(object sender, EventArgs e)
        {
            if (sender is ImageButton btn && btn.BindingContext is MyTask task)
            {
                MainViewModel.DeleteTask(task);
            }
        }

        // ================= SEGMENT BUTTONS =================
        private async void Pending_Clicked(object sender, EventArgs e)
        {
            _isSegmentAnimating = true;
            await SegmentActiveIndicator.TranslateTo(0, 0, 200, Easing.CubicInOut);

            MainViewModel.ShowPending = true;
            Pending.StyleClass = new[] { "SegmentButtonActive" };
            Archive.StyleClass = new[] { "SegmentButtonInactive" };

            _isSegmentAnimating = false;
        }

        private async void Archive_Clicked(object sender, EventArgs e)
        {
            _isSegmentAnimating = true;
            await SegmentActiveIndicator.TranslateTo(SegmentGrid.Width / 2, 0, 200, Easing.CubicInOut);

            MainViewModel.ShowPending = false;
            Archive.StyleClass = new[] { "SegmentButtonActive" };
            Pending.StyleClass = new[] { "SegmentButtonInactive" };

            _isSegmentAnimating = false;
        }

        // ================= CATEGORY SELECTION =================
        private void Category_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Category selectedCategory)
            {
                MainViewModel.SelectedCategory = selectedCategory;
                MainViewModel.RefreshTasks();
            }
        }

        private void ViewAllTasks_Clicked(object sender, EventArgs e)
        {
            // Reset category filter
            MainViewModel.SelectedCategory = null;

            // Refresh tasks to show all
            MainViewModel.RefreshTasks();

            // Deselect the current category in UI
            Category.SelectedItem = null;
        }



        // ================= CHECKBOX CHANGES =================
        private bool _checkboxProcessing;

        private async void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (_checkboxProcessing || _isSegmentAnimating)
                return;

            _checkboxProcessing = true;
            try
            {
                await Task.Delay(100);
                MainViewModel.UpdateData();
                MainViewModel.RefreshTasks();
            }
            finally
            {
                _checkboxProcessing = false;
            }
        }

        // ================= ON APPEARING =================
        protected override void OnAppearing()
        {
            base.OnAppearing();

            MainViewModel.SelectedCategory = null;
            MainViewModel.ShowPending = true;

            MainViewModel.UpdateData();
            MainViewModel.RefreshTasks();

            Pending.StyleClass = new[] { "SegmentButtonActive" };
            Archive.StyleClass = new[] { "SegmentButtonInactive" };
            SegmentActiveIndicator.TranslationX = 0;
        }
    }
}
