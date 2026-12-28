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
            // Set in WildPoker.csproj. AppInfo.VersionString is not used, because on Windows it shows 0.1.0 as 1.0.0.1.
            var version = typeof(App).Assembly.GetName().Version!.ToString(3);

            return new Window(new AppShell()) { Title = $"Wild Poker {version}" };
        }
    }
}