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
using static Mysqlx.Notice.Warning.Types;

namespace Projeto_Microcontrolador
{
    public partial class Form4 : Form
    {

        private Label dataLabel;
        public string connectionString = "server=127.0.0.1;userid=root;password=;database=user_db";
        private string filePath;

        public Form4()
        {
            InitializeComponent();
        }

       
        public string gender;
        public string level;
        public string selectedUser;

        private void Form4_Load(object sender, EventArgs e)
        {
            
        }

        private void btnCadastrar_Click(object sender, EventArgs e)

        {
            string connectionString = "server=127.0.0.1;userid=root;password=;database=user_db";
            string username = this.tbNome.Text;
            string password = this.tbSenha.Text;
            string login = this.tbLogin.Text;
            string birth_date = this.tbData.Text;
            string gender = cbMasculino.Checked ? "Masculino" : "Feminino";
            string level = cbBasico.Checked ? "Básico" : "Admin";
            string status = cbHabilitado.Checked ? "Habilitado" : "Desabilitado";
            if (!string.IsNullOrWhiteSpace(tbNome.Text)
                && !string.IsNullOrWhiteSpace(tbData.Text)
                && !string.IsNullOrWhiteSpace(tbLogin.Text)
                && !string.IsNullOrWhiteSpace(tbSenha.Text))
            {
                if (cbAdmin.Checked) 
                {
                    string query = "INSERT INTO admin_login (login, password, username, birth_date, gender, level, status) VALUES (@login, @password, @username,@birth_date, @gender, @level, @status)";
                    InsertDataIntoDatabase(connectionString, query, username, password, login, birth_date, gender, level, status);
                    string queryPath = "UPDATE admin_login SET directory = @directory WHERE login = @login";
                    StoreDirectoryPath(queryPath, login, filePath);
                }
                if(cbBasico.Checked)
                {
                    string query = "INSERT INTO usuarios_login (login, password, username, birth_date, gender, level, status) VALUES (@login, @password, @username, @birth_date, @gender, @level, @status)";
                    InsertDataIntoDatabase(connectionString, query, username, password, login, birth_date, gender, level, status);
                    string queryPath = "UPDATE usuarios_login SET directory = @directory WHERE login = @login";
                    StoreDirectoryPath(queryPath, login, filePath);
                }
                else
                {
                    MessageBox.Show("All fields must be filled out before proceeding.");
                }
            }
            else 
            {
                MessageBox.Show("All fields must be filled out before proceeding.");
            }
        }

        private void InsertDataIntoDatabase(string connectionString, string query, string username, string password, string login, string birth_date, string gender, string level, string status)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@birth_date", birth_date);
                    command.Parameters.AddWithValue("@gender", gender);
                    command.Parameters.AddWithValue("@level", level);
                    command.Parameters.AddWithValue("@status", status);
                    command.ExecuteNonQuery();
                    MessageBox.Show("Dados inseridos com sucesso!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }


        private void cbbUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void LoadUsernames() 
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try 
                {
                    connection.Open(); 
                    string query = "SELECT login FROM usuarios_login UNION SELECT login FROM admin_login";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    MySqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        cbbUsuarios.Items.Add(reader["login"].ToString());
                    }
                    connection.Close(); 
                }
                catch (Exception ex) 
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }


        private void ValidateCheckBoxes(CheckBox cb1, CheckBox cb2)
        {
            if (cb1.Checked)
            {
                cb2.Enabled = false;
            }
            else
            {
                cb2.Enabled = true;
            }
            if (cb2.Checked)
            {
                cb1.Enabled = false;
            }
            else
            {
                cb1.Enabled = true;
            }
        }

