using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Formulario1809
{
    public partial class Form3 : Form
    {

        string dbPathThird = @"C:\Users\daniel.csilva66\Desktop\ImproovingCSharpKnowledge\Contatos.db";

        string connectinStringthird;
        public Form3()
        {
            InitializeComponent();

            connectinStringthird = $"Data Source={dbPathThird};Version=3;";
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            dbConnectingTo();
        }
        private void dbConnectingTo()
        {
            try
            {
                using (var connect = new SQLiteConnection(connectinStringthird))
                {
                    connect.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro, Tudo errado!: {ex.Message}");
            }

        }

        private void btn_register_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                MessageBox.Show("O campo Nome de Usuário é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(TxtUserEmail.Text))
            {
                MessageBox.Show("O campo Email é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtUserEmail.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(TxtUserPword.Text))
            {
                MessageBox.Show("O campo SENHA é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtUserPword.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(TxtUserConfirm.Text))
            {
                MessageBox.Show("O campo CONFIRME SUA SENHA é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtUserConfirm.Focus();
                return;
            }

            emailValidating();

            if (TxtUserPword.Text != TxtUserConfirm.Text)
            {
                MessageBox.Show("Erro a senha");
                return;
            }
            try
            {
                using (var connecting = new SQLiteConnection(connectinStringthird))
                {
                    connecting.Open();

                    string sqlRegister = @"INSERT INTO users 
                                            (nUser ,uEmail, Pword) 
                                            VALUES 
                                            (@UserName, @UserEmail, @Pword);
                            ";
                    using (var cmd = new SQLiteCommand(sqlRegister, connecting))
                    {
                        cmd.Parameters.AddWithValue("@UserName", txtUserName.Text);
                        cmd.Parameters.AddWithValue("@UserEmail", TxtUserEmail.Text);
                        cmd.Parameters.AddWithValue("@Pword", TxtUserPword.Text);

                        cmd.ExecuteNonQuery();

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao se registrar: {ex.Message}");
            }
        }
        private void emailValidating()
        {
            {
                using (var connecting = new SQLiteConnection(connectinStringthird))
                {
                    connecting.Open();
                    string sqlValidating = @"SELECT * FROM users WHERE uEmail ==  @UserEmail";

                    using (var cmd = new SQLiteCommand(sqlValidating, connecting))
                    {

                        cmd.Parameters.AddWithValue("@UserEmail", TxtUserEmail.Text);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                MessageBox.Show("Email ja existente");
                                return;
                            }
                            else
                            {
                                MessageBox.Show("Conta criada com sucesso");
                                Form2 frm2 = new Form2();
                                frm2.Show();
                                this.Close();
                            }
                        }

                    }
                }
            }
        }
        private void Form3_FormClosing(object sender, FormClosingEventArgs e)
        {

            Application.Exit();

        }

        private void btn_redirectLogin_Click(object sender, EventArgs e)
        {
            Form2 frm2 = new Form2();
            frm2.Show();
            this.Hide();
        }
    }
}


