// App.xaml.cs

namespace Semana_6
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // 🛑 PASO 1: Envuelve tu VistaEstudiante en un NavigationPage.
            // Esto es crucial para que funcionen los métodos de navegación (PushAsync) 
            // que usamos para ir a la vista InsertarEstudiante (Crear/Editar).

            MainPage = new NavigationPage(new Views.VistaEstudiante());

            // Si el código de tu VistaEstudiante está en la carpeta Views (como indica tu estructura),
            // debe ir precedido por Views.
        }
    }
}