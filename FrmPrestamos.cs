using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace SistemaBiblioteca
{
    public partial class FrmPrestamos : Form
    {


        string conexion = @"Data Source=localhost;Initial Catalog=BibliotecaDB;Integrated Security=True";



        public FrmPrestamos()
        {
            InitializeComponent();

            CargarUsuarios();

            CargarLibros();

            MostrarPrestamos();

        }




        private void CargarUsuarios()
        {

            SqlConnection cn = new SqlConnection(conexion);


            SqlDataAdapter da = new SqlDataAdapter(

            "SELECT IdUsuario, CONCAT(Nombre,' ',Apellido) AS Nombre FROM Usuarios",
            cn);



            DataTable dt = new DataTable();


            da.Fill(dt);



            cmbUsuariosPrestamo.DataSource = dt;


            cmbUsuariosPrestamo.DisplayMember = "Nombre";


            cmbUsuariosPrestamo.ValueMember = "IdUsuario";


        }





        private void CargarLibros()
        {

            SqlConnection cn = new SqlConnection(conexion);


            SqlDataAdapter da = new SqlDataAdapter(

            "SELECT IdLibro,Titulo FROM Libros",
            cn);



            DataTable dt = new DataTable();


            da.Fill(dt);



            cmbLibrosPrestamo.DataSource = dt;


            cmbLibrosPrestamo.DisplayMember = "Titulo";


            cmbLibrosPrestamo.ValueMember = "IdLibro";


        }





        private void MostrarPrestamos()
        {

            SqlConnection cn = new SqlConnection(conexion);



            SqlDataAdapter da = new SqlDataAdapter(

            @"SELECT 
            p.IdPrestamo,
            CONCAT(u.Nombre,' ',u.Apellido) Usuario,
            l.Titulo Libro,
            p.FechaPrestamo,
            p.FechaDevolucion

            FROM Prestamos p

            INNER JOIN Usuarios u

            ON p.IdUsuario=u.IdUsuario

            INNER JOIN Libros l

            ON p.IdLibro=l.IdLibro", cn);



            DataTable dt = new DataTable();



            da.Fill(dt);



            dgvPrestamos.DataSource = dt;


        }






        private void btnRegistrarPrestamo_Click(object sender, EventArgs e)
        {

            try
            {


                SqlConnection cn = new SqlConnection(conexion);


                cn.Open();



                SqlCommand cmd = new SqlCommand(

                @"INSERT INTO Prestamos
                (IdUsuario,IdLibro,FechaPrestamo)

                VALUES
                (@u,@l,@f)", cn);



                cmd.Parameters.AddWithValue("@u",
                cmbUsuariosPrestamo.SelectedValue);



                cmd.Parameters.AddWithValue("@l",
                cmbLibrosPrestamo.SelectedValue);



                cmd.Parameters.AddWithValue("@f",
                dtpFechaPrestamo.Value);



                cmd.ExecuteNonQuery();



                MessageBox.Show("Préstamo registrado");


                MostrarPrestamos();


                cn.Close();


            }

            catch (Exception error)
            {

                MessageBox.Show(error.Message);

            }


        }
        private void btnDevolverLibro_Click(object sender, EventArgs e)
        {

            try
            {

                SqlConnection cn = new SqlConnection(conexion);

                cn.Open();


                SqlCommand cmd = new SqlCommand(

                @"UPDATE Prestamos

        SET FechaDevolucion=@fecha

        WHERE IdPrestamo=@id", cn);



                cmd.Parameters.AddWithValue("@fecha",

                DateTime.Now);



                cmd.Parameters.AddWithValue("@id",

                dgvPrestamos.CurrentRow.Cells[0].Value);



                cmd.ExecuteNonQuery();



                MessageBox.Show("Libro devuelto correctamente");


                MostrarPrestamos();


                cn.Close();


            }

            catch (Exception error)
            {

                MessageBox.Show(error.Message);

            }

        }
    }
}
