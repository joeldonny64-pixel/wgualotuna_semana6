using Microsoft.Maui.Controls;
using Semana_6.Models;
using System.Net.Http;
using System.Text;
using System.Text.Json; // Importar para la serialización JSON

namespace Semana_6.Views
{
    public partial class InsertarEstudiante : ContentPage
    {
        // ⚠️ Nota: Cambia esta IP si usas el emulador (debe ser 10.0.2.2) 
        private const string UrlCrud = "http://192.168.17.38:80/moviles/post.php";
        private readonly HttpClient cliente = new HttpClient();

        // ✅ CORRECCIÓN CS8618: Usar '?' para permitir que la variable sea null.
        private Estudiante? _estudianteActual;

        // ✅ CORRECCIÓN CS8600: Usar '?' en el parámetro del constructor.
        public InsertarEstudiante(Estudiante? estudiante = null)
        {
            InitializeComponent();

            if (estudiante != null)
            {
                // Modo Edición (PUT)
                _estudianteActual = estudiante;
                Title = "Editar Estudiante";
                lblTitulo.Text = "EDITAR ESTUDIANTE EXISTENTE";
                btnGuardar.Text = "ACTUALIZAR ESTUDIANTE";

                txtCodigo.Text = estudiante.codigo.ToString();
                txtNombre.Text = estudiante.nombre;
                txtApellido.Text = estudiante.apellido;
                txtEdad.Text = estudiante.edad.ToString();

                txtCodigo.IsEnabled = false;
                btnGuardar.BackgroundColor = Color.FromArgb("#FFA500");
            }
            else
            {
                // Modo Creación (POST)
                // txtCodigo.Text = string.Empty; // No es necesario si el código se genera en la DB
                // txtCodigo.IsVisible = false; // Puedes ocultar el campo si es autogenerado
            }
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            // --- 1. VALIDACIÓN y CONVERSIÓN DE DATOS ---
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                await DisplayAlert("Advertencia", "El campo Nombre es obligatorio.", "OK");
                return;
            }

            int.TryParse(txtEdad.Text, out int edad);

            // Determinar el código solo si estamos en modo Edición (PUT)
            int codigo = 0;
            if (_estudianteActual != null && int.TryParse(txtCodigo.Text, out int cod))
            {
                codigo = cod;
            }

            Estudiante datosAEnviar = new Estudiante
            {
                codigo = codigo,
                nombre = txtNombre.Text ?? string.Empty,
                apellido = txtApellido.Text ?? string.Empty,
                edad = edad
            };

            // --- 2. SERIALIZACIÓN A JSON y ENVÍO ---
            try
            {
                string jsonContent = JsonSerializer.Serialize(datosAEnviar);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                HttpResponseMessage response;

                if (_estudianteActual == null)
                {
                    // Modo Creación: POST
                    response = await cliente.PostAsync(UrlCrud, content);
                }
                else
                {
                    // Modo Edición: PUT
                    response = await cliente.PutAsync(UrlCrud, content);
                }

                // --- 3. MANEJO DE LA RESPUESTA ---
                if (response.IsSuccessStatusCode)
                {
                    string accion = (_estudianteActual == null) ? "insertado" : "actualizado";
                    await DisplayAlert("Éxito", $"Estudiante {accion} correctamente.", "OK");

                    // ✅ SOLUCIÓN DE SINCRONIZACIÓN: Vuelve a la página anterior. 
                    // VistaEstudiante.OnAppearing() hará la recarga.
                    await Navigation.PopAsync();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    await DisplayAlert("Error CRUD", $"Fallo. Estado: {response.StatusCode}. Detalle: {errorContent}", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error de Red", $"No se pudo conectar al servidor: {ex.Message}", "OK");
            }
        }
    }
}