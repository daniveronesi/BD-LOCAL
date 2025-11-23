namespace BancoDeDadosLocal
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtQuantidade;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblQtd;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) { components.Dispose(); }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.txtQuantidade = new System.Windows.Forms.TextBox();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblQtd = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            //
            // dataGridView1
            //
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom) |
                System.Windows.Forms.AnchorStyles.Left) |
                System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.Location = new System.Drawing.Point(12, 90);
            this.dataGridView1.Size = new System.Drawing.Size(560, 260);
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            //
            // txtNome
            //
            this.txtNome.Location = new System.Drawing.Point(70, 12);
            this.txtNome.Size = new System.Drawing.Size(200, 23);
            //
            // txtQuantidade
            //
            this.txtQuantidade.Location = new System.Drawing.Point(70, 42);
            this.txtQuantidade.Size = new System.Drawing.Size(100, 23);
            //
            // btnInsert
            //
            this.btnInsert.Location = new System.Drawing.Point(290, 10);
            this.btnInsert.Size = new System.Drawing.Size(90, 25);
            this.btnInsert.Text = "Inserir";
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            //
            // btnUpdate
            //
            this.btnUpdate.Location = new System.Drawing.Point(390, 10);
            this.btnUpdate.Size = new System.Drawing.Size(90, 25);
            this.btnUpdate.Text = "Atualizar";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(490, 10);
            this.btnDelete.Size = new System.Drawing.Size(90, 25);
            this.btnDelete.Text = "Excluir";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // lblNome
            //
            this.lblNome.Location = new System.Drawing.Point(12, 15);
            this.lblNome.Size = new System.Drawing.Size(50, 15);
            this.lblNome.Text = "Nome:";
            //
            // lblQtd
            //
            this.lblQtd.Location = new System.Drawing.Point(12, 45);
            this.lblQtd.Size = new System.Drawing.Size(60, 15);
            this.lblQtd.Text = "Quantidade:";
            //
            // Form1
            //
            this.ClientSize = new System.Drawing.Size(784, 361);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.txtQuantidade);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lblQtd);
            this.Text = "Banco de Dados Local";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
