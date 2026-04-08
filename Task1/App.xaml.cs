using Task1.View;
namespace Task1
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        
            MainPage = new NavigationPage(new LoginPage());
        }
    }

}
