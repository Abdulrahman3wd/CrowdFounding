using OflinePOS.Data.Helpers;

namespace OflinePOS
{
    public partial class App : Application
    {
        private readonly DatabaseServices _databaseServices;

        public App(DatabaseServices databaseServices)
        {
            InitializeComponent();

            MainPage = new AppShell();
            _databaseServices = databaseServices;
        }
        protected override async void OnStart()
        {
            base.OnStart();
            // Intialize and Seed Database
           await _databaseServices.IntializeDatabaseAsync();
        }
    }
}
