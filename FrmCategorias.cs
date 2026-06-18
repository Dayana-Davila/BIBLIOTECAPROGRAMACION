using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SistemaBiblioteca
{
    public partial class FrmCategorias : Form
    {

        string conexion = @"Data Source=localhost;Initial Catalog=BibliotecaDB;Integrated Security=True";


        public FrmCategorias()
        {
            InitializeComponent();
            MostrarCategorias();
        }



        private void MostrarCategorias()
        {

            SqlConnection cn = new SqlConnection(conexion);

            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Categorias", cn);


            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvCategorias.DataSource = dt;

        }



        private void btnGuardarCategoria_Click(object sender, EventArgs e)
        {

            SqlConnection cn = new SqlConnection(conexion);

            cn.Open();


            SqlCommand cmd = new SqlCommand(

            "INSERT INTO Categorias VALUES(@n,@d)", cn);


            cmd.Parameters.AddWithValue("@n",
            txtNombreCategoria.Text);


            cmd.Parameters.AddWithValue("@d",
            txtDescripcion.Text);



            cmd.ExecuteNonQuery();


            MessageBox.Show("Categoría guardada");


            MostrarCategorias();


            cn.Close();

        }



        private void btnEliminarCategoria_Click(object sender, EventArgs e)
        {

            SqlConnection cn = new SqlConnection(conexion);

            cn.Open();


            SqlCommand cmd = new SqlCommand(

            "DELETE FROM Categorias WHERE IdCategoria=@id", cn);



            cmd.Parameters.AddWithValue("@id",

            dgvCategorias.CurrentRow.Cells[0].Value);



            cmd.ExecuteNonQuery();


            MessageBox.Show("Categoría eliminada");


            MostrarCategorias();


            cn.Close();

        }



        private void btnEditarCategoria_Click(object sender, EventArgs e)
        {

            SqlConnection cn = new SqlConnection(conexion);

            cn.Open();


            SqlCommand cmd = new SqlCommand(

            "UPDATE Categorias SET NombreCategoria=@n, Descripcion=@d WHERE IdCategoria=@id",
            cn);



            cmd.Parameters.AddWithValue("@n",
            txtNombreCategoria.Text);


            cmd.Parameters.AddWithValue("@d",
            txtDescripcion.Text);



            cmd.Parameters.AddWithValue("@id",

            dgvCategorias.CurrentRow.Cells[0].Value);



            cmd.ExecuteNonQuery();



            MessageBox.Show("Categoría actualizada");


            MostrarCategorias();


            cn.Close();

        }



        private void btnBuscarCategoria_Click(object sender, EventArgs e)
        {

            SqlConnection cn = new SqlConnection(conexion);


            SqlDataAdapter da = new SqlDataAdapter(

            "SELECT * FROM Categorias WHERE NombreCategoria LIKE @b",
            cn);



            da.SelectCommand.Parameters.AddWithValue("@b",

            "%" + txtBuscarCategoria.Text + "%");



            DataTable dt = new DataTable();


            da.Fill(dt);



            dgvCategorias.DataSource = dt;

        }

        
            private void btnGuardarCategoria_Click_1(object sender, EventArgs e)
        {

            MessageBox.Show("Entró al botón");


            try
            {

                SqlConnection cn = new SqlConnection(conexion);

                cn.Open();


                SqlCommand cmd = new SqlCommand(

                "INSERT INTO Categorias (NombreCategoria, Descripcion) VALUES (@n,@d)", cn);



                cmd.Parameters.AddWithValue("@n", txtNombreCategoria.Text);


                cmd.Parameters.AddWithValue("@d", txtDescripcion.Text);



                cmd.ExecuteNonQuery();



                MessageBox.Show("Categoría guardada");


                MostrarCategorias();


                cn.Close();

            }

            catch (Exception error)
            {

                MessageBox.Show(error.Message);

            }

        }

        private void btnEliminarCategoria_Click_1(object sender, EventArgs e)
        {

            try
            {

                SqlConnection cn = new SqlConnection(conexion);

                cn.Open();


                SqlCommand cmd = new SqlCommand(

                "DELETE FROM Categorias WHERE IdCategoria=@id", cn);


                cmd.Parameters.AddWithValue("@id",
                dgvCategorias.CurrentRow.Cells["IdCategoria"].Value);



                cmd.ExecuteNonQuery();



                MessageBox.Show("Categoría eliminada");


                MostrarCategorias();


                cn.Close();

            }

            catch (Exception error)
            {

                MessageBox.Show(error.Message);

            }

        }

        private void btnEditarCategoria_Click_1(object sender, EventArgs e)
        {
            try
            {

                SqlConnection cn = new SqlConnection(conexion);

                cn.Open();



                SqlCommand cmd = new SqlCommand(

                "UPDATE Categorias SET NombreCategoria=@n, Descripcion=@d WHERE IdCategoria=@id",
                cn);



                cmd.Parameters.AddWithValue("@n",
                txtNombreCategoria.Text);



                cmd.Parameters.AddWithValue("@d",
                txtDescripcion.Text);



                cmd.Parameters.AddWithValue("@id",

                dgvCategorias.CurrentRow.Cells[0].Value);



                cmd.ExecuteNonQuery();



                MessageBox.Show("Categoría actualizada");


                MostrarCategorias();


                cn.Close();

            }

            catch (Exception error)
            {

                MessageBox.Show(error.Message);

            }

        }
    }
       
}
