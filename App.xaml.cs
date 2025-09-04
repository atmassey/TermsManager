using TermsManager.Data;

namespace TermsManager
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            var db = new Database();
            // Seed only once at startup
            Task.Run(async () => await db.DbSeed()).Wait();
        }       
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}