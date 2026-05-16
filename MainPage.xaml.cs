using McardenasS5.Data;
using McardenasS5.Models;

namespace McardenasS5
{
    public partial class MainPage : ContentPage
    {
        EstudianteDatabase database;

        Estudiante estudianteSeleccionado;

        public MainPage()
        {
            InitializeComponent();

            database = new EstudianteDatabase();

            CargarEstudiantes();
        }

        private async void CargarEstudiantes()
        {
            listaEstudiantes.ItemsSource =
                await database.ObtenerEstudiantes();
        }

        private async void btnGuardar_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtCarrera.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text))
            {
                await DisplayAlert("Error",
                    "Complete todos los campos",
                    "OK");

                return;
            }

            if (!int.TryParse(txtEdad.Text, out int edad))
            {
                await DisplayAlert("Error",
                    "Edad inválida",
                    "OK");

                return;
            }

            Estudiante estudiante =
                estudianteSeleccionado ?? new Estudiante();

            estudiante.Nombres = txtNombres.Text;
            estudiante.Apellidos = txtApellidos.Text;
            estudiante.Carrera = txtCarrera.Text;
            estudiante.Edad = edad;

            await database.GuardarEstudiante(estudiante);

            await DisplayAlert("Correcto",
                "Estudiante guardado",
                "OK");

            LimpiarCampos();

            CargarEstudiantes();
        }

        private async void btnEliminar_Clicked(object sender, EventArgs e)
        {
            if (estudianteSeleccionado == null)
            {
                await DisplayAlert("Aviso",
                    "Seleccione un estudiante",
                    "OK");

                return;
            }

            await database.EliminarEstudiante(estudianteSeleccionado);

            await DisplayAlert("Correcto",
                "Estudiante eliminado",
                "OK");

            LimpiarCampos();

            CargarEstudiantes();
        }

        private void listaEstudiantes_SelectionChanged(object sender,
            SelectionChangedEventArgs e)
        {
            estudianteSeleccionado =
                e.CurrentSelection.FirstOrDefault() as Estudiante;

            if (estudianteSeleccionado != null)
            {
                txtNombres.Text =
                    estudianteSeleccionado.Nombres;

                txtApellidos.Text =
                    estudianteSeleccionado.Apellidos;

                txtCarrera.Text =
                    estudianteSeleccionado.Carrera;

                txtEdad.Text =
                    estudianteSeleccionado.Edad.ToString();
            }
        }

        private void btnLimpiar_Clicked(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombres.Text = "";
            txtApellidos.Text = "";
            txtCarrera.Text = "";
            txtEdad.Text = "";

            estudianteSeleccionado = null;

            listaEstudiantes.SelectedItem = null;
        }
    }
}