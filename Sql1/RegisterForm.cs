using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sql1
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            this.PasswordField.AutoSize = false;
            this.PasswordField.Size = new Size(this.PasswordField.Size.Width,51);

            Username.Text = "Введите Username"; 
            Username.ForeColor = Color.Gray;

            MailField.Text = "Введите вашу почту";
            MailField.ForeColor = Color.Gray;

            PasswordField.Text = "Введите ваш пароль";
            PasswordField.ForeColor = Color.Gray;

        }

        private void Username_Enter(object sender, EventArgs e)
        {
            if (Username.Text == "Введите Username")
            {


                Username.Text = "";
                Username.ForeColor = Color.Black;
            }
        }

        private void Username_Leave(object sender, EventArgs e)
        {
            if (Username.Text == "")
            {
                Username.Text = "Введите Username";
                Username.ForeColor = Color.Gray;

            }
        }

        private void PasswordField_Enter(object sender, EventArgs e)
        {
            if (PasswordField.Text == "Введите ваш пароль")
            {


                PasswordField.Text = "";
                PasswordField.ForeColor = Color.Black;
            }
        }

        private void PasswordField_Leave(object sender, EventArgs e)
        {
            if (PasswordField.Text == "")
            {
                PasswordField.Text = "Введите ваш пароль";
                PasswordField.ForeColor = Color.Gray;

            }
        }
        private void MailField_Enter(object sender, EventArgs e)
        {
            if (MailField.Text == "Введите вашу почту")
            {


                MailField.Text = "";
                MailField.ForeColor = Color.Black;
            }
        }

        private void MailField_Leave(object sender, EventArgs e)
        {
            if (MailField.Text == "")
            {
                MailField.Text = "Введите вашу почту";
                MailField.ForeColor = Color.Gray;

            }
        }

        private void buttonRegistr_Click(object sender, EventArgs e)
        {
            if (Username.Text == "Введите Username")
            {
                MessageBox.Show("Введите свой username!");

                return;
            }
            if (PasswordField.Text == "Введите ваш пароль")
            {
                MessageBox.Show("Придумайте пароль!");

                return;
            }
            if (MailField.Text == "Введите вашу почту")
            {
                MessageBox.Show("Введите свою почту!");

                return;
            }
            if (isUserExist())
                return;
           
            DB db = new DB();
            MySqlCommand command = new MySqlCommand("INSERT INTO `users` (`id`, `login`, `pass`, `mail`) VALUES(NULL, @log, @pss, @ml)", db.getConnection());

            command.Parameters.Add("@log", MySqlDbType.VarChar).Value = Username.Text;
            command.Parameters.Add("@pss", MySqlDbType.VarChar).Value = PasswordField.Text;
            command.Parameters.Add("@ml", MySqlDbType.VarChar).Value = MailField.Text;

            db.openConnection();

            if (command.ExecuteNonQuery() == 1)
            {
                MessageBox.Show("Регистрация прошла успешно!");
            }
            else
                MessageBox.Show("Регистрация не прошла, проверьте данные!");



                db.closeConnection();



        }


        public Boolean isUserExist()
        {
            DB db = new DB();

            DataTable table = new DataTable();

            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `login` =@uL", db.getConnection());
            command.Parameters.Add("@uL", MySqlDbType.VarChar).Value = Username.Text;
           

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                MessageBox.Show("Такое имя уже существует");
                return true;

            }
                
            else
                return false;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Loginform loginform = new Loginform();
            loginform.Show();
        }
    }

}
