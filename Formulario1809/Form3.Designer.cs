namespace Formulario1809
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtUserName = new TextBox();
            TxtUserEmail = new TextBox();
            TxtUserPword = new TextBox();
            TxtUserConfirm = new TextBox();
            btn_register = new Button();
            btn_redirectLogin = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(-211, -17);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(327, 23);
            label2.Name = "label2";
            label2.Size = new Size(153, 45);
            label2.TabIndex = 1;
            label2.Text = "Cadastro";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(292, 87);
            label3.Name = "label3";
            label3.Size = new Size(100, 15);
            label3.TabIndex = 2;
            label3.Text = "Nome do Usuário";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(292, 173);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 3;
            label4.Text = "E-mail";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.Transparent;
            label5.Location = new Point(292, 248);
            label5.Name = "label5";
            label5.Size = new Size(39, 15);
            label5.TabIndex = 4;
            label5.Text = "Senha";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.Transparent;
            label6.Location = new Point(292, 316);
            label6.Name = "label6";
            label6.Size = new Size(113, 15);
            label6.TabIndex = 5;
            label6.Text = "Confirme sua Senha";
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(292, 120);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(218, 23);
            txtUserName.TabIndex = 6;
            // 
            // TxtUserEmail
            // 
            TxtUserEmail.Location = new Point(292, 206);
            TxtUserEmail.Name = "TxtUserEmail";
            TxtUserEmail.Size = new Size(218, 23);
            TxtUserEmail.TabIndex = 7;
            // 
            // TxtUserPword
            // 
            TxtUserPword.Location = new Point(292, 276);
            TxtUserPword.Name = "TxtUserPword";
            TxtUserPword.Size = new Size(218, 23);
            TxtUserPword.TabIndex = 8;
            // 
            // TxtUserConfirm
            // 
            TxtUserConfirm.Location = new Point(292, 346);
            TxtUserConfirm.Name = "TxtUserConfirm";
            TxtUserConfirm.Size = new Size(218, 23);
            TxtUserConfirm.TabIndex = 9;
            // 
            // btn_register
            // 
            btn_register.Location = new Point(359, 383);
            btn_register.Name = "btn_register";
            btn_register.Size = new Size(75, 23);
            btn_register.TabIndex = 10;
            btn_register.Text = "Cadastrar";
            btn_register.UseVisualStyleBackColor = true;
            btn_register.Click += btn_register_Click;
            // 
            // btn_redirectLogin
            // 
            btn_redirectLogin.BackColor = Color.Transparent;
            btn_redirectLogin.Location = new Point(624, 383);
            btn_redirectLogin.Name = "btn_redirectLogin";
            btn_redirectLogin.Size = new Size(144, 23);
            btn_redirectLogin.TabIndex = 11;
            btn_redirectLogin.Text = "Já possuo uma conta";
            btn_redirectLogin.UseVisualStyleBackColor = false;
            btn_redirectLogin.Click += btn_redirectLogin_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_redirectLogin);
            Controls.Add(btn_register);
            Controls.Add(TxtUserConfirm);
            Controls.Add(TxtUserPword);
            Controls.Add(TxtUserEmail);
            Controls.Add(txtUserName);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form3";
            FormClosing += Form3_FormClosing;
            Load += Form3_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtUserName;
        private TextBox TxtUserEmail;
        private TextBox TxtUserPword;
        private TextBox TxtUserConfirm;
        private Button btn_register;
        private Button btn_redirectLogin;
    }
}