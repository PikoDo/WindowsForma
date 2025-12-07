using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Sql
{
    public partial class MainForm : Form
    {
        private DataGridView dataGridView1;
        private Button bookButton;
        private Button refreshButton;
        private Label infoLabel;
        public MainForm()
        {
            InitializeForm();
            LoadComputers();
        }

        private void InitializeForm()
        {
            // Основные настройки формы
            this.Text = "Каталог компьютеров";
            this.Size = new Size(900, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightGray; // Простой фон

            // DataGridView
            dataGridView1 = new DataGridView();
            dataGridView1.Location = new Point(20, 20);
            dataGridView1.Size = new Size(840, 300);
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            this.Controls.Add(dataGridView1);

            // Метка информации
            infoLabel = new Label();
            infoLabel.Location = new Point(20, 340);
            infoLabel.Size = new Size(600, 25);
            infoLabel.Text = "Выберите компьютер из списка";
            infoLabel.BackColor = Color.LightBlue;
            infoLabel.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(infoLabel);

            // Кнопка бронирования
            bookButton = new Button();
            bookButton.Location = new Point(20, 380);
            bookButton.Size = new Size(300, 40);
            bookButton.Text = "ЗАБРОНИРОВАТЬ ВЫБРАННЫЙ КОМПЬЮТЕР";
            bookButton.BackColor = Color.Gray;
            bookButton.ForeColor = Color.White;
            bookButton.Enabled = false;
            bookButton.Click += BookButton_Click;
            this.Controls.Add(bookButton);

            // Кнопка обновления
            refreshButton = new Button();
            refreshButton.Location = new Point(340, 380);
            refreshButton.Size = new Size(100, 40);
            refreshButton.Text = "ОБНОВИТЬ";
            refreshButton.BackColor = Color.SteelBlue;
            refreshButton.ForeColor = Color.White;
            refreshButton.Click += RefreshButton_Click;
            this.Controls.Add(refreshButton);
        }

        private void LoadComputers()
        {
            try
            {
                string connStr = "server=localhost;port=3306;username=root;password=root;database=database1";

                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "SELECT id, computer_name, status, price_per_hour, specifications FROM computers";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Очищаем перед загрузкой новых данных
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = dt;

                    // Настраиваем колонки
                    dataGridView1.Columns["id"].Visible = false;
                    dataGridView1.Columns["computer_name"].HeaderText = "Название компьютера";
                    dataGridView1.Columns["status"].HeaderText = "Статус";
                    dataGridView1.Columns["price_per_hour"].HeaderText = "Цена за час";
                    dataGridView1.Columns["specifications"].HeaderText = "Характеристики";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                string name = row.Cells["computer_name"].Value.ToString();
                string status = row.Cells["status"].Value.ToString();
                string price = row.Cells["price_per_hour"].Value.ToString();

                infoLabel.Text = $"Выбран: {name} | Цена: {price} руб/час | Статус: {status}";

                if (status == "available")
                {
                    bookButton.Enabled = true;
                    bookButton.BackColor = Color.Green;
                }
                else
                {
                    bookButton.Enabled = false;
                    bookButton.BackColor = Color.Gray;
                }
            }
        }

        private void BookButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];
                int id = Convert.ToInt32(row.Cells["id"].Value);
                string name = row.Cells["computer_name"].Value.ToString();

                BookComputer(id, name);
            }
        }

        private void BookComputer(int id, string name)
        {
            try
            {
                string connStr = "server=localhost;port=3306;username=root;password=root;database=database1";

                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "UPDATE computers SET status = 'booked' WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show($"Компьютер {name} забронирован!");
                    LoadComputers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadComputers();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(278, 252);
            this.Name = "MainForm";
            this.ResumeLayout(false);

        }
    }
}