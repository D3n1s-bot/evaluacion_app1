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
    public partial class AutoresFrm : Form
    {
        int autores_id;
        public AutoresFrm()
        {
            InitializeComponent();
        }

        private void AutoresFrm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = autor.obtener();
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Columns["id"].Visible = false;
            }
        }
        private void button1_click(object sender, EventArgs e)
        {
            string nombres = txtnombre.Text;
            string apellidos = txtapellido.Text;
            string fecha_nacimiento = txtfechna.Text;
            string pais = txtpais.Text;
            string biografia = txtbiog.Text;
            bool resultado=false;
            if(autores_id == 0)
            {
                resultado = autor.Crear(nombres, apellidos, fecha_nacimiento, pais, biografia);
            }
            else
            {
                resultado = autor.Editar(autores_id, nombres, apellidos, fecha_nacimiento, pais, biografia);
            }
            if(resultado)
            {
                MessageBox.Show("Operación realizada con éxito.");
                dataGridView1.DataSource = autor.obtener();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Error al realizar la operación.");
            }

        }
        private void LimpiarCampos()
        {
            autores_id = 0;
            txtnombre.Text = "";
            txtapellido.Text = "";
            txtfechna.Text = "";
            txtpais.Text = "";
            txtbiog.Text = "";
        }
        private void button2_click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dataGridView1.SelectedRows[0];
                autores_id = Convert.ToInt32(fila.Cells["autores_id"].Value);
                txtnombre.Text = fila.Cells["nombres"].Value.ToString();
                txtapellido.Text = fila.Cells["apellidos"].Value.ToString();
                txtfechna.Text = fila.Cells["fecha_nacimiento"].Value.ToString();
                txtpais.Text = fila.Cells["pais"].Value.ToString();
                txtbiog.Text = fila.Cells["biografia"].Value.ToString();
            }
            else
            {
                MessageBox.Show("Seleccione una fila para editar.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id=Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
            bool resultado = autor.Eliminar(id);
            if (resultado)
            {
                MessageBox.Show("Autor eliminado con éxito.");
                dataGridView1.DataSource = autor.obtener();
            }
            else
            {
                MessageBox.Show("Error al eliminar el autor.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
