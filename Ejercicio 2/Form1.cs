using System;
using System.Collections.Generic; 
using System.IO;                  
using System.Linq;                
using System.Windows.Forms;

namespace Ejercicio_2
{

    public partial class Form1 : Form
    {
        string rutaDatos = "datos_indexados.txt";

        Dictionary<string, int> indice = new Dictionary<string, int>();

        int totalLineas = 0;
        public Form1()
        {
            InitializeComponent();
            CargarIndice();
        }

        private void CargarIndice()
        {
            indice.Clear();
            totalLineas = 0;

            if (File.Exists(rutaDatos))
            {

                string[] lineas = File.ReadAllLines(rutaDatos);
                foreach (string linea in lineas)
                {

                    string[] partes = linea.Split(',');
                    if (partes.Length > 0)
                    {
                        string id = partes[0];

                        indice[id] = totalLineas;
                    }
                    totalLineas++;
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string id = txtId.Text;


            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("El ID es obligatorio.");
                return;
            }
            if (indice.ContainsKey(id))
            {
                MessageBox.Show("Este ID ya existe. Por favor usa otro.");
                return;
            }

            try
            {

                using (StreamWriter escritor = new StreamWriter(rutaDatos, true))
                {
                    string nuevoRegistro = $"{id},{txtNombre.Text},{txtEdad.Text}";
                    escritor.WriteLine(nuevoRegistro);
                }


                indice[id] = totalLineas;
                totalLineas++;

                MessageBox.Show("Registro guardado e indexado correctamente.");
                txtId.Clear(); txtNombre.Clear(); txtEdad.Clear();
                txtId.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string idBuscado = txtId.Text;

           
            if (indice.ContainsKey(idBuscado))
            {
                
                int numeroLinea = indice[idBuscado];

                
                string registroEncontrado = File.ReadLines(rutaDatos).ElementAt(numeroLinea);

                
                string[] partes = registroEncontrado.Split(',');
                lblResultado.Text = $"¡Encontrado!\nNombre: {partes[1]}\nEdad: {partes[2]}\n(Ubicado en la línea {numeroLinea})";
            }
            else
            {
                lblResultado.Text = "No se encontró ningún registro con ese ID.";
            }
        }
    }
}
