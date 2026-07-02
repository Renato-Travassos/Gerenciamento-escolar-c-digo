namespace projeto_form
{
    partial class Gestao_professores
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            Pesquisa = new Button();
            label3 = new Label();
            Materia = new TextBox();
            label2 = new Label();
            label1 = new Label();
            Nome = new TextBox();
            Email = new TextBox();
            label5 = new Label();
            label6 = new Label();
            Numero = new TextBox();
            Cpf = new TextBox();
            label4 = new Label();
            CLT = new TextBox();
            label7 = new Label();
            label10 = new Label();
            Responsavel_classe = new TextBox();
            Adicionar = new Button();
            Editar = new Button();
            Deletar = new Button();
            Sair = new Button();
            Horario = new Button();
            tabela_professores = new DataGridView();
            Consultar_notas = new Button();
            label11 = new Label();
            Turno_responsavel_classe = new TextBox();
            label8 = new Label();
            Turno_filtro = new ComboBox();
            Resetar = new Button();
            Busca = new MaskedTextBox();
            label9 = new Label();
            Empregado_opc = new ComboBox();
            Impressao_ = new Button();
            pb_foto = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)tabela_professores).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pb_foto).BeginInit();
            SuspendLayout();
            // 
            // Pesquisa
            // 
            Pesquisa.BackColor = Color.FromArgb(23, 126, 137);
            Pesquisa.FlatStyle = FlatStyle.Flat;
            Pesquisa.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Pesquisa.Location = new Point(149, 750);
            Pesquisa.Name = "Pesquisa";
            Pesquisa.Size = new Size(106, 43);
            Pesquisa.TabIndex = 25;
            Pesquisa.Text = "Pesquisar";
            Pesquisa.UseVisualStyleBackColor = false;
            Pesquisa.Click += Pesquisa_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(28, 631);
            label3.Name = "label3";
            label3.Size = new Size(78, 21);
            label3.TabIndex = 22;
            label3.Text = "Pesquisar";
            // 
            // Materia
            // 
            Materia.BackColor = SystemColors.Window;
            Materia.Font = new Font("Yu Gothic", 15.75F);
            Materia.Location = new Point(27, 285);
            Materia.Name = "Materia";
            Materia.ReadOnly = true;
            Materia.Size = new Size(287, 41);
            Materia.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(27, 216);
            label2.Name = "label2";
            label2.Size = new Size(66, 21);
            label2.TabIndex = 16;
            label2.Text = "Materia";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(340, 29);
            label1.Name = "label1";
            label1.Size = new Size(55, 21);
            label1.TabIndex = 15;
            label1.Text = "Nome";
            // 
            // Nome
            // 
            Nome.BackColor = SystemColors.Window;
            Nome.Font = new Font("Yu Gothic", 15.75F);
            Nome.Location = new Point(340, 74);
            Nome.Name = "Nome";
            Nome.ReadOnly = true;
            Nome.Size = new Size(287, 41);
            Nome.TabIndex = 14;
            // 
            // Email
            // 
            Email.BackColor = SystemColors.Window;
            Email.Font = new Font("Yu Gothic", 15.75F);
            Email.Location = new Point(347, 285);
            Email.Name = "Email";
            Email.ReadOnly = true;
            Email.Size = new Size(287, 41);
            Email.TabIndex = 29;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label5.Location = new Point(347, 216);
            label5.Name = "label5";
            label5.Size = new Size(48, 21);
            label5.TabIndex = 28;
            label5.Text = "Email";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label6.Location = new Point(343, 131);
            label6.Name = "label6";
            label6.Size = new Size(70, 21);
            label6.TabIndex = 27;
            label6.Text = "Numero";
            // 
            // Numero
            // 
            Numero.BackColor = SystemColors.Window;
            Numero.Font = new Font("Yu Gothic", 15.75F);
            Numero.Location = new Point(343, 172);
            Numero.Name = "Numero";
            Numero.ReadOnly = true;
            Numero.Size = new Size(287, 41);
            Numero.TabIndex = 26;
            // 
            // Cpf
            // 
            Cpf.BackColor = SystemColors.Window;
            Cpf.Font = new Font("Yu Gothic", 15.75F);
            Cpf.Location = new Point(28, 422);
            Cpf.Name = "Cpf";
            Cpf.ReadOnly = true;
            Cpf.Size = new Size(287, 41);
            Cpf.TabIndex = 31;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label4.Location = new Point(28, 356);
            label4.Name = "label4";
            label4.Size = new Size(37, 21);
            label4.TabIndex = 30;
            label4.Text = "CPF";
            // 
            // CLT
            // 
            CLT.BackColor = SystemColors.Window;
            CLT.Font = new Font("Yu Gothic", 15.75F);
            CLT.Location = new Point(347, 422);
            CLT.Name = "CLT";
            CLT.ReadOnly = true;
            CLT.Size = new Size(287, 41);
            CLT.TabIndex = 33;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label7.Location = new Point(347, 353);
            label7.Name = "label7";
            label7.Size = new Size(95, 21);
            label7.TabIndex = 32;
            label7.Text = "Empregado";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label10.Location = new Point(12, 471);
            label10.Name = "label10";
            label10.Size = new Size(183, 21);
            label10.TabIndex = 87;
            label10.Text = "Responsável pela classe";
            // 
            // Responsavel_classe
            // 
            Responsavel_classe.BackColor = SystemColors.Window;
            Responsavel_classe.Font = new Font("Yu Gothic", 15.75F);
            Responsavel_classe.Location = new Point(28, 550);
            Responsavel_classe.Name = "Responsavel_classe";
            Responsavel_classe.ReadOnly = true;
            Responsavel_classe.Size = new Size(133, 41);
            Responsavel_classe.TabIndex = 86;
            // 
            // Adicionar
            // 
            Adicionar.BackColor = Color.FromArgb(12, 124, 89);
            Adicionar.FlatStyle = FlatStyle.Flat;
            Adicionar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Adicionar.Location = new Point(1142, 609);
            Adicionar.Name = "Adicionar";
            Adicionar.Size = new Size(106, 43);
            Adicionar.TabIndex = 18;
            Adicionar.Text = "Adicionar";
            Adicionar.UseVisualStyleBackColor = false;
            Adicionar.Click += Adicionar_Click;
            // 
            // Editar
            // 
            Editar.BackColor = Color.FromArgb(245, 184, 46);
            Editar.FlatStyle = FlatStyle.Flat;
            Editar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Editar.Location = new Point(1277, 609);
            Editar.Name = "Editar";
            Editar.Size = new Size(106, 43);
            Editar.TabIndex = 19;
            Editar.Text = "Editar";
            Editar.UseVisualStyleBackColor = false;
            Editar.Click += Editar_Click;
            // 
            // Deletar
            // 
            Deletar.BackColor = Color.FromArgb(219, 50, 77);
            Deletar.FlatStyle = FlatStyle.Flat;
            Deletar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Deletar.Location = new Point(1398, 609);
            Deletar.Name = "Deletar";
            Deletar.Size = new Size(106, 43);
            Deletar.TabIndex = 20;
            Deletar.Text = "Deletar";
            Deletar.UseVisualStyleBackColor = false;
            Deletar.Click += Deletar_Click;
            // 
            // Sair
            // 
            Sair.BackColor = Color.White;
            Sair.FlatStyle = FlatStyle.Flat;
            Sair.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Sair.Location = new Point(1519, 609);
            Sair.Name = "Sair";
            Sair.Size = new Size(106, 43);
            Sair.TabIndex = 21;
            Sair.Text = "Sair";
            Sair.UseVisualStyleBackColor = false;
            Sair.Click += Sair_Click;
            // 
            // Horario
            // 
            Horario.BackColor = Color.FromArgb(139, 148, 116);
            Horario.FlatStyle = FlatStyle.Flat;
            Horario.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Horario.Location = new Point(1016, 609);
            Horario.Name = "Horario";
            Horario.Size = new Size(106, 43);
            Horario.TabIndex = 23;
            Horario.Text = "Horário";
            Horario.UseVisualStyleBackColor = false;
            Horario.Click += Horario_Click;
            // 
            // tabela_professores
            // 
            tabela_professores.AllowUserToAddRows = false;
            tabela_professores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            tabela_professores.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tabela_professores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tabela_professores.DefaultCellStyle = dataGridViewCellStyle2;
            tabela_professores.Location = new Point(672, 29);
            tabela_professores.Name = "tabela_professores";
            tabela_professores.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            tabela_professores.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            tabela_professores.RowHeadersVisible = false;
            tabela_professores.RowHeadersWidth = 50;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabela_professores.RowsDefaultCellStyle = dataGridViewCellStyle4;
            tabela_professores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela_professores.Size = new Size(952, 562);
            tabela_professores.TabIndex = 84;
            tabela_professores.SelectionChanged += tabela_professores_SelectionChanged_1;
            // 
            // Consultar_notas
            // 
            Consultar_notas.BackColor = Color.FromArgb(34, 72, 112);
            Consultar_notas.FlatStyle = FlatStyle.Flat;
            Consultar_notas.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Consultar_notas.Location = new Point(838, 609);
            Consultar_notas.Name = "Consultar_notas";
            Consultar_notas.Size = new Size(159, 43);
            Consultar_notas.TabIndex = 85;
            Consultar_notas.Text = "Consultar Notas";
            Consultar_notas.UseVisualStyleBackColor = false;
            Consultar_notas.Click += Consultar_notas_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label11.Location = new Point(217, 471);
            label11.Name = "label11";
            label11.Size = new Size(52, 21);
            label11.TabIndex = 88;
            label11.Text = "Turno";
            // 
            // Turno_responsavel_classe
            // 
            Turno_responsavel_classe.BackColor = SystemColors.Window;
            Turno_responsavel_classe.Font = new Font("Yu Gothic", 15.75F);
            Turno_responsavel_classe.Location = new Point(178, 550);
            Turno_responsavel_classe.Name = "Turno_responsavel_classe";
            Turno_responsavel_classe.ReadOnly = true;
            Turno_responsavel_classe.Size = new Size(137, 41);
            Turno_responsavel_classe.TabIndex = 89;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label8.Location = new Point(343, 471);
            label8.Name = "label8";
            label8.Size = new Size(52, 21);
            label8.TabIndex = 90;
            label8.Text = "Turno";
            // 
            // Turno_filtro
            // 
            Turno_filtro.BackColor = Color.White;
            Turno_filtro.DropDownStyle = ComboBoxStyle.DropDownList;
            Turno_filtro.Font = new Font("Microsoft Tai Le", 15.75F, FontStyle.Bold);
            Turno_filtro.FormattingEnabled = true;
            Turno_filtro.Items.AddRange(new object[] { "nenhum", "manhã", "tarde", "noite", "inderteminado", "todos" });
            Turno_filtro.Location = new Point(347, 556);
            Turno_filtro.Name = "Turno_filtro";
            Turno_filtro.Size = new Size(159, 35);
            Turno_filtro.TabIndex = 134;
            // 
            // Resetar
            // 
            Resetar.BackColor = Color.Silver;
            Resetar.FlatStyle = FlatStyle.Flat;
            Resetar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Resetar.Location = new Point(376, 750);
            Resetar.Name = "Resetar";
            Resetar.Size = new Size(106, 43);
            Resetar.TabIndex = 137;
            Resetar.Text = "Resetar";
            Resetar.UseVisualStyleBackColor = false;
            Resetar.Click += Resetar_Click;
            // 
            // Busca
            // 
            Busca.Font = new Font("Yu Gothic", 15.75F);
            Busca.Location = new Point(28, 691);
            Busca.Mask = ">LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL";
            Busca.Name = "Busca";
            Busca.Size = new Size(428, 41);
            Busca.TabIndex = 138;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label9.Location = new Point(519, 471);
            label9.Name = "label9";
            label9.Size = new Size(95, 21);
            label9.TabIndex = 139;
            label9.Text = "Empregado";
            // 
            // Empregado_opc
            // 
            Empregado_opc.DropDownStyle = ComboBoxStyle.DropDownList;
            Empregado_opc.Font = new Font("Yu Gothic", 15.75F);
            Empregado_opc.FormattingEnabled = true;
            Empregado_opc.Location = new Point(519, 556);
            Empregado_opc.Name = "Empregado_opc";
            Empregado_opc.Size = new Size(115, 35);
            Empregado_opc.TabIndex = 140;
            // 
            // Impressao_
            // 
            Impressao_.BackColor = Color.FromArgb(59, 178, 115);
            Impressao_.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Impressao_.Location = new Point(672, 609);
            Impressao_.Name = "Impressao_";
            Impressao_.Size = new Size(145, 46);
            Impressao_.TabIndex = 141;
            Impressao_.Text = "Impressão";
            Impressao_.UseVisualStyleBackColor = false;
            Impressao_.Click += Impressao__Click_1;
            // 
            // pb_foto
            // 
            pb_foto.BorderStyle = BorderStyle.FixedSingle;
            pb_foto.ErrorImage = Properties.Resources.professor_foto_default;
            pb_foto.Location = new Point(27, 12);
            pb_foto.Name = "pb_foto";
            pb_foto.Size = new Size(188, 201);
            pb_foto.SizeMode = PictureBoxSizeMode.StretchImage;
            pb_foto.TabIndex = 142;
            pb_foto.TabStop = false;
            // 
            // Gestao_professores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(75, 155, 200);
            ClientSize = new Size(1636, 807);
            Controls.Add(pb_foto);
            Controls.Add(Impressao_);
            Controls.Add(Empregado_opc);
            Controls.Add(label9);
            Controls.Add(Busca);
            Controls.Add(Resetar);
            Controls.Add(Turno_filtro);
            Controls.Add(label8);
            Controls.Add(Turno_responsavel_classe);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(Responsavel_classe);
            Controls.Add(Consultar_notas);
            Controls.Add(tabela_professores);
            Controls.Add(CLT);
            Controls.Add(label7);
            Controls.Add(Cpf);
            Controls.Add(label4);
            Controls.Add(Email);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(Numero);
            Controls.Add(Pesquisa);
            Controls.Add(Horario);
            Controls.Add(label3);
            Controls.Add(Sair);
            Controls.Add(Deletar);
            Controls.Add(Editar);
            Controls.Add(Adicionar);
            Controls.Add(Materia);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Nome);
            MaximumSize = new Size(1700, 957);
            MinimumSize = new Size(1142, 690);
            Name = "Gestao_professores";
            Text = "Gestao_professores";
            Load += Gestao_professores_Load;
            ((System.ComponentModel.ISupportInitialize)tabela_professores).EndInit();
            ((System.ComponentModel.ISupportInitialize)pb_foto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Pesquisa;
        private Label label3;
        private TextBox Id_curso;
        private Label label2;
        private Label label1;
        private TextBox Nome;
        private TextBox textBox2;
        private Label label5;
        private Label label6;
        private TextBox textBox3;
        private Label label4;
        private TextBox Materia;
        private TextBox Email;
        private TextBox Numero;
        private TextBox Cpf;
        private TextBox CLT;
        private Label label7;
        private Label label10;
        private TextBox Responsavel_classe;
        private Button Adicionar;
        private Button Editar;
        private Button Deletar;
        private Button Sair;
        private Button Horario;
        public DataGridView tabela_professores;
        private Button Consultar_notas;
        private Label label11;
        private TextBox Turno_responsavel_classe;
        private Label label8;
        private ComboBox Turno_filtro;
        private Button Resetar;
        private MaskedTextBox Busca;
        private Label label9;
        private ComboBox Empregado_opc;
        private Button Impressao_;
        private PictureBox pb_foto;
    }
}