using System;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace SistemaBiblioteca
{
    public partial class FrmReportes : Form
    {

        string conexion = @"Data Source=localhost;Initial Catalog=BibliotecaDB;Integrated Security=True";


        public FrmReportes()
        {
            InitializeComponent();
        }



        private void btnReporte_Click_1(object sender, EventArgs e)
        {

            SqlConnection cn = new SqlConnection(conexion);

            cn.Open();



            // Total usuarios

            SqlCommand cmdUsuarios = new SqlCommand(

            "SELECT COUNT(*) FROM Usuarios", cn);


            int usuarios = (int)cmdUsuarios.ExecuteScalar();


            lblTotalUsuarios.Text =
            "Usuarios registrados: " + usuarios;



            // Total libros

            SqlCommand cmdLibros = new SqlCommand(

            "SELECT COUNT(*) FROM Libros", cn);


            int libros = (int)cmdLibros.ExecuteScalar();


            lblTotalLibros.Text =
            "Libros registrados: " + libros;



            // Libros prestados

            SqlCommand cmdPrestamos = new SqlCommand(

            "SELECT COUNT(*) FROM Prestamos WHERE FechaDevolucion IS NULL", cn);



            int prestamos = (int)cmdPrestamos.ExecuteScalar();


            lblLibrosPrestados.Text =
            "Libros prestados: " + prestamos;



            // Usuario con más préstamos


            SqlCommand cmdMayor = new SqlCommand(

            @"SELECT TOP 1 
            CONCAT(u.Nombre,' ',u.Apellido) 

            FROM Usuarios u

            INNER JOIN Prestamos p

            ON u.IdUsuario=p.IdUsuario

            GROUP BY u.Nombre,u.Apellido

            ORDER BY COUNT(*) DESC", cn);



            object resultado = cmdMayor.ExecuteScalar();



            if (resultado != null)
            {

                lblUsuarioMasPrestamos.Text =
                "Más préstamos: " + resultado.ToString();

            }
            else
            {

                lblUsuarioMasPrestamos.Text =
                "Sin préstamos";

            }



            cn.Close();

        }
    }
}