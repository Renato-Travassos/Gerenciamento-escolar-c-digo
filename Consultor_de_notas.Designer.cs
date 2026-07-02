namespace projeto_form
{
    partial class Consultor_de_notas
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
            tabela_notas_alunos = new DataGridView();
            Sair = new Button();
            label10 = new Label();
            Bimestre_1 = new TextBox();
            Materia = new TextBox();
            label2 = new Label();
            label1 = new Label();
            Nome = new TextBox();
            label3 = new Label();
            Bimestre_2 = new TextBox();
            label4 = new Label();
            Bimestre_4 = new TextBox();
            label5 = new Label();
            Bimestre_3 = new TextBox();
            label6 = new Label();
            pontos_1 = new TextBox();
            pontos_3 = new TextBox();
            label7 = new Label();
            pontos_2 = new TextBox();
            label11 = new Label();
            pontos_4 = new TextBox();
            label12 = new Label();
            Seletor_bimestre = new ComboBox();
            label8 = new Label();
            Classe = new TextBox();
            Turno = new TextBox();
            label9 = new Label();
            label13 = new Label();
            Resetar = new Button();
            Pesquisa_aluno = new MaskedTextBox();
            label14 = new Label();
            Turno_filtro = new ComboBox();
            Buscar = new Button();
            label15 = new Label();
            Enviar = new Button();
            label16 = new Label();
            Id_aluno_selecionado = new TextBox();
            label17 = new Label();
            Media = new TextBox();
            Impressao_ = new Button();
            ((System.ComponentModel.ISupportInitialize)tabela_notas_alunos).BeginInit();
            SuspendLayout();
            // 
            // tabela_notas_alunos
            // 
            tabela_notas_alunos.AllowUserToAddRows = false;
            tabela_notas_alunos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            tabela_notas_alunos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            tabela_notas_alunos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            tabela_notas_alunos.DefaultCellStyle = dataGridViewCellStyle2;
            tabela_notas_alunos.Location = new Point(715, 12);
            tabela_notas_alunos.MultiSelect = false;
            tabela_notas_alunos.Name = "tabela_notas_alunos";
            tabela_notas_alunos.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            tabela_notas_alunos.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            tabela_notas_alunos.RowHeadersVisible = false;
            tabela_notas_alunos.RowHeadersWidth = 50;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabela_notas_alunos.RowsDefaultCellStyle = dataGridViewCellStyle4;
            tabela_notas_alunos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela_notas_alunos.Size = new Size(1112, 523);
            tabela_notas_alunos.TabIndex = 91;
            tabela_notas_alunos.SelectionChanged += tabela_notas_alunos_SelectionChanged;
            // 
            // Sair
            // 
            Sair.BackColor = Color.White;
            Sair.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Sair.Location = new Point(1283, 572);
            Sair.Name = "Sair";
            Sair.Size = new Size(94, 43);
            Sair.TabIndex = 89;
            Sair.Text = "Sair";
            Sair.UseVisualStyleBackColor = false;
            Sair.Click += Sair_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label10.Location = new Point(35, 282);
            label10.Name = "label10";
            label10.Size = new Size(100, 21);
            label10.TabIndex = 109;
            label10.Text = "1  º bimestre";
            // 
            // Bimestre_1
            // 
            Bimestre_1.BackColor = SystemColors.Window;
            Bimestre_1.Font = new Font("Yu Gothic", 15.75F);
            Bimestre_1.Location = new Point(35, 361);
            Bimestre_1.Name = "Bimestre_1";
            Bimestre_1.ReadOnly = true;
            Bimestre_1.Size = new Size(138, 41);
            Bimestre_1.TabIndex = 108;
            // 
            // Materia
            // 
            Materia.BackColor = SystemColors.Window;
            Materia.Font = new Font("Yu Gothic", 15.75F);
            Materia.Location = new Point(383, 105);
            Materia.Name = "Materia";
            Materia.ReadOnly = true;
            Materia.Size = new Size(287, 41);
            Materia.TabIndex = 95;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(383, 36);
            label2.Name = "label2";
            label2.Size = new Size(66, 21);
            label2.TabIndex = 94;
            label2.Text = "Materia";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(35, 26);
            label1.Name = "label1";
            label1.Size = new Size(55, 21);
            label1.TabIndex = 93;
            label1.Text = "Nome";
            // 
            // Nome
            // 
            Nome.BackColor = SystemColors.Window;
            Nome.Font = new Font("Yu Gothic", 15.75F);
            Nome.Location = new Point(35, 105);
            Nome.Name = "Nome";
            Nome.ReadOnly = true;
            Nome.Size = new Size(287, 41);
            Nome.TabIndex = 92;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(383, 282);
            label3.Name = "label3";
            label3.Size = new Size(99, 21);
            label3.TabIndex = 111;
            label3.Text = "2 º bimestre";
            // 
            // Bimestre_2
            // 
            Bimestre_2.BackColor = SystemColors.Window;
            Bimestre_2.Font = new Font("Yu Gothic", 15.75F);
            Bimestre_2.Location = new Point(383, 361);
            Bimestre_2.Name = "Bimestre_2";
            Bimestre_2.ReadOnly = true;
            Bimestre_2.Size = new Size(138, 41);
            Bimestre_2.TabIndex = 110;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label4.Location = new Point(384, 473);
            label4.Name = "label4";
            label4.Size = new Size(103, 21);
            label4.TabIndex = 115;
            label4.Text = "4  º bimestre";
            // 
            // Bimestre_4
            // 
            Bimestre_4.BackColor = SystemColors.Window;
            Bimestre_4.Font = new Font("Yu Gothic", 15.75F);
            Bimestre_4.Location = new Point(384, 543);
            Bimestre_4.Name = "Bimestre_4";
            Bimestre_4.ReadOnly = true;
            Bimestre_4.Size = new Size(138, 41);
            Bimestre_4.TabIndex = 114;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label5.Location = new Point(36, 464);
            label5.Name = "label5";
            label5.Size = new Size(99, 21);
            label5.TabIndex = 113;
            label5.Text = "3 º bimestre";
            // 
            // Bimestre_3
            // 
            Bimestre_3.BackColor = SystemColors.Window;
            Bimestre_3.Font = new Font("Yu Gothic", 15.75F);
            Bimestre_3.Location = new Point(36, 543);
            Bimestre_3.Name = "Bimestre_3";
            Bimestre_3.ReadOnly = true;
            Bimestre_3.Size = new Size(138, 41);
            Bimestre_3.TabIndex = 112;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label6.Location = new Point(181, 282);
            label6.Name = "label6";
            label6.Size = new Size(128, 21);
            label6.TabIndex = 116;
            label6.Text = "Pontos/trabalho";
            // 
            // pontos_1
            // 
            pontos_1.BackColor = SystemColors.Window;
            pontos_1.Font = new Font("Yu Gothic", 15.75F);
            pontos_1.Location = new Point(184, 361);
            pontos_1.Name = "pontos_1";
            pontos_1.ReadOnly = true;
            pontos_1.Size = new Size(138, 41);
            pontos_1.TabIndex = 117;
            // 
            // pontos_3
            // 
            pontos_3.BackColor = SystemColors.Window;
            pontos_3.Font = new Font("Yu Gothic", 15.75F);
            pontos_3.Location = new Point(182, 543);
            pontos_3.Name = "pontos_3";
            pontos_3.ReadOnly = true;
            pontos_3.Size = new Size(138, 41);
            pontos_3.TabIndex = 119;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label7.Location = new Point(179, 464);
            label7.Name = "label7";
            label7.Size = new Size(128, 21);
            label7.TabIndex = 118;
            label7.Text = "Pontos/trabalho";
            // 
            // pontos_2
            // 
            pontos_2.BackColor = SystemColors.Window;
            pontos_2.Font = new Font("Yu Gothic", 15.75F);
            pontos_2.Location = new Point(532, 361);
            pontos_2.Name = "pontos_2";
            pontos_2.ReadOnly = true;
            pontos_2.Size = new Size(138, 41);
            pontos_2.TabIndex = 121;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label11.Location = new Point(529, 282);
            label11.Name = "label11";
            label11.Size = new Size(128, 21);
            label11.TabIndex = 120;
            label11.Text = "Pontos/trabalho";
            // 
            // pontos_4
            // 
            pontos_4.BackColor = SystemColors.Window;
            pontos_4.Font = new Font("Yu Gothic", 15.75F);
            pontos_4.Location = new Point(530, 543);
            pontos_4.Name = "pontos_4";
            pontos_4.ReadOnly = true;
            pontos_4.Size = new Size(138, 41);
            pontos_4.TabIndex = 123;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label12.Location = new Point(523, 473);
            label12.Name = "label12";
            label12.Size = new Size(128, 21);
            label12.TabIndex = 122;
            label12.Text = "Pontos/trabalho";
            // 
            // Seletor_bimestre
            // 
            Seletor_bimestre.BackColor = Color.White;
            Seletor_bimestre.DropDownStyle = ComboBoxStyle.DropDownList;
            Seletor_bimestre.Font = new Font("Microsoft Tai Le", 15.75F, FontStyle.Bold);
            Seletor_bimestre.FormattingEnabled = true;
            Seletor_bimestre.Items.AddRange(new object[] { "1 ", "2  ", "3 ", "4 " });
            Seletor_bimestre.Location = new Point(840, 676);
            Seletor_bimestre.Name = "Seletor_bimestre";
            Seletor_bimestre.Size = new Size(164, 35);
            Seletor_bimestre.TabIndex = 125;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Tai Le", 15.75F, FontStyle.Bold);
            label8.Location = new Point(840, 625);
            label8.Name = "label8";
            label8.Size = new Size(97, 27);
            label8.TabIndex = 126;
            label8.Text = "Bimestre";
            // 
            // Classe
            // 
            Classe.BackColor = SystemColors.Window;
            Classe.Font = new Font("Yu Gothic", 15.75F);
            Classe.Location = new Point(36, 216);
            Classe.Name = "Classe";
            Classe.ReadOnly = true;
            Classe.Size = new Size(143, 41);
            Classe.TabIndex = 127;
            // 
            // Turno
            // 
            Turno.BackColor = SystemColors.Window;
            Turno.Font = new Font("Yu Gothic", 15.75F);
            Turno.Location = new Point(384, 216);
            Turno.Name = "Turno";
            Turno.ReadOnly = true;
            Turno.Size = new Size(138, 41);
            Turno.TabIndex = 128;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label9.Location = new Point(384, 149);
            label9.Name = "label9";
            label9.Size = new Size(52, 21);
            label9.TabIndex = 130;
            label9.Text = "Turno";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label13.Location = new Point(35, 149);
            label13.Name = "label13";
            label13.Size = new Size(55, 21);
            label13.TabIndex = 129;
            label13.Text = "Classe";
            label13.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Resetar
            // 
            Resetar.BackColor = Color.Silver;
            Resetar.FlatStyle = FlatStyle.Flat;
            Resetar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Resetar.Location = new Point(357, 759);
            Resetar.Name = "Resetar";
            Resetar.Size = new Size(106, 43);
            Resetar.TabIndex = 136;
            Resetar.Text = "Resetar";
            Resetar.UseVisualStyleBackColor = false;
            Resetar.Click += Resetar_Click;
            // 
            // Pesquisa_aluno
            // 
            Pesquisa_aluno.Font = new Font("Yu Gothic", 15.75F);
            Pesquisa_aluno.Location = new Point(35, 682);
            Pesquisa_aluno.Mask = ">LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL";
            Pesquisa_aluno.Name = "Pesquisa_aluno";
            Pesquisa_aluno.Size = new Size(428, 41);
            Pesquisa_aluno.TabIndex = 135;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Tai Le", 15.75F, FontStyle.Bold);
            label14.Location = new Point(512, 625);
            label14.Name = "label14";
            label14.Size = new Size(71, 27);
            label14.TabIndex = 134;
            label14.Text = "Turno";
            // 
            // Turno_filtro
            // 
            Turno_filtro.BackColor = Color.White;
            Turno_filtro.DropDownStyle = ComboBoxStyle.DropDownList;
            Turno_filtro.Font = new Font("Microsoft Tai Le", 15.75F, FontStyle.Bold);
            Turno_filtro.FormattingEnabled = true;
            Turno_filtro.Items.AddRange(new object[] { "manhã", "tarde", "noite", "todos" });
            Turno_filtro.Location = new Point(512, 676);
            Turno_filtro.Name = "Turno_filtro";
            Turno_filtro.Size = new Size(227, 35);
            Turno_filtro.TabIndex = 133;
            // 
            // Buscar
            // 
            Buscar.BackColor = Color.FromArgb(23, 126, 137);
            Buscar.FlatStyle = FlatStyle.Flat;
            Buscar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Buscar.Location = new Point(197, 759);
            Buscar.Name = "Buscar";
            Buscar.Size = new Size(106, 43);
            Buscar.TabIndex = 132;
            Buscar.Text = "Buscar";
            Buscar.UseVisualStyleBackColor = false;
            Buscar.Click += Buscar_Click;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label15.Location = new Point(197, 631);
            label15.Name = "label15";
            label15.Size = new Size(72, 21);
            label15.TabIndex = 131;
            label15.Text = "Pesquisa";
            // 
            // Enviar
            // 
            Enviar.BackColor = Color.FromArgb(12, 124, 89);
            Enviar.FlatStyle = FlatStyle.Flat;
            Enviar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Enviar.Location = new Point(1096, 572);
            Enviar.Name = "Enviar";
            Enviar.Size = new Size(94, 43);
            Enviar.TabIndex = 139;
            Enviar.Text = "Consultar";
            Enviar.UseVisualStyleBackColor = false;
            Enviar.Click += Enviar_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label16.Location = new Point(205, 149);
            label16.Name = "label16";
            label16.Size = new Size(71, 21);
            label16.TabIndex = 141;
            label16.Text = "id_aluno";
            label16.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Id_aluno_selecionado
            // 
            Id_aluno_selecionado.BackColor = SystemColors.Window;
            Id_aluno_selecionado.Font = new Font("Yu Gothic", 15.75F);
            Id_aluno_selecionado.Location = new Point(206, 216);
            Id_aluno_selecionado.Name = "Id_aluno_selecionado";
            Id_aluno_selecionado.ReadOnly = true;
            Id_aluno_selecionado.Size = new Size(143, 41);
            Id_aluno_selecionado.TabIndex = 140;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label17.Location = new Point(546, 149);
            label17.Name = "label17";
            label17.Size = new Size(56, 21);
            label17.TabIndex = 142;
            label17.Text = "Media";
            // 
            // Media
            // 
            Media.BackColor = SystemColors.Window;
            Media.Font = new Font("Yu Gothic", 15.75F);
            Media.Location = new Point(546, 216);
            Media.Name = "Media";
            Media.ReadOnly = true;
            Media.Size = new Size(138, 41);
            Media.TabIndex = 143;
            // 
            // Impressao_
            // 
            Impressao_.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Impressao_.Location = new Point(841, 560);
            Impressao_.Name = "Impressao_";
            Impressao_.Size = new Size(96, 46);
            Impressao_.TabIndex = 144;
            Impressao_.Text = "Impressão";
            Impressao_.Click += Impressao__Click;
            // 
            // Consultor_de_notas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(59, 178, 115);
            ClientSize = new Size(1856, 823);
            Controls.Add(Impressao_);
            Controls.Add(Media);
            Controls.Add(label17);
            Controls.Add(label16);
            Controls.Add(Id_aluno_selecionado);
            Controls.Add(Enviar);
            Controls.Add(Resetar);
            Controls.Add(Pesquisa_aluno);
            Controls.Add(label14);
            Controls.Add(Turno_filtro);
            Controls.Add(Buscar);
            Controls.Add(label15);
            Controls.Add(label9);
            Controls.Add(label13);
            Controls.Add(Turno);
            Controls.Add(Classe);
            Controls.Add(label8);
            Controls.Add(Seletor_bimestre);
            Controls.Add(pontos_4);
            Controls.Add(label12);
            Controls.Add(pontos_2);
            Controls.Add(label11);
            Controls.Add(pontos_3);
            Controls.Add(label7);
            Controls.Add(pontos_1);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(Bimestre_4);
            Controls.Add(label5);
            Controls.Add(Bimestre_3);
            Controls.Add(label3);
            Controls.Add(Bimestre_2);
            Controls.Add(label10);
            Controls.Add(Bimestre_1);
            Controls.Add(Materia);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Nome);
            Controls.Add(tabela_notas_alunos);
            Controls.Add(Sair);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "Consultor_de_notas";
            Text = "Consultor_de_notas";
            Load += Consultor_de_notas_Load;
            ((System.ComponentModel.ISupportInitialize)tabela_notas_alunos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public DataGridView tabela_notas_alunos;
        private Button Sair;
        private Label label10;
        private TextBox Bimestre_1;
        private TextBox Materia;
        private Label label2;
        private Label label1;
        private TextBox Nome;
        private Label label3;
        private TextBox Bimestre_2;
        private Label label4;
        private TextBox Bimestre_4;
        private Label label5;
        private TextBox Bimestre_3;
        private Label label6;
        private TextBox pontos_1;
        private TextBox pontos_3;
        private Label label7;
        private TextBox pontos_2;
        private Label label11;
        private TextBox pontos_4;
        private Label label12;
        private ComboBox Seletor_bimestre;
        private Label label8;
        private TextBox Classe;
        private TextBox Turno;
        private Label label9;
        private Label label13;
        private Button Resetar;
        private MaskedTextBox Pesquisa_aluno;
        private Label label14;
        private ComboBox Turno_filtro;
        private Button Buscar;
        private Label label15;
        private Button Enviar;
        private Label label16;
        private TextBox Id_aluno_selecionado;
        private Label label17;
        private TextBox Media;
        private Button Impressao_;
    }
}