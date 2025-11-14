using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using evaluacion_app1.Modelo;

namespace evaluacion_app1
{
    public partial class Categorias : Form
    {
        int categorias_id;
        public Categorias()
        {
            InitializeComponent();
        }

        private void Categorias_Load(object sender, EventArgs e)
        {
            dataGridView1 = new DataGridView();
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Columns["id"].Visible = false;
            }

        }

        private void Guardar_Click(object sender, EventArgs e)
        {
            string nombre = txtnom_c.Text;
            bool resultado = false;
            if (categorias_id == 0)
            {
                resultado = categoria.Editar(categorias_id,nombre);
            }
            else
            {
                MessageBox.Show("Error al realizar la operación.");

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dataGridView1.SelectedRows[0];
                categorias_id = Convert.ToInt32(fila.Cells["categorias_id"].Value);
                txtnom_c.Text = fila.Cells["nombre"].Value.ToString();
            }
            else
            {
                MessageBox.Show("Seleccione una fila para editar.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["categorias_id"].Value);
            bool resultado = categoria.Eliminar(id);
            if (resultado)
            {
                MessageBox.Show("Categoría eliminada con éxito.");
                dataGridView1.DataSource = categoria.obtener();
            }
            else
            {
                MessageBox.Show("Error al eliminar la categoría.");
            }
        }
        private void LimpiarCampos()
        {
            categorias_id = 0;
            txtnom_c.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
