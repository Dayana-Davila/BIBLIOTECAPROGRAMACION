using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace SistemaBiblioteca
{
    public partial class FrmLibros : Form
    {


        string conexion = @"Data Source=localhost;Initial Catalog=BibliotecaDB;Integrated Security=True";


        public FrmLibros()
        {
            InitializeComponent();

            CargarCategorias();

            MostrarLibros();
        }



        private void CargarCategorias()
        {

            SqlConnection cn = new SqlConnection(conexion);


            SqlDataAdapter da = new SqlDataAdapter(

            "SELECT IdCategoria, NombreCategoria FROM Categorias", cn);



            DataTable dt = new DataTable();


            da.Fill(dt);



            cmbCategoria.DataSource = dt;


            cmbCategoria.DisplayMember = "NombreCategoria";


            cmbCategoria.ValueMember = "IdCategoria";

        }



        private void MostrarLibros()
        {

            SqlConnection cn = new SqlConnection(conexion);



            SqlDataAdapter da = new SqlDataAdapter(

            @"SELECT l.IdLibro,
            l.Titulo,
            l.Autor,
            l.Anio,
            c.NombreCategoria

            FROM Libros l

            INNER JOIN Categorias c

            ON l.IdCategoria=c.IdCategoria", cn);



            DataTable dt = new DataTable();



            da.Fill(dt);

            dgvLibros.DataSource = dt;


        }




        private void btnGuardarLibro_Click(object sender, EventArgs e)
        {


            SqlConnection cn = new SqlConnection(conexion);


            cn.Open();



            SqlCommand cmd = new SqlCommand(

            @"INSERT INTO Libros
            (Titulo,Autor,Anio,IdCategoria)

            VALUES
            (@t,@a,@an,@c)", cn);



            cmd.Parameters.AddWithValue("@t",
            txtTitulo.Text);



            cmd.Parameters.AddWithValue("@a",
            txtAutor.Text);



            cmd.Parameters.AddWithValue("@an",
            txtAnio.Text);



            cmd.Parameters.AddWithValue("@c",
            cmbCategoria.SelectedValue);



            cmd.ExecuteNonQuery();



            MessageBox.Show("Libro guardado");



            MostrarLibros();


            cn.Close();

        }

        private void btnGuardarLibro_Click_1(object sender, EventArgs e)
        {
            
            try
            {

                SqlConnection cn = new SqlConnection(conexion);

                cn.Open();


                SqlCommand cmd = new SqlCommand(

                @"INSERT INTO Libros
        (Titulo, Autor, Anio, IdCategoria)

        VALUES
        (@t,@a,@an,@c)", cn);



                cmd.Parameters.AddWithValue("@t",
                txtTitulo.Text);



                cmd.Parameters.AddWithValue("@a",
                txtAutor.Text);



                cmd.Parameters.AddWithValue("@an",
                txtAnio.Text);



                cmd.Parameters.AddWithValue("@c",
                cmbCategoria.SelectedValue);



                cmd.ExecuteNonQuery();



                MessageBox.Show("Libro guardado");


                MostrarLibros();


                cn.Close();

            }

            catch (Exception error)
            {

                MessageBox.Show(error.Message);

            }

        }
        private void dgvLibros_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            txtTitulo.Text = dgvLibros.CurrentRow.Cells[1].Value.ToString();

            txtAutor.Text = dgvLibros.CurrentRow.Cells[2].Value.ToString();

            txtAnio.Text = dgvLibros.CurrentRow.Cells[3].Value.ToString();

        }

        private void btnEditarLibro_Click(object sender, EventArgs e)
        {

            try
            {

                SqlConnection cn = new SqlConnection(conexion);

                cn.Open();


                SqlCommand cmd = new SqlCommand(

                @"UPDATE Libros SET
        Titulo=@t,
        Autor=@a,
        Anio=@an,
        IdCategoria=@c

        WHERE IdLibro=@id", cn);



                cmd.Parameters.AddWithValue("@t",
                txtTitulo.Text);


                cmd.Parameters.AddWithValue("@a",
                txtAutor.Text);


                cmd.Parameters.AddWithValue("@an",
                txtAnio.Text);


                cmd.Parameters.AddWithValue("@c",
                cmbCategoria.SelectedValue);



                cmd.Parameters.AddWithValue("@id",

                dgvLibros.CurrentRow.Cells[0].Value);



                cmd.ExecuteNonQuery();



                MessageBox.Show("Libro actualizado");


                MostrarLibros();


                cn.Close();

            }

            catch (Exception error)
            {

                MessageBox.Show(error.Message);

            }

        }

        private void btnEliminarLibro_Click(object sender, EventArgs e)
        { 

            try
            {

                SqlConnection cn = new SqlConnection(conexion);

                cn.Open();


                SqlCommand cmd = new SqlCommand(

                "DELETE FROM Libros WHERE IdLibro=@id", cn);



                

                cmd.Parameters.AddWithValue("@id",
                dgvLibros.CurrentRow.Cells["IdLibro"].Value);



                cmd.ExecuteNonQuery();



                MessageBox.Show("Libro eliminado");


                MostrarLibros();


                cn.Close();

            }

            catch (Exception error)
            {

                MessageBox.Show(error.Message);

            }

        }

        private void btnBuscarLibro_Click(object sender, EventArgs e)
        {

            SqlConnection cn = new SqlConnection(conexion);



            SqlDataAdapter da = new SqlDataAdapter(

            @"SELECT l.IdLibro,
    l.Titulo,
    l.Autor,
    l.Anio,
    c.NombreCategoria

    FROM Libros l

    INNER JOIN Categorias c

    ON l.IdCategoria=c.IdCategoria

    WHERE l.Titulo LIKE @b", cn);



            da.SelectCommand.Parameters.AddWithValue("@b",

            "%" + txtBuscarLibro.Text + "%");



            DataTable dt = new DataTable();


            da.Fill(dt);



            dgvLibros.DataSource = dt;

        }
    }
      
}