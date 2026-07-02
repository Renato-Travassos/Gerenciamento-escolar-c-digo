namespace projeto_form
{
    partial class Horario_professor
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
            Classe_selecionada = new TextBox();
            label4 = new Label();
            Dia_data = new TextBox();
            label2 = new Label();
            label1 = new Label();
            Id_horario = new TextBox();
            Turno_aula = new TextBox();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            Termino = new TextBox();
            Inicio = new TextBox();
            tabela_horario_professor = new DataGridView();
            Sair = new Button();
            Deletar = new Button();
            Editar = new Button();
            Adicionar = new Button();
            Professor_nome = new Label();
            Check_ = new Button();
            Filtrar = new Button();
            label9 = new Label();
            Mes = new ComboBox();
            label7 = new Label();
            Resetar = new Button();
            pb_foto = new PictureBox();
            label8 = new Label();
            Aulas_presente = new TextBox();
            label10 = new Label();
            label11 = new Label();
            aulas_ausente = new TextBox();
            ((System.ComponentModel.ISupportInitialize)tabela_horario_professor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pb_foto).BeginInit();
            SuspendLayout();
            // 
            // Classe_selecionada
            // 
            Classe_selecionada.BackColor = SystemColors.ButtonHighlight;
            Classe_selecionada.Font = new Font("Yu Gothic", 15.75F);
            Classe_selecionada.Location = new Point(23, 514);
            Classe_selecionada.Name = "Classe_selecionada";
            Classe_selecionada.ReadOnly = true;
            Classe_selecionada.Size = new Size(332, 41);
            Classe_selecionada.TabIndex = 41;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label4.Location = new Point(23, 462);
            label4.Name = "label4";
            label4.Size = new Size(55, 21);
            label4.TabIndex = 40;
            label4.Text = "Classe";
            // 
            // Dia_data
            // 
            Dia_data.BackColor = SystemColors.ButtonHighlight;
            Dia_data.Font = new Font("Yu Gothic", 15.75F);
            Dia_data.Location = new Point(23, 394);
            Dia_data.Name = "Dia_data";
            Dia_data.ReadOnly = true;
            Dia_data.Size = new Size(332, 41);
            Dia_data.TabIndex = 35;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(23, 339);
            label2.Name = "label2";
            label2.Size = new Size(43, 21);
            label2.TabIndex = 34;
            label2.Text = "Data";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(23, 229);
            label1.Name = "label1";
            label1.Size = new Size(82, 21);
            label1.TabIndex = 33;
            label1.Text = "Id horário";
            // 
            // Id_horario
            // 
            Id_horario.BackColor = SystemColors.ButtonHighlight;
            Id_horario.Font = new Font("Yu Gothic", 15.75F);
            Id_horario.Location = new Point(23, 279);
            Id_horario.Name = "Id_horario";
            Id_horario.ReadOnly = true;
            Id_horario.Size = new Size(332, 41);
            Id_horario.TabIndex = 32;
            // 
            // Turno_aula
            // 
            Turno_aula.BackColor = SystemColors.ButtonHighlight;
            Turno_aula.Font = new Font("Yu Gothic", 15.75F);
            Turno_aula.Location = new Point(23, 622);
            Turno_aula.Name = "Turno_aula";
            Turno_aula.ReadOnly = true;
            Turno_aula.Size = new Size(332, 41);
            Turno_aula.TabIndex = 43;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(23, 570);
            label3.Name = "label3";
            label3.Size = new Size(52, 21);
            label3.TabIndex = 42;
            label3.Text = "Turno";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label5.Location = new Point(23, 693);
            label5.Name = "label5";
            label5.Size = new Size(66, 21);
            label5.TabIndex = 44;
            label5.Text = "Horário";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label6.Location = new Point(161, 741);
            label6.Name = "label6";
            label6.Size = new Size(36, 21);
            label6.TabIndex = 47;
            label6.Text = "Até";
            // 
            // Termino
            // 
            Termino.BackColor = SystemColors.ButtonHighlight;
            Termino.Font = new Font("Yu Gothic", 15.75F);
            Termino.Location = new Point(212, 734);
            Termino.Name = "Termino";
            Termino.ReadOnly = true;
            Termino.Size = new Size(132, 41);
            Termino.TabIndex = 48;
            // 
            // Inicio
            // 
            Inicio.BackColor = SystemColors.ButtonHighlight;
            Inicio.Font = new Font("Yu Gothic", 15.75F);
            Inicio.Location = new Point(23, 734);
            Inicio.Name = "Inicio";
            Inicio.ReadOnly = true;
            Inicio.Size = new Size(132, 41);
            Inicio.TabIndex = 49;
            // 
            // tabela_horario_professor
            // 
            tabela_horario_professor.AllowUserToAddRows = false;
            tabela_horario_professor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabela_horario_professor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabela_horario_professor.Location = new Point(471, 49);
            tabela_horario_professor.MultiSelect = false;
            tabela_horario_professor.Name = "tabela_horario_professor";
            tabela_horario_professor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela_horario_professor.Size = new Size(696, 479);
            tabela_horario_professor.TabIndex = 50;
            tabela_horario_professor.SelectionChanged += tabela_horario_professor_SelectionChanged;
            // 
            // Sair
            // 
            Sair.BackColor = Color.White;
            Sair.FlatStyle = FlatStyle.Flat;
            Sair.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Sair.Location = new Point(1004, 546);
            Sair.Name = "Sair";
            Sair.Size = new Size(106, 43);
            Sair.TabIndex = 54;
            Sair.Text = "Sair";
            Sair.UseVisualStyleBackColor = false;
            Sair.Click += Sair_Click;
            // 
            // Deletar
            // 
            Deletar.BackColor = Color.FromArgb(219, 50, 77);
            Deletar.FlatStyle = FlatStyle.Flat;
            Deletar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Deletar.Location = new Point(883, 546);
            Deletar.Name = "Deletar";
            Deletar.Size = new Size(106, 43);
            Deletar.TabIndex = 53;
            Deletar.Text = "Deletar";
            Deletar.UseVisualStyleBackColor = false;
            Deletar.Click += Deletar_Click;
            // 
            // Editar
            // 
            Editar.BackColor = Color.FromArgb(245, 184, 46);
            Editar.FlatStyle = FlatStyle.Flat;
            Editar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Editar.Location = new Point(762, 546);
            Editar.Name = "Editar";
            Editar.Size = new Size(106, 43);
            Editar.TabIndex = 52;
            Editar.Text = "Editar";
            Editar.UseVisualStyleBackColor = false;
            Editar.Click += Editar_Click;
            // 
            // Adicionar
            // 
            Adicionar.BackColor = Color.FromArgb(12, 124, 89);
            Adicionar.FlatStyle = FlatStyle.Flat;
            Adicionar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Adicionar.Location = new Point(627, 546);
            Adicionar.Name = "Adicionar";
            Adicionar.Size = new Size(106, 43);
            Adicionar.TabIndex = 51;
            Adicionar.Text = "Adicionar";
            Adicionar.UseVisualStyleBackColor = false;
            Adicionar.Click += Adicionar_Click;
            // 
            // Professor_nome
            // 
            Professor_nome.AutoSize = true;
            Professor_nome.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            Professor_nome.Location = new Point(762, 9);
            Professor_nome.Name = "Professor_nome";
            Professor_nome.Size = new Size(0, 21);
            Professor_nome.TabIndex = 55;
            // 
            // Check_
            // 
            Check_.BackColor = Color.FromArgb(34, 72, 112);
            Check_.FlatStyle = FlatStyle.Flat;
            Check_.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Check_.Location = new Point(490, 546);
            Check_.Name = "Check_";
            Check_.Size = new Size(106, 43);
            Check_.TabIndex = 56;
            Check_.Text = "Checar";
            Check_.UseVisualStyleBackColor = false;
            Check_.Click += Check__Click;
            // 
            // Filtrar
            // 
            Filtrar.BackColor = Color.FromArgb(23, 126, 137);
            Filtrar.FlatStyle = FlatStyle.Flat;
            Filtrar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Filtrar.Location = new Point(471, 757);
            Filtrar.Name = "Filtrar";
            Filtrar.Size = new Size(106, 43);
            Filtrar.TabIndex = 57;
            Filtrar.Text = "Filtrar";
            Filtrar.UseVisualStyleBackColor = false;
            Filtrar.Click += Filtrar_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Tai Le", 15.75F, FontStyle.Bold);
            label9.Location = new Point(471, 626);
            label9.Name = "label9";
            label9.Size = new Size(52, 27);
            label9.TabIndex = 77;
            label9.Text = "Mês";
            // 
            // Mes
            // 
            Mes.Font = new Font("Microsoft Tai Le", 15.75F, FontStyle.Bold);
            Mes.FormattingEnabled = true;
            Mes.Location = new Point(471, 677);
            Mes.Name = "Mes";
            Mes.Size = new Size(227, 35);
            Mes.TabIndex = 76;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label7.Location = new Point(791, 9);
            label7.Name = "label7";
            label7.Size = new Size(125, 21);
            label7.TabIndex = 78;
            label7.Text = "Todos os mesês";
            // 
            // Resetar
            // 
            Resetar.BackColor = Color.FromArgb(224, 224, 224);
            Resetar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Resetar.Location = new Point(627, 757);
            Resetar.Name = "Resetar";
            Resetar.Size = new Size(106, 43);
            Resetar.TabIndex = 79;
            Resetar.Text = "Resetar";
            Resetar.UseVisualStyleBackColor = false;
            Resetar.Click += Resetar_Click;
            // 
            // pb_foto
            // 
            pb_foto.BorderStyle = BorderStyle.FixedSingle;
            pb_foto.Location = new Point(23, 35);
            pb_foto.Name = "pb_foto";
            pb_foto.Size = new Size(165, 191);
            pb_foto.SizeMode = PictureBoxSizeMode.StretchImage;
            pb_foto.TabIndex = 96;
            pb_foto.TabStop = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label8.Location = new Point(22, 9);
            label8.Name = "label8";
            label8.Size = new Size(44, 21);
            label8.TabIndex = 98;
            label8.Text = "Foto";
            // 
            // Aulas_presente
            // 
            Aulas_presente.BackColor = SystemColors.ButtonHighlight;
            Aulas_presente.Font = new Font("Yu Gothic", 15.75F);
            Aulas_presente.Location = new Point(245, 88);
            Aulas_presente.Name = "Aulas_presente";
            Aulas_presente.ReadOnly = true;
            Aulas_presente.Size = new Size(133, 41);
            Aulas_presente.TabIndex = 99;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label10.Location = new Point(245, 35);
            label10.Name = "label10";
            label10.Size = new Size(129, 21);
            label10.TabIndex = 100;
            label10.Text = "Aulas  presentes";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label11.Location = new Point(245, 156);
            label11.Name = "label11";
            label11.Size = new Size(117, 21);
            label11.TabIndex = 102;
            label11.Text = "Aulas ausentes";
            // 
            // aulas_ausente
            // 
            aulas_ausente.BackColor = SystemColors.ButtonHighlight;
            aulas_ausente.Font = new Font("Yu Gothic", 15.75F);
            aulas_ausente.Location = new Point(245, 209);
            aulas_ausente.Name = "aulas_ausente";
            aulas_ausente.ReadOnly = true;
            aulas_ausente.Size = new Size(133, 41);
            aulas_ausente.TabIndex = 101;
            // 
            // Horario_professor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(75, 155, 200);
            ClientSize = new Size(1179, 830);
            Controls.Add(label11);
            Controls.Add(aulas_ausente);
            Controls.Add(label10);
            Controls.Add(Aulas_presente);
            Controls.Add(label8);
            Controls.Add(pb_foto);
            Controls.Add(Resetar);
            Controls.Add(label7);
            Controls.Add(label9);
            Controls.Add(Mes);
            Controls.Add(Filtrar);
            Controls.Add(Check_);
            Controls.Add(Professor_nome);
            Controls.Add(Sair);
            Controls.Add(Deletar);
            Controls.Add(Editar);
            Controls.Add(Adicionar);
            Controls.Add(tabela_horario_professor);
            Controls.Add(Inicio);
            Controls.Add(Termino);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(Turno_aula);
            Controls.Add(label3);
            Controls.Add(Classe_selecionada);
            Controls.Add(label4);
            Controls.Add(Dia_data);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Id_horario);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "Horario_professor";
            Text = "Horario_professor";
            Load += Horario_professor_Load;
            ((System.ComponentModel.ISupportInitialize)tabela_horario_professor).EndInit();
            ((System.ComponentModel.ISupportInitialize)pb_foto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Classe_selecionada;
        private Label label4;
        private TextBox Dia_data;
        private Label label2;
        private Label label1;
        private TextBox Id_horario;
        private TextBox Turno_aula;
        private Label label3;
        private Label label5;
        private Label label6;
        private TextBox Termino;
        private TextBox Inicio;
        public DataGridView tabela_horario_professor;
        private Button Sair;
        private Button Deletar;
        private Button Editar;
        private Button Adicionar;
        private Label Professor_nome;
        private Button Check_;
        private Button Filtrar;
        private Label label9;
        private ComboBox Mes;
        private Label label7;
        private Button Resetar;
        private PictureBox pb_foto;
        private Label label8;
        private TextBox Aulas_presente;
        private Label label10;
        private Label label11;
        private TextBox aulas_ausente;
    }
}