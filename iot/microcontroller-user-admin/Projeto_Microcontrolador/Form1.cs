using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_Microcontrolador
{


    public partial class Form1 : Form
    {


        public string connectionString = "server=127.0.0.1;userid=root;password=;database=user_db";
        int counter = 0;

        public Form1()
        {
            InitializeComponent();
        }




        private void btnRelatorio_Click(object sender, EventArgs e)
        {
            while (counter == 0)
            {
                Form2 secondForm = new Form2();
                secondForm.Show();
                counter++;
            }
        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            UserAuthentication auth = new UserAuthentication();
            string login = tbLogin.Text;
            string password = tbSenha.Text;
            bool isValidUser = auth.VerifyUser(login, password);
            MessageBox.Show("O Usuário é válido: " + isValidUser);
            if (isValidUser && CheckStatus(login) == true)
            {
                lblUserInfo.Text = $"Acesso Liberado para Usuário {tbLogin.Text.ToUpper()}";
                lblUserInfo.ForeColor = SystemColors.Control;
                lblUserInfo.BackColor = Color.Green;
                string directory = GetDirectory(login);
                if (!string.IsNullOrEmpty(directory) && System.IO.File.Exists(directory))
                {
                    pbUserImage.Visible = true;
                    pbUserImage.Image = Image.FromFile(directory);
                }
                else
                {
                    MessageBox.Show("Invalid directory path or file does not exist.");
                }
            }
            else
            {
                lblUserInfo.Text = $"Acesso negado para Usuário {tbLogin.Text.ToUpper()},\n Verifique se o usuário existe e está habilitado!";
                lblUserInfo.ForeColor = SystemColors.Control;
                lblUserInfo.BackColor = Color.DarkRed;
            }
        }


        private void btnAutenticacao_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pbUserImage.Visible = false;
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            Form3 thirdForm = new Form3();
            thirdForm.Show();
            counter++;
        }


        private string GetDirectory(string login)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT directory FROM usuarios_login WHERE login = @login UNION SELECT directory FROM admin_login WHERE login = @login";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@login", login);
                    object result = command.ExecuteScalar();
                    connection.Close();
                    return result?.ToString() ?? string.Empty;
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Database error: {ex.Message}");
                    return null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Unexpected error: {ex.Message}");
                    return null;
                }
            }
        }


        private void btnAuth_Click(object sender, EventArgs e)
        {

        }

        private void lblUserInfo_Click(object sender, EventArgs e)
        {

        }

        private void pbUserImage_Click(object sender, EventArgs e)
        {

        }

        public bool CheckStatus(string login)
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




    public class UserAuthentication
    {
        private string connectionString = "Server=localhost;Database=user_db;User ID=root;Password=;"; 
        public bool VerifyUser(string login, string password)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query1 = "SELECT * FROM usuarios_login WHERE login = @login AND password = @password";
                    MySqlCommand cmd1 = new MySqlCommand(query1, connection);
                    cmd1.Parameters.AddWithValue("@login", login);
                    cmd1.Parameters.AddWithValue("@password", password);
                    using (MySqlDataReader reader1 = cmd1.ExecuteReader())
                    {
                        if (reader1.HasRows)
                        {
                            return true;
                        }
                    }


                    string query2 = "SELECT * FROM admin_login WHERE login = @login AND password = @password";
                    MySqlCommand cmd2 = new MySqlCommand(query2, connection);
                    cmd2.Parameters.AddWithValue("@login", login);
                    cmd2.Parameters.AddWithValue("@password", password);
                    using (MySqlDataReader reader2 = cmd2.ExecuteReader())
                    {
                        if (reader2.HasRows)
                        {
                            return true;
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
}
