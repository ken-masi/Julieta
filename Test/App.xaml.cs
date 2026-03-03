namespace Test
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            
            // Set LogInPage as the first page, wrapped in NavigationPage
            MainPage = new NavigationPage(new LogInPage());
        }
    }
}