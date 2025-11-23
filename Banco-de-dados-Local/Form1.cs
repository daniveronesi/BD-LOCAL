using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BancoDeDadosLocal
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\MeuBancoDeDados.mdf;Integrated Security=True;Connect Timeout=30;";
        private DataTable table = new DataTable();

        public Form1()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Nome, Quantidade FROM Produtos", conn))
                    {
                        table.Clear();
                        da.Fill(table);
                        dataGridView1.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados: " + ex.Message);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            if (!int.TryParse(txtQuantidade.Text.Trim(), out int qtd))
            {
                MessageBox.Show("Quantidade inválida");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO Produtos (Nome, Quantidade) VALUES (@n, @q)", conn))
                    {
                        cmd.Parameters.AddWithValue("@n", nome);
                        cmd.Parameters.AddWithValue("@q", qtd);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                txtNome.Clear(); txtQuantidade.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao inserir: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            var id = dataGridView1.CurrentRow.Cells["Id"].Value;
            string nome = txtNome.Text.Trim();
            if (!int.TryParse(txtQuantidade.Text.Trim(), out int qtd))
            {
                MessageBox.Show("Quantidade inválida");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE Produtos SET Nome=@n, Quantidade=@q WHERE Id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@n", nome);
                        cmd.Parameters.AddWithValue("@q", qtd);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            var id = dataGridView1.CurrentRow.Cells["Id"].Value;

            if (MessageBox.Show("Confirmar exclusão?", "Excluir", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Produtos WHERE Id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir: " + ex.Message);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            txtNome.Text = dataGridView1.CurrentRow.Cells["Nome"].Value?.ToString();
            txtQuantidade.Text = dataGridView1.CurrentRow.Cells["Quantidade"].Value?.ToString();
        }
    }
}
