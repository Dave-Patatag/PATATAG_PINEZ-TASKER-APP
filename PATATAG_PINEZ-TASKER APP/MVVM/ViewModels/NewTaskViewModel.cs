using System.Collections.ObjectModel;
using PATATAG_PINEZ_TASKER_APP.MVVM.Models;
using PropertyChanged;

namespace PATATAG_PINEZ_TASKER_APP.MVVM.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    public class NewTaskViewModel
    {
        public string Task { get; set; }

        // Shared collections
        public ObservableCollection<MyTask> Tasks { get; set; }
        public ObservableCollection<Category> Categories { get; set; }
    }
}
