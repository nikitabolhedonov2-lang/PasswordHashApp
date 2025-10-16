using PasswordHashApp.Data;
using PasswordHashApp.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PasswordHashApp
{
    public partial class Form2Authorization : Form
    {
        public Form2Authorization()
        {
            InitializeComponent();
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            if (loginTextBox.Text == "" || passwordTextBox.Text == "")
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            using (ModelEF model = new ModelEF())
            {
                try
                {
                    string passwordHash = SHA256Builder.ConvertToHash(passwordTextBox.Text);

                    var user = model.UsersHash.FirstOrDefault(u => u.Login == loginTextBox.Text && u.Password == passwordHash);

                    if (user != null)
                    {
                        MessageBox.Show($"Добро пожаловать, {user.FirstName}!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }
    }
}