        private string GetDataFromDatabase(string connectionString, string query)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    MySqlCommand command = new MySqlCommand(query, connection);
                    MySqlDataReader reader = command.ExecuteReader();
                    string result = "";
                    while (reader.Read())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            result += reader.GetValue(i).ToString() + " ";
                        }
                        result += Environment.NewLine;
                    }
                    connection.Close();
                    return result;
                }
                catch (Exception ex)
                {
                    return $"Error: {ex.Message}";
                }
            }
        }


        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            string selectedUsername = cbbUsuarios.Text; 
            if (!string.IsNullOrEmpty(selectedUsername))
            {
                string username = tbNome.Text; 
                string login = tbLogin.Text;
                string password = tbSenha.Text; 
                string birth_date = tbData.Text;
                string gender = cbMasculino.Checked ? "Masculino" : "Feminino"; 
                string level = cbBasico.Checked ? "Básico" : "Admin";
                string status = cbHabilitado.Checked ? "Habilitado" : "Desabilitado";
                UserUpdater userUpdater = new UserUpdater();
                bool success = userUpdater.UpdateUserData(selectedUsername, username, password, login, birth_date, gender, level, status);
                if (success) 
                {
                    MessageBox.Show("User info updated successfully.");
                    LoadUsernames();
                }
                else 
                {
                    MessageBox.Show("Failed to update user info."); 
                }
            }
            else 
            {
                MessageBox.Show("Please select a user to update."); 
            }

        }


        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog()) 
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"; 
                openFileDialog.FilterIndex = 1;
                openFileDialog.Multiselect = false;
                DialogResult result = openFileDialog.ShowDialog();
                if (result == DialogResult.OK) 
                {
                    filePath = openFileDialog.FileName;
                    pbUsuario.Image = Image.FromFile(filePath);
                    pbUsuario.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                
            }

        }

        private void StoreDirectoryPath(string queryPath,string login, string filePath)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try 
                {
                    connection.Open();  
                    MySqlCommand command = new MySqlCommand(queryPath, connection); 
                    command.Parameters.AddWithValue("@login", login); 
                    command.Parameters.AddWithValue("@directory", filePath);
                    command.ExecuteNonQuery();
                }
                catch (MySqlException ex) 
                {
                    MessageBox.Show($"Database error: {ex.Message}");
                }
                catch (Exception ex) 
                {
                    MessageBox.Show($"Unexpected error: {ex.Message}");
                }
                finally 
                {
                    connection.Close();
                }
            }
        }


        #region Validate Checkboxes Events
        private void cbMasculino_CheckedChanged(object sender, EventArgs e)
        {
            ValidateCheckBoxes(cbMasculino, cbFeminino);
        }

        private void cbFeminino_CheckedChanged(object sender, EventArgs e)
        {
            ValidateCheckBoxes(cbMasculino, cbFeminino);
        }

        private void cbBasico_CheckedChanged(object sender, EventArgs e)
        {
            ValidateCheckBoxes(cbBasico, cbAdmin);
        }

        private void cbAdmin_CheckedChanged(object sender, EventArgs e)
        {
            ValidateCheckBoxes(cbBasico, cbAdmin);
        }

        private void CbHabilitado_CheckChanged(object sender, EventArgs e)
        {
            ValidateCheckBoxes(cbHabilitado, cbDesabilitado);
        }

        private void CbDesabilitado_CheckChanged(object sender, EventArgs e)
        {
            ValidateCheckBoxes(cbHabilitado, cbDesabilitado);
        }

        #endregion
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            tbNome.Text = "";
            tbData.Text = "";
            tbLogin.Text = "";
            tbSenha.Text = "";
            cbAdmin.Checked = false;
            cbBasico.Checked = false;
            cbMasculino.Checked = false;
            cbFeminino.Checked = false;
            cbHabilitado.Checked = false;
            cbDesabilitado.Checked = false;
        }

        private void pbUsuario_Click(object sender, EventArgs e)
        {

        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            cbbUsuarios.Items.Clear();
            LoadUsernames();
        }


        private void DeleteUser(string login) 
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString)) 
            {
                try { connection.Open();
                    string query = "DELETE FROM usuarios_login WHERE login = @login";
                    MySqlCommand command = new MySqlCommand(query, connection); command.Parameters.AddWithValue("@login", login);
                    int result = command.ExecuteNonQuery(); 
                    connection.Close(); 
                    if (result > 0)
                    {
                        MessageBox.Show("Basic User deleted successfully.");
                        LoadUsernames();
                    }
                    else
                    {
                        MessageBox.Show("No basic user found with the specified username.");
                    }
                }
                catch (Exception ex) 
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }

                try
                {
                    connection.Open();
                    string query = "DELETE FROM admin_login WHERE login = @login";
                    MySqlCommand command = new MySqlCommand(query, connection); command.Parameters.AddWithValue("@login", login);
                    int result = command.ExecuteNonQuery();
                    connection.Close();
                    if (result > 0)
                    {
                        MessageBox.Show("Admin User deleted successfully.");
                        LoadUsernames();
                    }
                    else
                    {
                        MessageBox.Show("No admin user found with the specified username.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void btnDeletar_Click(object sender, EventArgs e)
        {
            selectedUser = cbbUsuarios.Text;
            DeleteUser(selectedUser);
        }
    }


    public class UserUpdater
    {
        private string connectionString = "server=127.0.0.1;userid=root;password=;database=user_db";

        public bool UpdateUserData(string selectedUsername, string username, string password, string login, string birth_date, string gender, string level, string status) 
        { 
            using (MySqlConnection connection = new MySqlConnection(connectionString)) 
            {
                try 
                {
                    connection.Open();
                    string query = @" UPDATE usuarios_login SET username = @newUsername, login = @login, password = @password, birth_date = @birth_date, gender = @gender, level = @level, status = @status WHERE username = @selectedUsername"; 
                    MySqlCommand cmd = new MySqlCommand(query, connection); 
                    cmd.Parameters.AddWithValue("@selectedUsername", selectedUsername);
                    cmd.Parameters.AddWithValue("@newUsername", username); 
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@login", login); 
                    cmd.Parameters.AddWithValue("@birth_date", birth_date); 
                    cmd.Parameters.AddWithValue("@gender", gender); 
                    cmd.Parameters.AddWithValue("@level", level);
                    cmd.Parameters.AddWithValue("@status", status);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (MySqlException ex) 
                {
                    Console.WriteLine($"Database error: {ex.Message}");
                    return false;
                }
                catch (Exception ex) 
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}"); 
                    return false; 
                }
            }
        }

    }


}
