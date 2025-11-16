using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionTabla
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void productosBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.productosBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.productosDataSet);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'productosDataSet.Productos' Puede moverla o quitarla según sea necesario.
            this.productosTableAdapter.Fill(this.productosDataSet.Productos);

        }

        private void BotonInicio_Click(object sender, EventArgs e)
        {
            productosBindingSource.MoveFirst();
        }

        private void BotonAtras_Click(object sender, EventArgs e)
        {
            productosBindingSource.MovePrevious();
        }

        private void BotonAdelante_Click(object sender, EventArgs e)
        {
            productosBindingSource.MoveNext();
        }

        private void BotonFinal_Click(object sender, EventArgs e)
        {
            productosBindingSource.MoveLast();
        }

        private void BotonAñadir_Click(object sender, EventArgs e)
        {
            
        }
    }
}
