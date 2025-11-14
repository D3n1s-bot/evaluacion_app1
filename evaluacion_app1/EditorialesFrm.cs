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
    public partial class EditorialesFrm : Form

    {
        int editorial_id= 0;
        public EditorialesFrm()
        {
            InitializeComponent();
        }

        private void EditorialesFrm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Modelo.editorial.obtener();
            if (dataGridView1.Rows.Count > 0)
            {
                dataGridView1.Columns["id"].Visible = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = txtnombre.Text;
            string pais = txtpais.Text;
            string sitio_web = txtweb.Text;
            bool resultado = false;
            if (editorial_id == 0)
            {
                resultado = Modelo.editorial.Crear(nombre, pais, sitio_web);
            }
            else
            {
                resultado =Modelo.editorial.Editar(nombre, pais, sitio_web);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = dataGridView1.SelectedRows[0];
                editorial_id = Convert.ToInt32(fila.Cells["editorial_id"].Value);
                txtnombre.Text = fila.Cells["nombre"].Value.ToString();
                txtpais.Text = fila.Cells["pais"].Value.ToString();
                txtweb.Text = fila.Cells["sitio_web"].Value.ToString();
            }
            else
            {
                MessageBox.Show("Seleccione una fila para editar.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
            bool resultado = Modelo.editorial.Eliminar(id);
            if (resultado)
            {
                MessageBox.Show("Operación realizada con éxito.");
                dataGridView1.DataSource = Modelo.editorial.obtener();
            }
            else
            {
                MessageBox.Show("Error al realizar la operación.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
