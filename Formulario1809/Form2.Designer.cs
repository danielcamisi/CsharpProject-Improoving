namespace Formulario1809
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            TxTEmail = new TextBox();
            TxtPword = new TextBox();
            btn_login = new Button();
            label1 = new Label();
            label2 = new Label();
            Entrar = new Label();
            btn_redirect = new Button();
            SuspendLayout();
            // 
            // TxTEmail
            // 
            TxTEmail.Location = new Point(300, 160);
            TxTEmail.Name = "TxTEmail";
            TxTEmail.Size = new Size(198, 23);
            TxTEmail.TabIndex = 0;
            // 
            // TxtPword
            // 
            TxtPword.Location = new Point(300, 253);
            TxtPword.Name = "TxtPword";
            TxtPword.Size = new Size(198, 23);
            TxtPword.TabIndex = 1;
            // 
            // btn_login
            // 
            btn_login.Location = new Point(355, 315);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(75, 23);
            btn_login.TabIndex = 2;
            btn_login.Text = "Entrar";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(300, 127);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 3;
            label1.Text = "Email";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(300, 218);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 4;
            label2.Text = "Senha";
            // 
            // Entrar
            // 
            Entrar.AutoSize = true;
            Entrar.BackColor = Color.Transparent;
            Entrar.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Entrar.ForeColor = SystemColors.Control;
            Entrar.Location = new Point(344, 53);
            Entrar.Name = "Entrar";
            Entrar.Size = new Size(111, 45);
            Entrar.TabIndex = 5;
            Entrar.Text = "Entrar";
            // 
            // btn_redirect
            // 
            btn_redirect.Location = new Point(60, 390);
            btn_redirect.Name = "btn_redirect";
            btn_redirect.Size = new Size(162, 23);
            btn_redirect.TabIndex = 6;
            btn_redirect.Text = "Não possuo uma conta";
            btn_redirect.UseVisualStyleBackColor = true;
            btn_redirect.Click += btn_redirect_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_redirect);
            Controls.Add(Entrar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_login);
            Controls.Add(TxtPword);
            Controls.Add(TxTEmail);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            FormClosing += Form2_FormClosing;
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TxTEmail;
        private TextBox TxtPword;
        private Button btn_login;
        private Label label1;
        private Label label2;
        private Label Entrar;
        private Button btn_redirect;
    }
}