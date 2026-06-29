using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio09Jazmin
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new MiTabbedPage();
        }

    }
}