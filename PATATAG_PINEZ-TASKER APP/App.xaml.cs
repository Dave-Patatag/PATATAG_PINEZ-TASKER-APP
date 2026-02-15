using PATATAG_PINEZ_TASKER_APP.MVVM.Views;

namespace PATATAG_PINEZ_TASKER_APP
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new MainView()));
        }
    }
}