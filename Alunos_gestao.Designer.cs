namespace projeto_form
{
    partial class tabela_alunos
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
            Turno_aula = new TextBox();
            label3 = new Label();
            Classe = new TextBox();
            label2 = new Label();
            label1 = new Label();
            Nome = new TextBox();
            label6 = new Label();
            Dependencia = new TextBox();
            tabela_alunos_ = new DataGridView();
            label7 = new Label();
            Sair = new Button();
            Deletar = new Button();
            Editar = new Button();
            Adicionar = new Button();
            label8 = new Label();
            Buscar = new Button();
            Turno_filtro = new ComboBox();
            label9 = new Label();
            Pesquisa_aluno = new MaskedTextBox();
            Detalhes = new Button();
            Classe_filtro = new ComboBox();
            N_chamada = new TextBox();
            label11 = new Label();
            Deletar_alunos = new Button();
            Confirmar_delete_alunos = new Button();
            Cancelar_delete = new Button();
            Resetar = new Button();
            label4 = new Label();
            Impressao_ = new Button();
            pb_foto = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)tabela_alunos_).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pb_foto).BeginInit();
            SuspendLayout();
            // 
            // Turno_aula
            // 
            Turno_aula.BackColor = SystemColors.ButtonHighlight;
            Turno_aula.Enabled = false;
            Turno_aula.Font = new Font("Yu Gothic", 15.75F);
            Turno_aula.Location = new Point(12, 428);
            Turno_aula.Name = "Turno_aula";
            Turno_aula.ReadOnly = true;
            Turno_aula.Size = new Size(428, 41);
            Turno_aula.TabIndex = 51;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(12, 385);
            label3.Name = "label3";
            label3.Size = new Size(52, 21);
            label3.TabIndex = 50;
            label3.Text = "Turno";
            // 
            // Classe
            // 
            Classe.BackColor = SystemColors.ButtonHighlight;
            Classe.Enabled = false;
            Classe.Font = new Font("Yu Gothic", 15.75F);
            Classe.Location = new Point(12, 320);
            Classe.Name = "Classe";
            Classe.ReadOnly = true;
            Classe.Size = new Size(428, 41);
            Classe.TabIndex = 47;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(12, 277);
            label2.Name = "label2";
            label2.Size = new Size(55, 21);
            label2.TabIndex = 46;
            label2.Text = "Classe";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(12, 167);
            label1.Name = "label1";
            label1.Size = new Size(55, 21);
            label1.TabIndex = 45;
            label1.Text = "Nome";
            // 
            // Nome
            // 
            Nome.BackColor = SystemColors.ButtonHighlight;
            Nome.Enabled = false;
            Nome.Font = new Font("Yu Gothic", 15.75F);
            Nome.Location = new Point(12, 217);
            Nome.Name = "Nome";
            Nome.ReadOnly = true;
            Nome.Size = new Size(428, 41);
            Nome.TabIndex = 44;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label6.Location = new Point(270, 491);
            label6.Name = "label6";
            label6.Size = new Size(106, 21);
            label6.TabIndex = 53;
            label6.Text = "Dependencia";
            // 
            // Dependencia
            // 
            Dependencia.BackColor = SystemColors.ButtonHighlight;
            Dependencia.Enabled = false;
            Dependencia.Font = new Font("Yu Gothic", 15.75F);
            Dependencia.Location = new Point(270, 537);
            Dependencia.Name = "Dependencia";
            Dependencia.ReadOnly = true;
            Dependencia.Size = new Size(139, 41);
            Dependencia.TabIndex = 52;
            // 
            // tabela_alunos_
            // 
            tabela_alunos_.AllowUserToAddRows = false;
            tabela_alunos_.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabela_alunos_.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            tabela_alunos_.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tabela_alunos_.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tabela_alunos_.DefaultCellStyle = dataGridViewCellStyle2;
            tabela_alunos_.Location = new Point(476, 43);
            tabela_alunos_.MultiSelect = false;
            tabela_alunos_.Name = "tabela_alunos_";
            tabela_alunos_.RowHeadersVisible = false;
            tabela_alunos_.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela_alunos_.Size = new Size(1185, 523);
            tabela_alunos_.TabIndex = 60;
            tabela_alunos_.SelectionChanged += tabela_alunos__SelectionChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label7.Location = new Point(995, 9);
            label7.Name = "label7";
            label7.Size = new Size(94, 21);
            label7.TabIndex = 61;
            label7.Text = "Lista alunos";
            // 
            // Sair
            // 
            Sair.BackColor = Color.White;
            Sair.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Sair.Location = new Point(1545, 586);
            Sair.Name = "Sair";
            Sair.Size = new Size(106, 43);
            Sair.TabIndex = 65;
            Sair.Text = "Sair";
            Sair.UseVisualStyleBackColor = false;
            Sair.Click += Sair_Click;
            // 
            // Deletar
            // 
            Deletar.BackColor = Color.FromArgb(219, 50, 77);
            Deletar.FlatStyle = FlatStyle.Flat;
            Deletar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Deletar.Location = new Point(1424, 586);
            Deletar.Name = "Deletar";
            Deletar.Size = new Size(106, 43);
            Deletar.TabIndex = 64;
            Deletar.Text = "Deletar";
            Deletar.UseVisualStyleBackColor = false;
            Deletar.Click += Deletar_Click;
            // 
            // Editar
            // 
            Editar.BackColor = Color.FromArgb(245, 184, 46);
            Editar.FlatStyle = FlatStyle.Flat;
            Editar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Editar.Location = new Point(1303, 586);
            Editar.Name = "Editar";
            Editar.Size = new Size(106, 43);
            Editar.TabIndex = 63;
            Editar.Text = "Editar";
            Editar.UseVisualStyleBackColor = false;
            Editar.Click += Editar_Click;
            // 
            // Adicionar
            // 
            Adicionar.BackColor = Color.FromArgb(12, 124, 89);
            Adicionar.FlatStyle = FlatStyle.Flat;
            Adicionar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Adicionar.Location = new Point(1168, 586);
            Adicionar.Name = "Adicionar";
            Adicionar.Size = new Size(106, 43);
            Adicionar.TabIndex = 62;
            Adicionar.Text = "Adicionar";
            Adicionar.UseVisualStyleBackColor = false;
            Adicionar.Click += Adicionar_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label8.Location = new Point(169, 665);
            label8.Name = "label8";
            label8.Size = new Size(72, 21);
            label8.TabIndex = 67;
            label8.Text = "Pesquisa";
            // 
            // Buscar
            // 
            Buscar.BackColor = Color.FromArgb(23, 126, 137);
            Buscar.FlatStyle = FlatStyle.Flat;
            Buscar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Buscar.Location = new Point(169, 793);
            Buscar.Name = "Buscar";
            Buscar.Size = new Size(106, 43);
            Buscar.TabIndex = 68;
            Buscar.Text = "Buscar";
            Buscar.UseVisualStyleBackColor = false;
            Buscar.Click += Buscar_Click;
            // 
            // Turno_filtro
            // 
            Turno_filtro.Font = new Font("Microsoft Tai Le", 15.75F, FontStyle.Bold);
            Turno_filtro.FormattingEnabled = true;
            Turno_filtro.Location = new Point(484, 710);
            Turno_filtro.Name = "Turno_filtro";
            Turno_filtro.Size = new Size(227, 35);
            Turno_filtro.TabIndex = 70;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Tai Le", 15.75F, FontStyle.Bold);
            label9.Location = new Point(484, 659);
            label9.Name = "label9";
            label9.Size = new Size(71, 27);
            label9.TabIndex = 71;
            label9.Text = "Turno";
            // 
            // Pesquisa_aluno
            // 
            Pesquisa_aluno.Font = new Font("Yu Gothic", 15.75F);
            Pesquisa_aluno.Location = new Point(7, 716);
            Pesquisa_aluno.Mask = ">LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL";
            Pesquisa_aluno.Name = "Pesquisa_aluno";
            Pesquisa_aluno.Size = new Size(428, 41);
            Pesquisa_aluno.TabIndex = 72;
            // 
            // Detalhes
            // 
            Detalhes.BackColor = Color.FromArgb(34, 116, 165);
            Detalhes.FlatStyle = FlatStyle.Flat;
            Detalhes.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Detalhes.Location = new Point(1019, 586);
            Detalhes.Name = "Detalhes";
            Detalhes.Size = new Size(106, 43);
            Detalhes.TabIndex = 73;
            Detalhes.Text = "Detalhes";
            Detalhes.UseVisualStyleBackColor = false;
            Detalhes.Click += Detalhes_Click;
            // 
            // Classe_filtro
            // 
            Classe_filtro.Font = new Font("Microsoft Tai Le", 15.75F, FontStyle.Bold);
            Classe_filtro.FormattingEnabled = true;
            Classe_filtro.Location = new Point(767, 710);
            Classe_filtro.Name = "Classe_filtro";
            Classe_filtro.Size = new Size(227, 35);
            Classe_filtro.TabIndex = 74;
            // 
            // N_chamada
            // 
            N_chamada.BackColor = SystemColors.ButtonHighlight;
            N_chamada.Enabled = false;
            N_chamada.Font = new Font("Yu Gothic", 15.75F);
            N_chamada.Location = new Point(14, 535);
            N_chamada.Name = "N_chamada";
            N_chamada.ReadOnly = true;
            N_chamada.Size = new Size(139, 41);
            N_chamada.TabIndex = 77;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label11.Location = new Point(14, 491);
            label11.Name = "label11";
            label11.Size = new Size(139, 21);
            label11.TabIndex = 76;
            label11.Text = "Número chamada";
            // 
            // Deletar_alunos
            // 
            Deletar_alunos.BackColor = Color.FromArgb(219, 50, 77);
            Deletar_alunos.FlatStyle = FlatStyle.Flat;
            Deletar_alunos.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Deletar_alunos.Location = new Point(1395, 696);
            Deletar_alunos.Name = "Deletar_alunos";
            Deletar_alunos.Size = new Size(178, 43);
            Deletar_alunos.TabIndex = 82;
            Deletar_alunos.Text = "Deletar vários";
            Deletar_alunos.UseVisualStyleBackColor = false;
            Deletar_alunos.Click += Deletar_alunos_Click;
            // 
            // Confirmar_delete_alunos
            // 
            Confirmar_delete_alunos.BackColor = Color.FromArgb(12, 124, 89);
            Confirmar_delete_alunos.FlatStyle = FlatStyle.Flat;
            Confirmar_delete_alunos.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Confirmar_delete_alunos.Location = new Point(1225, 696);
            Confirmar_delete_alunos.Name = "Confirmar_delete_alunos";
            Confirmar_delete_alunos.Size = new Size(106, 43);
            Confirmar_delete_alunos.TabIndex = 83;
            Confirmar_delete_alunos.Text = "Confirmar";
            Confirmar_delete_alunos.UseVisualStyleBackColor = false;
            Confirmar_delete_alunos.Visible = false;
            Confirmar_delete_alunos.Click += Confirmar_delete_alunos_Click;
            // 
            // Cancelar_delete
            // 
            Cancelar_delete.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Cancelar_delete.Location = new Point(1071, 696);
            Cancelar_delete.Name = "Cancelar_delete";
            Cancelar_delete.Size = new Size(106, 43);
            Cancelar_delete.TabIndex = 84;
            Cancelar_delete.Text = "Cancelar";
            Cancelar_delete.UseVisualStyleBackColor = true;
            Cancelar_delete.Visible = false;
            Cancelar_delete.Click += Cancelar_delete_Click;
            // 
            // Resetar
            // 
            Resetar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Resetar.Location = new Point(329, 793);
            Resetar.Name = "Resetar";
            Resetar.Size = new Size(106, 43);
            Resetar.TabIndex = 85;
            Resetar.Text = "Resetar";
            Resetar.UseVisualStyleBackColor = true;
            Resetar.Click += Resetar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Tai Le", 15.75F, FontStyle.Bold);
            label4.Location = new Point(767, 650);
            label4.Name = "label4";
            label4.Size = new Size(71, 27);
            label4.TabIndex = 87;
            label4.Text = "Classe";
            // 
            // Impressao_
            // 
            Impressao_.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Impressao_.Location = new Point(869, 586);
            Impressao_.Name = "Impressao_";
            Impressao_.Size = new Size(96, 46);
            Impressao_.TabIndex = 88;
            Impressao_.Text = "Impressão";
            Impressao_.Click += Impressao__Click;
            // 
            // pb_foto
            // 
            pb_foto.BorderStyle = BorderStyle.FixedSingle;
            pb_foto.ErrorImage = Properties.Resources.aluno_foto_default;
            pb_foto.Location = new Point(258, 9);
            pb_foto.Name = "pb_foto";
            pb_foto.Size = new Size(165, 191);
            pb_foto.SizeMode = PictureBoxSizeMode.StretchImage;
            pb_foto.TabIndex = 92;
            pb_foto.TabStop = false;
            // 
            // tabela_alunos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(59, 178, 115);
            ClientSize = new Size(1673, 843);
            Controls.Add(pb_foto);
            Controls.Add(Impressao_);
            Controls.Add(label4);
            Controls.Add(Resetar);
            Controls.Add(Cancelar_delete);
            Controls.Add(Confirmar_delete_alunos);
            Controls.Add(Deletar_alunos);
            Controls.Add(N_chamada);
            Controls.Add(label11);
            Controls.Add(Classe_filtro);
            Controls.Add(Detalhes);
            Controls.Add(Pesquisa_aluno);
            Controls.Add(label9);
            Controls.Add(Turno_filtro);
            Controls.Add(Buscar);
            Controls.Add(label8);
            Controls.Add(Sair);
            Controls.Add(Deletar);
            Controls.Add(Editar);
            Controls.Add(Adicionar);
            Controls.Add(label7);
            Controls.Add(tabela_alunos_);
            Controls.Add(label6);
            Controls.Add(Dependencia);
            Controls.Add(Turno_aula);
            Controls.Add(label3);
            Controls.Add(Classe);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Nome);
            MaximumSize = new Size(1689, 882);
            Name = "tabela_alunos";
            Text = "Alunos";
            Load += Alunos_gestao_Load;
            ((System.ComponentModel.ISupportInitialize)tabela_alunos_).EndInit();
            ((System.ComponentModel.ISupportInitialize)pb_foto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Turno_aula;
        private Label label3;
        private TextBox Classe;
        private Label label2;
        private Label label1;
        private TextBox Nome;
        private Label label6;
        private TextBox Dependencia;
        public DataGridView tabela_alunos_;
        private Label label7;
        private Button Sair;
        private Button Deletar;
        private Button Editar;
        private Button Adicionar;
        private Label label8;
        private Button Buscar;
        private ComboBox Turno_filtro;
        private Label label9;
        private MaskedTextBox Pesquisa_aluno;
        private Button Detalhes;
        private ComboBox Classe_filtro;
        private TextBox N_chamada;
        private Label label11;
        private Button Deletar_alunos;
        private Button Confirmar_delete_alunos;
        private Button Cancelar_delete;
        private Button Resetar;
        private Label label4;
        private Button Impressao_;
        private PictureBox pb_foto;
    }
}