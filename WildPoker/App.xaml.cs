namespace WildPoker
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Set in Directory.Build.props. AppInfo.VersionString is not used, because on Windows it adds the build number
            // (0.1.0.1) and can show the old version until the project is rebuilt.
            var version = typeof(App).Assembly.GetName().Version!.ToString(3);

            return new Window(new AppShell()) { Title = $"Wild Poker {version}" };
        }
    }
}