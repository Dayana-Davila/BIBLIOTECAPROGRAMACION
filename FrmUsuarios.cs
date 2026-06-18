using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace SistemaBiblioteca
{
    public partial class FrmUsuarios : Form
    {

        string conexion = @"Data Source=localhost;Initial Catalog=BibliotecaDB;Integrated Security=True";


        public FrmUsuarios()
        {
            InitializeComponent();
            MostrarUsuarios();
        }



        private void MostrarUsuarios()
        {

            SqlConnection cn = new SqlConnection(conexion);

            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Usuarios", cn);


            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvUsuarios.DataSource = dt;

        }
        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            txtNombre.Text = dgvUsuarios.CurrentRow.Cells[1].Value.ToString();

            txtApellido.Text = dgvUsuarios.CurrentRow.Cells[2].Value.ToString();

            txtCorreo.Text = dgvUsuarios.CurrentRow.Cells[3].Value.ToString();

            txtTelefono.Text = dgvUsuarios.CurrentRow.Cells[4].Value.ToString();

        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Entró al botón");


            try
            {

                SqlConnection cn = new SqlConnection(conexion);

                cn.Open();


                SqlCommand cmd = new SqlCommand(
                "INSERT INTO Usuarios VALUES(@n,@a,@c,@t)", cn);


                cmd.Parameters.AddWithValue("@n", txtNombre.Text);

                cmd.Parameters.AddWithValue("@a", txtApellido.Text);

                cmd.Parameters.AddWithValue("@c", txtCorreo.Text);

                cmd.Parameters.AddWithValue("@t", txtTelefono.Text);


                cmd.ExecuteNonQuery();


                MessageBox.Show("Usuario guardado");


                MostrarUsuarios();


                cn.Close();

            }

            catch (Exception error)
            {

                MessageBox.Show(error.Message);

            }

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {

            SqlConnection cn = new SqlConnection(conexion);

            cn.Open();


            SqlCommand cmd = new SqlCommand(

            "UPDATE Usuarios SET Nombre=@n, Apellido=@a, Correo=@c, Telefono=@t WHERE IdUsuario=@id", cn);


            cmd.Parameters.AddWithValue("@n", txtNombre.Text);

            cmd.Parameters.AddWithValue("@a", txtApellido.Text);

            cmd.Parameters.AddWithValue("@c", txtCorreo.Text);

            cmd.Parameters.AddWithValue("@t", txtTelefono.Text);


            cmd.Parameters.AddWithValue("@id",
            dgvUsuarios.CurrentRow.Cells[0].Value);


            cmd.ExecuteNonQuery();


            MessageBox.Show("Usuario actualizado");


            MostrarUsuarios();


            cn.Close();
        }

            private void btnEliminar_Click_1(object sender, EventArgs e)
        {

            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }


            SqlConnection cn = new SqlConnection(conexion);

            cn.Open();


            SqlCommand cmd = new SqlCommand(
            "DELETE FROM Usuarios WHERE IdUsuario=@id", cn);


            cmd.Parameters.AddWithValue("@id",
            dgvUsuarios.CurrentRow.Cells["IdUsuario"].Value);


            cmd.ExecuteNonQuery();


            MessageBox.Show("Usuario eliminado");


            MostrarUsuarios();


            cn.Close();

        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {

            SqlConnection cn = new SqlConnection(conexion);


            string consulta =
            "SELECT * FROM Usuarios WHERE Nombre LIKE @buscar";


            SqlDataAdapter da = new SqlDataAdapter(consulta, cn);


            da.SelectCommand.Parameters.AddWithValue(
            "@buscar",
            "%" + txtBuscar.Text + "%"
            );


            DataTable dt = new DataTable();


            da.Fill(dt);


            dgvUsuarios.DataSource = dt;

        }
    }


}