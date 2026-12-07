using System;
//libreria para la conexion a mi base de datos 
using System.Data.SqlClient;
using System.Windows.Forms;

namespace proyectoavancefina
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
        //-------------------------------------boton de login------------------------------------
        //compruebo si los txts estan vacios y mando un mensaje 
        //txtuser.Text == string.Empty && txtpassword.Text == string.Empty (solo ambos vacio)
        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtuser.Text) || string.IsNullOrWhiteSpace(txtpassword.Text))
            {
                MessageBox.Show("Ingrese usuario y contraseña", "Login");
                return;
            }
            //conexion a la base de datos 
            //la consulta a SQL, filtro con where para que solo me de el nombre y la contraseña = a los parametros 

            string cadenaconexion = @"Server = (localdb)\MSSQLLocalDB; Database = Abarroteria; Integrated Security = True";
            string query = "SELECT id_empleado, nombre, puesto FROM Empleados WHERE nombre = @nombre AND contrasena = @contrasena";


            using (SqlConnection cn = new SqlConnection(cadenaconexion))
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                //asignacion de parametros, trim quita los espacios al incio y fin 
                //evita entradas de inyeccion con OR 1=1 -- y se trata todo como dato, no como codigo
                cmd.Parameters.AddWithValue("@nombre", txtuser.Text.Trim());
                cmd.Parameters.AddWithValue("@contrasena", txtpassword.Text.Trim());

                //abre la conexion 
                //si lo encuentra, guarda los datos en la clase sesion para usarlos en otro form
                //el real devuelve true si coincide, false sino y pasa al else 
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read()) // encontró al empleado
                    {
                        //empieza en 0, la 1era la lee como entero, la 2 y 3 como tecto
                        Sesion.id_empleado = dr.GetInt32(0);
                        Sesion.nombre = dr.GetString(1);
                        Sesion.puesto = dr.GetString(2);


                        ///lamado al menu, ya puedes entrar
                        //oculta el control al usuario Hde()
                        Menu menuprincipal = new Menu();
                        this.Hide();
                        menuprincipal.Show();
                    }
                    else
                    {
                        MessageBox.Show("usuario o contraseña incorrecta", "Login");
                    }
                }
            }
        }
        //en caso de cerrar sesion y el login se muestre limpio 
        private void Login_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                txtuser.Clear();
                txtpassword.Clear();
                txtuser.Focus();
            }
        }

    }
}
