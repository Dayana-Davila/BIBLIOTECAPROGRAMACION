using System;
using System.Windows.Forms;

namespace SistemaBiblioteca
{
    public partial class FormPrincipal : Form
    {

        public FormPrincipal()
        {
            InitializeComponent();
        }


        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FrmUsuarios f = new FrmUsuarios();

            f.Show();

        }

        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            FrmCategorias f = new FrmCategorias();

            f.Show();

        }

        private void librosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FrmLibros f = new FrmLibros();

            f.Show();

        }

        private void prestamosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FrmPrestamos f = new FrmPrestamos();

            f.Show();

        }

        private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmReportes f = new FrmReportes();

            f.Show();
            

        }
    }
       
}
    
    
