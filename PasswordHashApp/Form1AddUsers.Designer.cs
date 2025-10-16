namespace PasswordHashApp
{
    partial class Form1AddUsers
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.loginTextBox1 = new System.Windows.Forms.TextBox();
            this.passwordTextBox1 = new System.Windows.Forms.TextBox();
            this.firstNameTextBox1 = new System.Windows.Forms.TextBox();
            this.buttonAdd_Click1 = new System.Windows.Forms.Button();
            this.buttonAuthorization_Click1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(415, 48);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(240, 150);
            this.dataGridView2.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(48, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(48, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "label2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(48, 108);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "label3";
            // 
            // loginTextBox1
            // 
            this.loginTextBox1.Location = new System.Drawing.Point(170, 48);
            this.loginTextBox1.Name = "loginTextBox1";
            this.loginTextBox1.Size = new System.Drawing.Size(100, 20);
            this.loginTextBox1.TabIndex = 4;
            // 
            // passwordTextBox1
            // 
            this.passwordTextBox1.Location = new System.Drawing.Point(170, 78);
            this.passwordTextBox1.Name = "passwordTextBox1";
            this.passwordTextBox1.PasswordChar = '*';
            this.passwordTextBox1.Size = new System.Drawing.Size(100, 20);
            this.passwordTextBox1.TabIndex = 5;
            // 
            // firstNameTextBox1
            // 
            this.firstNameTextBox1.Location = new System.Drawing.Point(170, 108);
            this.firstNameTextBox1.Name = "firstNameTextBox1";
            this.firstNameTextBox1.Size = new System.Drawing.Size(100, 20);
            this.firstNameTextBox1.TabIndex = 6;
            // 
            // buttonAdd_Click1
            // 
            this.buttonAdd_Click1.Location = new System.Drawing.Point(51, 211);
            this.buttonAdd_Click1.Name = "buttonAdd_Click1";
            this.buttonAdd_Click1.Size = new System.Drawing.Size(75, 23);
            this.buttonAdd_Click1.TabIndex = 7;
            this.buttonAdd_Click1.Text = "Добавить";
            this.buttonAdd_Click1.UseVisualStyleBackColor = true;
            // 
            // buttonAuthorization_Click1
            // 
            this.buttonAuthorization_Click1.Location = new System.Drawing.Point(170, 211);
            this.buttonAuthorization_Click1.Name = "buttonAuthorization_Click1";
            this.buttonAuthorization_Click1.Size = new System.Drawing.Size(75, 23);
            this.buttonAuthorization_Click1.TabIndex = 8;
            this.buttonAuthorization_Click1.Text = "Авторизация";
            this.buttonAuthorization_Click1.UseVisualStyleBackColor = true;
            // 
            // Form1AddUsers
            // 
            this.ClientSize = new System.Drawing.Size(667, 467);
            this.Controls.Add(this.buttonAuthorization_Click1);
            this.Controls.Add(this.buttonAdd_Click1);
            this.Controls.Add(this.firstNameTextBox1);
            this.Controls.Add(this.passwordTextBox1);
            this.Controls.Add(this.loginTextBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView2);
            //this.Name = "Form1AddUsers";
            //this.Load += new System.EventHandler(this.Form1AddUsers_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label login;
        private System.Windows.Forms.Label Password;
        private System.Windows.Forms.Label firstName;
        private System.Windows.Forms.TextBox loginTextBox;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.TextBox firstNameTextBox;
        //private System.Windows.Forms.Button buttonAdd_Click;
        //private System.Windows.Forms.Button buttonAuthorization_Click;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox loginTextBox1;
        private System.Windows.Forms.TextBox passwordTextBox1;
        private System.Windows.Forms.TextBox firstNameTextBox1;
        private System.Windows.Forms.Button buttonAdd_Click1;
        private System.Windows.Forms.Button buttonAuthorization_Click1;
    }
}

