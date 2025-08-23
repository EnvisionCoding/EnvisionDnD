namespace EnvisionDnD
{
    public partial class App : Application
    {
        public App(EnvisionDnD.Services.DatabaseService db)
        {           
            InitializeComponent();

            this.UserAppTheme = AppTheme.Dark;
            this.RequestedThemeChanged += (_, _) =>
                this.UserAppTheme = AppTheme.Dark;

            // fire-and-forget is fine; all DB usage also lazy-inits
            _ = db.InitializeAsync();

            MainPage = new AppShell();
        }
    }
}
