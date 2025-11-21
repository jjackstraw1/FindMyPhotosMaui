namespace FindMyPhotosMaui
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }
        protected override void OnResume()
        {
            base.OnResume();

            // Handle when your app resumes
        }

        protected override void OnSleep()
        {
            base.OnSleep();
            // Handle when your app sleeps
        }

        protected override void OnStart()
        {
            base.OnStart();
            // Handle when your app starts
        }
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}