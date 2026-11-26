using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_Microcontrolador
{
    public partial class Form3 : Form
    {

        public Form3()
        {
            InitializeComponent();
        }

        public string connectionString = "server=127.0.0.1;userid=root;password=;database=user_db";

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void btnAutenticar_Click(object sender, EventArgs e)
        {
            AdminAuthentication auth = new AdminAuthentication();
            string login = tbLoginA.Text;
            string password = tbSenhaA.Text;
            bool isValidAdmin = auth.VerifyAdmin(login, password);
            MessageBox.Show("O Usuário é válido: " + isValidAdmin);
            if (isValidAdmin && CheckAdminStatus(login) == true)
            {
                Form4 fourthForm = new Form4();
                fourthForm.Show();
            }
            else 
            {
                MessageBox.Show("Verifique se o usuário existe e está habilitado!");
            }

        }



        private void TextBox_Enter(object sender, EventArgs e)
        {

        }

        private void tbSenhaA_TextChanged(object sender, EventArgs e)
        {

        }

        public bool CheckAdminStatus(string login)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string queryUsuarios = "SELECT status FROM usuarios_login WHERE login = @login";
                    MySqlCommand cmdUsuarios = new MySqlCommand(queryUsuarios, connection);
                    cmdUsuarios.Parameters.AddWithValue("@login", login);
                    using (MySqlDataReader reader = cmdUsuarios.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string status = reader.GetString("status");
                            if (status.Contains("Habilitado"))
                            {
                                return true;
                            }
                        }
                    }

                    string queryAdmin = "SELECT status FROM admin_login WHERE login = @login";
                    MySqlCommand cmdAdmin = new MySqlCommand(queryAdmin, connection);
                    cmdAdmin.Parameters.AddWithValue("@login", login);
                    using (MySqlDataReader reader = cmdAdmin.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string status = reader.GetString("status");
                            if (status.Contains("Habilitado"))
                            {
                                return true;
                            }
                        }
                    }
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while connecting to MySQL: " + ex.Message);
                    return false;
                }
            }
        }

    }

    public class AdminAuthentication
    {

        private string connectionString = "Server=localhost;Database=user_db;User ID=root;Password=;";
        public bool VerifyAdmin(string login, string password)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {

                try
                {
                    connection.Open();
                    string query = "SELECT * FROM admin_login WHERE login = @login AND password = @password";
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while connecting to MySQL: " + ex.Message);
                    return false;
                }
            }
        }
    }

}
