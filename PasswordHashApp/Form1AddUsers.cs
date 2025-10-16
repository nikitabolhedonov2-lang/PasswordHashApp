using PasswordHashApp.Data;
using PasswordHashApp.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PasswordHashApp
{
    public partial class Form1AddUsers : Form
    {
        private ModelEF model = new ModelEF();

        public Form1AddUsers()
        {
            InitializeComponent();
        }

        private void StartLoad()
        {
            dataGridView1.DataSource = model.UsersHash.ToList();
            dataGridView1.Columns["ID"].Visible = false;
            dataGridView1.Columns["Password"].Visible = false;
        }

        private void Form1AddUsers_Load(object sender, EventArgs e)
        {
            StartLoad();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (loginTextBox1.Text == "" || passwordTextBox1.Text == "" || firstNameTextBox1.Text == "")
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            UsersHash usersHash = new UsersHash();
            usersHash.Login = loginTextBox1.Text;
            usersHash.Password = SHA256Builder.ConvertToHash(passwordTextBox.Text);
            usersHash.FirstName = firstNameTextBox1.Text;

            try
            {
                model.UsersHash.Add(usersHash);
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            finally
            {
                StartLoad();
                loginTextBox1.Text = "";
                passwordTextBox1.Text = "";
                firstNameTextBox1.Text = "";
                MessageBox.Show("Данные добавлены");
            }
        }

        private void buttonAuthorization_Click(object sender, EventArgs e)
        {
            Form2Authorization form2 = new Form2Authorization();
            form2.ShowDialog();
        }
    }
}