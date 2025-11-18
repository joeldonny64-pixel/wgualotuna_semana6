using Semana_6.Views;
using Semana_6.Models;
using System.Collections.ObjectModel;
using System.Net.Http;
using Newtonsoft.Json;

namespace Semana_6.Views
{
    public partial class VistaEstudiante : ContentPage
    {
        // ⚠️ Nota: Cambia esta IP si vas a usar un emulador (debe ser 10.0.2.2) 
        // o si tienes problemas de Firewall (192.168.17.38)
        private const string UrlCrud = "http://192.168.17.38:80/moviles/post.php";
        private readonly HttpClient cliente = new HttpClient();

        // ✅ CORRECCIÓN CS8618: Inicializar la ObservableCollection para evitar el error de Null.
        private ObservableCollection<Estudiante> estud = new ObservableCollection<Estudiante>();

        public VistaEstudiante()
        {
            InitializeComponent();
            // Obtener() se llama en OnAppearing() para refrescar la lista.
        }

        // ✅ SOLUCIÓN DE SINCRONIZACIÓN: Llama a Obtener cada vez que la página vuelve a ser visible.
        protected override void OnAppearing()
        {
            base.OnAppearing();
            Obtener();
        }

        // 🛑 Función Leer (GET)
        public async void Obtener()
        {
            try
            {
                var content = await cliente.GetStringAsync(UrlCrud);

                // ✅ CORRECCIÓN CS8600/CS8604: Usar '?' para indicar que puede ser nulo o '!' 
                // para asegurar, pero lo más seguro es manejar el nulo.
                // Aquí usamos '?' en el tipo.
                List<Estudiante>? mostrarEst = JsonConvert.DeserializeObject<List<Estudiante>>(content);

                if (mostrarEst != null)
                {
                    estud = new ObservableCollection<Estudiante>(mostrarEst);
                    listaEstudiantes.ItemsSource = estud;
                }
            }
            catch (Exception ex)
            {
                // El error de conexión ("destino denegó") sigue siendo un problema de Firewall/IP.
                await DisplayAlert("Error de Conexión", $"No se pudo cargar la lista: {ex.Message}", "Ok");
            }
        }

        private async void OnAgregarClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new InsertarEstudiante());
        }

        private async void OnEditarClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            // Usar '?' en el tipo para manejar la posibilidad de que CommandParameter sea null.
            var estudianteParaEditar = button?.CommandParameter as Estudiante;

            if (estudianteParaEditar != null)
            {
                await Navigation.PushAsync(new InsertarEstudiante(estudianteParaEditar));
            }
        }

        private void OnListaEstudiantesItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
            {
                ((ListView)sender).SelectedItem = null;
            }
        }

        private async void OnEliminarClicked(object sender, EventArgs e)
        {
            string? codigo = (sender as Button)?.CommandParameter?.ToString(); // Usar '?'

            if (string.IsNullOrEmpty(codigo)) return;

            bool confirmacion = await DisplayAlert("Confirmar Eliminación",
                $"¿Seguro que desea eliminar al estudiante con código {codigo}?", "Sí, Eliminar", "Cancelar");

            if (confirmacion)
            {
                string urlDelete = $"{UrlCrud}?codigo={codigo}";

                try
                {
                    var response = await cliente.DeleteAsync(urlDelete);

                    if (response.IsSuccessStatusCode)
                    {
                        await DisplayAlert("Éxito", "Estudiante eliminado correctamente.", "OK");
                        Obtener(); // Recargar la lista después del DELETE
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        await DisplayAlert("Error DELETE", $"Fallo. Detalle: {response.StatusCode} - {errorContent}", "OK");
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error de Red", $"No se pudo conectar: {ex.Message}", "OK");
                }
            }
        }
    }
}