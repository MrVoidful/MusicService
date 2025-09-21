using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace Lab1
{
    public partial class Form1 : Form
    {
        private string connectionString;

        private SqlDataAdapter userAdapter;
        private SqlDataAdapter postsAdapter;

        private SqlCommandBuilder userBuilder;
        private SqlCommandBuilder postsBuilder;

        private DataSet dataSet = new DataSet();

        public Form1()
        {
            InitializeComponent();

            connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            userAdapter = new SqlDataAdapter("SELECT * FROM [User]", connectionString);
            postsAdapter = new SqlDataAdapter("SELECT * FROM [Posts]", connectionString);

            userBuilder = new SqlCommandBuilder(userAdapter);
            postsBuilder = new SqlCommandBuilder(postsAdapter);

            userAdapter.Fill(dataSet, "User");
            postsAdapter.Fill(dataSet, "Posts");

            dataGridViewUsers.DataSource = dataSet.Tables["User"];
            dataGridViewPosts.DataSource = dataSet.Tables["Posts"];
        }

        //Вкладка Музыканты

        private void buttonAddUser_Click(object sender, EventArgs e)
        {
            DataTable table = dataSet.Tables["User"];
            DataRow newRow = table.NewRow();
            newRow["Name"] = "Аноним";
            newRow["City"] = "Иваново";
            newRow["Age"] = 18;
            newRow["About"] = "";
            newRow["Contact"] = "";
            table.Rows.Add(newRow);
        }

        private void buttonDeleteUser_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridViewUsers.SelectedRows)
                    dataGridViewUsers.Rows.Remove(row);
            }
        }

        private void buttonSaveUsers_Click(object sender, EventArgs e)
        {
            try
            {
                userAdapter.Update(dataSet, "User");
                MessageBox.Show("Данные пользователей сохранены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        //Вкладка Объявления

        private void buttonAddPost_Click(object sender, EventArgs e)
        {
            DataTable table = dataSet.Tables["Posts"];
            DataRow newRow = table.NewRow();
            newRow["Title"] = "Новое объявление";
            newRow["Description"] = "";
            newRow["UserId"] = DBNull.Value;
            newRow["RequiredInstrumentId"] = DBNull.Value;
            newRow["City"] = "";
            newRow["PostType"] = "Ищу группу/Ищу музыканта";
            table.Rows.Add(newRow);
        }

        private void buttonDeletePost_Click(object sender, EventArgs e)
        {
            if (dataGridViewPosts.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridViewPosts.SelectedRows)
                    dataGridViewPosts.Rows.Remove(row);
            }
        }

        private void buttonSavePosts_Click(object sender, EventArgs e)
        {
            try
            {
                postsAdapter.Update(dataSet, "Posts");
                MessageBox.Show("Данные объявлений сохранены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        //Вкладка Выборка SQL(подключенный способ)

        private void Form1_Load(object sender, EventArgs e)
        {
            if (dataSet.Tables.Contains("User"))
            {
                DataTable dtCities = dataSet.Tables["User"].DefaultView.ToTable(true, "City");
                comboBoxCity.DataSource = dtCities;
                comboBoxCity.DisplayMember = "City";
                comboBoxCity.ValueMember = "City";
            }
        }

        private void buttonGetReport1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT [Name], [City], [Age] FROM [User] WHERE [City] = @city";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@city", comboBoxCity.SelectedValue);

                    SqlDataReader reader = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    reader.Close();

                    dataGridViewReport1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка выборки: " + ex.Message);
                }
            }
        }

        //Вкладка Хранимая процедура(отключенный способ)

        private void buttonReportSP_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("GetUsersByAge", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MinAge", numericUpDown1.Value);
                    cmd.Parameters.AddWithValue("@MaxAge", numericUpDown2.Value);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewReport2.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка выполнения хранимой процедуры: " + ex.Message);
                }
            }
        }
    }
}
