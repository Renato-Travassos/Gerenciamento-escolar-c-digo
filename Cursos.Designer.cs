namespace projeto_form
{
    partial class Cursos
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            tabela_cursos = new DataGridView();
            Nome = new TextBox();
            label1 = new Label();
            label2 = new Label();
            Id_curso = new TextBox();
            Adicionar = new Button();
            Editar = new Button();
            Sair = new Button();
            Deletar = new Button();
            label3 = new Label();
            Atualizar = new Button();
            Busca = new TextBox();
            Pesquisa = new Button();
            Impressao_ = new Button();
            ((System.ComponentModel.ISupportInitialize)tabela_cursos).BeginInit();
            SuspendLayout();
            // 
            // tabela_cursos
            // 
            tabela_cursos.AllowUserToAddRows = false;
            tabela_cursos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            tabela_cursos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tabela_cursos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tabela_cursos.DefaultCellStyle = dataGridViewCellStyle2;
            tabela_cursos.Location = new Point(425, 42);
            tabela_cursos.MultiSelect = false;
            tabela_cursos.Name = "tabela_cursos";
            tabela_cursos.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            tabela_cursos.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            tabela_cursos.RowHeadersVisible = false;
            tabela_cursos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela_cursos.Size = new Size(593, 332);
            tabela_cursos.TabIndex = 0;
            tabela_cursos.SelectionChanged += tabela_cursos_SelectionChanged;
            // 
            // Nome
            // 
            Nome.Font = new Font("Yu Gothic", 15.75F);
            Nome.Location = new Point(27, 88);
            Nome.Name = "Nome";
            Nome.Size = new Size(287, 41);
            Nome.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(27, 9);
            label1.Name = "label1";
            label1.Size = new Size(55, 21);
            label1.TabIndex = 2;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(27, 185);
            label2.Name = "label2";
            label2.Size = new Size(69, 21);
            label2.TabIndex = 3;
            label2.Text = "Id curso";
            // 
            // Id_curso
            // 
            Id_curso.Font = new Font("Yu Gothic", 15.75F);
            Id_curso.Location = new Point(27, 254);
            Id_curso.Name = "Id_curso";
            Id_curso.Size = new Size(287, 41);
            Id_curso.TabIndex = 4;
            // 
            // Adicionar
            // 
            Adicionar.BackColor = Color.FromArgb(12, 124, 89);
            Adicionar.FlatStyle = FlatStyle.Flat;
            Adicionar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Adicionar.Location = new Point(551, 417);
            Adicionar.Name = "Adicionar";
            Adicionar.Size = new Size(106, 43);
            Adicionar.TabIndex = 5;
            Adicionar.Text = "Adicionar";
            Adicionar.UseVisualStyleBackColor = false;
            Adicionar.Click += Adicionar_Click;
            // 
            // Editar
            // 
            Editar.BackColor = Color.FromArgb(245, 184, 46);
            Editar.FlatStyle = FlatStyle.Flat;
            Editar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Editar.Location = new Point(686, 417);
            Editar.Name = "Editar";
            Editar.Size = new Size(106, 43);
            Editar.TabIndex = 6;
            Editar.Text = "Editar";
            Editar.UseVisualStyleBackColor = false;
            Editar.Click += Editar_Click;
            // 
            // Sair
            // 
            Sair.BackColor = Color.White;
            Sair.FlatStyle = FlatStyle.Flat;
            Sair.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Sair.Location = new Point(928, 417);
            Sair.Name = "Sair";
            Sair.Size = new Size(106, 43);
            Sair.TabIndex = 8;
            Sair.Text = "Sair";
            Sair.UseVisualStyleBackColor = false;
            Sair.Click += Sair_Click;
            // 
            // Deletar
            // 
            Deletar.BackColor = Color.FromArgb(219, 50, 77);
            Deletar.FlatStyle = FlatStyle.Flat;
            Deletar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Deletar.Location = new Point(807, 417);
            Deletar.Name = "Deletar";
            Deletar.Size = new Size(106, 43);
            Deletar.TabIndex = 7;
            Deletar.Text = "Deletar";
            Deletar.UseVisualStyleBackColor = false;
            Deletar.Click += Deletar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(27, 348);
            label3.Name = "label3";
            label3.Size = new Size(78, 21);
            label3.TabIndex = 9;
            label3.Text = "Pesquisar";
            // 
            // Atualizar
            // 
            Atualizar.BackColor = Color.FromArgb(253, 255, 252);
            Atualizar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Atualizar.Location = new Point(246, 487);
            Atualizar.Name = "Atualizar";
            Atualizar.Size = new Size(106, 43);
            Atualizar.TabIndex = 10;
            Atualizar.Text = "Resetar";
            Atualizar.UseVisualStyleBackColor = false;
            Atualizar.Click += Atualizar_Click;
            // 
            // Busca
            // 
            Busca.Font = new Font("Yu Gothic", 15.75F);
            Busca.Location = new Point(27, 414);
            Busca.Name = "Busca";
            Busca.Size = new Size(287, 41);
            Busca.TabIndex = 11;
            // 
            // Pesquisa
            // 
            Pesquisa.BackColor = Color.FromArgb(23, 126, 137);
            Pesquisa.FlatStyle = FlatStyle.Flat;
            Pesquisa.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Pesquisa.Location = new Point(104, 487);
            Pesquisa.Name = "Pesquisa";
            Pesquisa.Size = new Size(106, 43);
            Pesquisa.TabIndex = 12;
            Pesquisa.Text = "Pesquisar";
            Pesquisa.UseVisualStyleBackColor = false;
            Pesquisa.Click += Pesquisa_Click;
            // 
            // Impressao_
            // 
            Impressao_.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Impressao_.Location = new Point(404, 414);
            Impressao_.Name = "Impressao_";
            Impressao_.Size = new Size(96, 46);
            Impressao_.TabIndex = 0;
            Impressao_.Text = "Impressão";
            Impressao_.Click += Impressao__Click;
            // 
            // Cursos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            BackColor = Color.FromArgb(59, 178, 115);
            ClientSize = new Size(1046, 555);
            Controls.Add(Impressao_);
            Controls.Add(Pesquisa);
            Controls.Add(Busca);
            Controls.Add(Atualizar);
            Controls.Add(label3);
            Controls.Add(Sair);
            Controls.Add(Deletar);
            Controls.Add(Editar);
            Controls.Add(Adicionar);
            Controls.Add(Id_curso);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Nome);
            Controls.Add(tabela_cursos);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximumSize = new Size(1062, 594);
            Name = "Cursos";
            Text = "Cursos";
            Load += Cursos_Load;
            ((System.ComponentModel.ISupportInitialize)tabela_cursos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox Nome;
        private Label label1;
        private Label label2;
        private TextBox Id_curso;
        private Button Adicionar;
        private Button Editar;
        private Button Sair;
        private Button Deletar;
        private Label label3;
        private Button Atualizar;
        private TextBox Busca;
        private Button Pesquisa;
        public DataGridView tabela_cursos;
        private Button Impressao_;
    }
}