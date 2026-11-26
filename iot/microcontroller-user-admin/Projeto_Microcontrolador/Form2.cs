using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data;
using MySql.Data.MySqlClient;
using static System.Net.Mime.MediaTypeNames;
using OfficeOpenXml;

namespace Projeto_Microcontrolador
{
    public partial class Form2 : Form
    {

        private Label dataLabel;

        public Form2()
        {
            InitializeComponent();
        }

        

        private void Form2_Load(object sender, EventArgs e)
        {
            dataLabel = new Label
            {
                Location = new Point(70, 220),
                AutoSize = true,
                Font = new Font("Consolas", 10, FontStyle.Regular),
                Padding = new Padding(10),
                BackColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
            };


            Console.WriteLine("DataLabel created and added to form.");
            this.Controls.Add(dataLabel);
        }

        private void LoadButton_Click(object sender, EventArgs e)
        {
            string connectionString = "server=127.0.0.1;userid=root;password=;database=user_db";
            string query = "SELECT username, password, login, birth_date, gender, level, status FROM usuarios_login UNION SELECT username, password, login, birth_date, gender, level, status FROM admin_login;";
            string data = GetDataFromDatabase(connectionString, query);
            dataLabel.Text = FormatAsTable(data);
        }




        private string FormatAsTable(string data)
        {
            StringBuilder formattedResult = new StringBuilder();
            string[] rows = data.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string row in rows)
            {
                string[] cells = row.Split(new[] { '\t' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string cell in cells)
                {
                    formattedResult.Append(cell.PadRight(20));
                }
                formattedResult.AppendLine();
            }
            return formattedResult.ToString();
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
                    StringBuilder result = new StringBuilder();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        result.Append(reader.GetName(i).PadRight(20)).Append("\t");
                    }
                    result.AppendLine();
                    while (reader.Read())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            result.Append(reader.GetValue(i).ToString().PadRight(20)).Append("\t");
                        }
                        result.AppendLine();
                    }
                    connection.Close();
                    return result.ToString();
                }
                catch (Exception ex)
                {
                    return $"Error: {ex.Message}";
                }
            }
        }


        private string ConvertTableToString(string[,] table)
        {
            int rows = table.GetLength(0); int columns = table.GetLength(1); StringBuilder result = new StringBuilder(); for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    result.Append(table[i, j].PadRight(15)); // Adjust padding as needed
                }
                result.AppendLine();
            }
            return result.ToString();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {

            DatabaseToExcelExporter exporter = new DatabaseToExcelExporter();
            exporter.ExportTableToExcel();
        }

        
    }

    public class DatabaseToExcelExporter
    {
        private string connectionString = "server=127.0.0.1;userid=root;password=;database=user_db";

        private DataTable GetTableData()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = @" SELECT * FROM usuarios_login UNION ALL SELECT * FROM admin_login";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    return dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error while connecting to MySQL: {ex.Message}");
                    return null;
                }
            }
        }

        public void ExportTableToExcel()
        {
            DataTable dataTable = GetTableData();
            if (dataTable != null)
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    Title = "Save an Excel File",
                    FileName = "user_data.xlsx"
                }; 
                if (saveFileDialog.ShowDialog() == DialogResult.OK) 
                {
                    string filePath = saveFileDialog.FileName;
                    ExportDataTableToExcel(dataTable, filePath);
                    MessageBox.Show("Export successful!"); 
                }
            }
        }

        private void ExportDataTableToExcel(DataTable dataTable, string filePath)
        {
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (ExcelPackage package = new ExcelPackage()) 
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("User Data"); 
                worksheet.Cells["A1"].LoadFromDataTable(dataTable, true); 
                FileInfo file = new FileInfo(filePath);
                package.SaveAs(file);
            }
        }

        }
}
