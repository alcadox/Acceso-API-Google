using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Tasks.v1;
using Google.Apis.Tasks.v1.Data;
using Google.Apis.Util.Store;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace AccesoApiGoogle
{
    public partial class Form1 : Form
    {
        // Servicio de Google Tasks
        TasksService servicio;

        // Lista de tareas actuales
        List<Task> tareasActuales;


        public Form1()
        {
            InitializeComponent();
            inicializarGoogle();
        }

        private void inicializarGoogle()
        {
            // Autenticación y autorización
            UserCredential credenciales;

            // Cargar las credenciales desde el archivo JSON
            using (var stream = new FileStream("credenciales.json", FileMode.Open, FileAccess.Read))
            {
                credenciales = GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.FromStream(stream).Secrets,
                    new[] {TasksService.Scope.Tasks},
                    "user",
                    CancellationToken.None,
                    new FileDataStore("TokenStore", true)).Result;
            }

            // Crear el servicio de Google Tasks
            servicio = new TasksService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credenciales,
                ApplicationName = "Acceso API Google",
            });

            // Cargar las tareas actuales
            actualizarLista();
        }

        // Listar tareas
        private void btnListar_Click(object sender, EventArgs e)
        {
            actualizarLista();
        }

        // Crear tarea
        private void btnCrear_Click(object sender, EventArgs e)
        {
            // Comprobar campos
            if (comprobarCampos() == false)
            {
                return;
            }

            // Obtener la lista principal de tareas
            var lista = servicio.Tasklists.List().Execute();
            var primeraLista = lista.Items[0];

            // Crear la nueva tarea
            Task nuevaTarea = new Task();
            if (string.IsNullOrEmpty(txtBoxDetalles.Text))
            {
                nuevaTarea = new Task()
                {
                    Title = txtBoxTitulo.Text,
                };
            }
            else // Hay detalles
            {
                nuevaTarea = new Task()
                {
                    Title = txtBoxTitulo.Text,
                    Notes = txtBoxDetalles.Text
                };
            }

            // Insertar la nueva tarea en la lista principal
            servicio.Tasks.Insert(nuevaTarea, primeraLista.Id).Execute();

            MessageBox.Show("Tarea creada correctamente");
            limpiarCampos();
            actualizarLista();

        }

        // Limpiar campos
        private void limpiarCampos()
        {
            txtBoxTitulo.Text = "";
            txtBoxDetalles.Text = "";
            lblTitulo.ForeColor = System.Drawing.Color.Black;
        }

        // Comprobar campos
        private Boolean comprobarCampos()
        {
            // Título obligatorio
            if (string.IsNullOrEmpty(txtBoxTitulo.Text))
            {
                lblTitulo.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            else // Título correcto
            {
                txtBoxTitulo.BackColor = System.Drawing.Color.White;
                return true;
            }
        }

        // Actualizar lista de tareas
        private void actualizarLista()
        {
            // Obtener la lista principal de tareas
            var lista = servicio.Tasklists.List().Execute();
            var primeraLista = lista.Items[0];

            // Obtener las tareas de la lista
            var resultadoTareas = servicio.Tasks.List(primeraLista.Id).Execute();
            tareasActuales = resultadoTareas.Items != null ? resultadoTareas.Items.ToList() : new List<Task>();

            // Actualizar la lista visual
            listBox1.Items.Clear();

            // ¿Hay tareas?
            if (tareasActuales.Count == 0)
            {
                listBox1.Items.Add("No hay tareas creadas");
                return;
            }

            // Rellenar la lista
            foreach (var tarea in tareasActuales)
            {
                listBox1.Items.Add(tarea.Title);
            }
        }


        // Eliminar tarea
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // ¿Hay algo seleccionado?
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona una tarea primero.");
                return;
            }

            // ¿Hay tareas reales o solo el mensaje?
            if (tareasActuales == null || tareasActuales.Count == 0)
            {
                MessageBox.Show("No hay tareas para eliminar.");
                return;
            }

            // Sacamos la tarea seleccionada
            int indice = listBox1.SelectedIndex;
            var tareaSeleccionada = tareasActuales[indice];

            // Cogemos la lista principal de tareas
            var lista = servicio.Tasklists.List().Execute();
            var primeraLista = lista.Items[0];

            // Eliminamos
            servicio.Tasks.Delete(primeraLista.Id, tareaSeleccionada.Id).Execute();

            MessageBox.Show("Tarea eliminada correctamente.");

            // Actualizamos la lista visual
            actualizarLista();
        }
    }
}