namespace EnvisionDnD
{
    public partial class App : Application
    {
        public App()
        {           
            InitializeComponent();

            this.UserAppTheme = AppTheme.Dark;
            this.RequestedThemeChanged += (_, _) =>
                this.UserAppTheme = AppTheme.Dark;

            MainPage = new AppShell();
        }
    }
}
