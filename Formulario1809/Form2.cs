using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Formulario1809
{
    public partial class Form2 : Form
    {

        string dbPathSecond = @"C:\Users\daniel.csilva66\Desktop\ImproovingCSharpKnowledge\Contatos.db";

        string connectingString;
        public Form2()
        {
            InitializeComponent();

            connectingString = $"Data Source={dbPathSecond};Version=3;";
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            dbConnecting();
        }

        private void dbConnecting()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectingString))
                {
                    connection.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao conectar ao DB: {ex.Message}");
            }
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxTEmail.Text))
            {
                MessageBox.Show("O campo EMAIL é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxTEmail.Focus();
                return;
            }
            if (string.IsNullOrEmpty(TxtPword.Text))
            {
                MessageBox.Show("O campo SENHA é obrigatório.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxTEmail.Focus();
                return;
            }

            try
            {
                using (var connection = new SQLiteConnection(connectingString))
                {
                    connection.Open();

                    string sqlSelect = @"SELECT * FROM users WHERE
                                                uEmail == @Email
                                                AND
                                                Pword == @Pword
                                                ";

                    using (var cmd = new SQLiteCommand(sqlSelect, connection))
                    {
                        cmd.Parameters.AddWithValue("@Email", TxTEmail.Text);
                        cmd.Parameters.AddWithValue("Pword", TxtPword.Text);

                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Logado com sucesso");
                    Form1 frm = new Form1();
                    frm.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao efetuar o Login {ex.Message}");
            }
        }

        private void btn_redirect_Click(object sender, EventArgs e)
        {
            Form3 frm3 = new Form3();
            frm3.Show();
            this.Hide();
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
