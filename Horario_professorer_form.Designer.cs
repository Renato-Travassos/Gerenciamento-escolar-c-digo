namespace projeto_form
{
    partial class Horario_professorer_form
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
            tabela_aulas = new DataGridView();
            label1 = new Label();
            Inicio_hora = new MaskedTextBox();
            Inicio_minutos = new MaskedTextBox();
            Dia_data = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            Termino_minutos = new MaskedTextBox();
            Termino_hora = new MaskedTextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            Turno_aula = new ComboBox();
            Classe_selecionada = new ComboBox();
            label7 = new Label();
            Mes = new ComboBox();
            label8 = new Label();
            Adicionar = new Button();
            Sair = new Button();
            label9 = new Label();
            Ano_data = new MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)tabela_aulas).BeginInit();
            SuspendLayout();
            // 
            // tabela_aulas
            // 
            tabela_aulas.AllowUserToAddRows = false;
            tabela_aulas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabela_aulas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabela_aulas.Location = new Point(578, 37);
            tabela_aulas.MultiSelect = false;
            tabela_aulas.Name = "tabela_aulas";
            tabela_aulas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela_aulas.Size = new Size(567, 391);
            tabela_aulas.TabIndex = 51;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(93, 21);
            label1.TabIndex = 53;
            label1.Text = "Data do dia";
            // 
            // Inicio_hora
            // 
            Inicio_hora.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold);
            Inicio_hora.Location = new Point(12, 198);
            Inicio_hora.Mask = "00";
            Inicio_hora.Name = "Inicio_hora";
            Inicio_hora.Size = new Size(93, 43);
            Inicio_hora.TabIndex = 54;
            // 
            // Inicio_minutos
            // 
            Inicio_minutos.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold);
            Inicio_minutos.Location = new Point(143, 198);
            Inicio_minutos.Mask = "00";
            Inicio_minutos.Name = "Inicio_minutos";
            Inicio_minutos.Size = new Size(93, 43);
            Inicio_minutos.TabIndex = 55;
            // 
            // Dia_data
            // 
            Dia_data.DropDownStyle = ComboBoxStyle.DropDownList;
            Dia_data.FlatStyle = FlatStyle.Flat;
            Dia_data.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            Dia_data.FormattingEnabled = true;
            Dia_data.Location = new Point(12, 61);
            Dia_data.Name = "Dia_data";
            Dia_data.Size = new Size(197, 33);
            Dia_data.TabIndex = 58;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(114, 199);
            label2.Name = "label2";
            label2.Size = new Size(23, 40);
            label2.TabIndex = 59;
            label2.Text = ":";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(411, 200);
            label3.Name = "label3";
            label3.Size = new Size(23, 40);
            label3.TabIndex = 62;
            label3.Text = ":";
            // 
            // Termino_minutos
            // 
            Termino_minutos.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold);
            Termino_minutos.Location = new Point(440, 199);
            Termino_minutos.Mask = "00";
            Termino_minutos.Name = "Termino_minutos";
            Termino_minutos.Size = new Size(93, 43);
            Termino_minutos.TabIndex = 61;
            // 
            // Termino_hora
            // 
            Termino_hora.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold);
            Termino_hora.Location = new Point(309, 199);
            Termino_hora.Mask = "00";
            Termino_hora.Name = "Termino_hora";
            Termino_hora.Size = new Size(93, 43);
            Termino_hora.TabIndex = 60;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(109, 21);
            label4.TabIndex = 63;
            label4.Text = "Horário início";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label5.Location = new Point(309, 132);
            label5.Name = "label5";
            label5.Size = new Size(128, 21);
            label5.TabIndex = 64;
            label5.Text = "Horário termino";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label6.Location = new Point(12, 275);
            label6.Name = "label6";
            label6.Size = new Size(52, 21);
            label6.TabIndex = 65;
            label6.Text = "Turno";
            // 
            // Turno_aula
            // 
            Turno_aula.DropDownStyle = ComboBoxStyle.DropDownList;
            Turno_aula.FlatStyle = FlatStyle.Flat;
            Turno_aula.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            Turno_aula.FormattingEnabled = true;
            Turno_aula.Location = new Point(12, 338);
            Turno_aula.Name = "Turno_aula";
            Turno_aula.Size = new Size(262, 33);
            Turno_aula.TabIndex = 66;
            // 
            // Classe_selecionada
            // 
            Classe_selecionada.DropDownStyle = ComboBoxStyle.DropDownList;
            Classe_selecionada.FlatStyle = FlatStyle.Flat;
            Classe_selecionada.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            Classe_selecionada.FormattingEnabled = true;
            Classe_selecionada.Location = new Point(12, 460);
            Classe_selecionada.Name = "Classe_selecionada";
            Classe_selecionada.Size = new Size(262, 33);
            Classe_selecionada.TabIndex = 68;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label7.Location = new Point(12, 397);
            label7.Name = "label7";
            label7.Size = new Size(55, 21);
            label7.TabIndex = 67;
            label7.Text = "Classe";
            // 
            // Mes
            // 
            Mes.DropDownStyle = ComboBoxStyle.DropDownList;
            Mes.FlatStyle = FlatStyle.Flat;
            Mes.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            Mes.FormattingEnabled = true;
            Mes.Location = new Point(309, 61);
            Mes.Name = "Mes";
            Mes.Size = new Size(223, 33);
            Mes.TabIndex = 70;
            Mes.SelectedIndexChanged += Mes_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label8.Location = new Point(309, 9);
            label8.Name = "label8";
            label8.Size = new Size(41, 21);
            label8.TabIndex = 69;
            label8.Text = "Mês";
            // 
            // Adicionar
            // 
            Adicionar.BackColor = Color.FromArgb(12, 124, 89);
            Adicionar.FlatStyle = FlatStyle.Flat;
            Adicionar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Adicionar.Location = new Point(708, 476);
            Adicionar.Name = "Adicionar";
            Adicionar.Size = new Size(106, 43);
            Adicionar.TabIndex = 71;
            Adicionar.Text = "Enviar";
            Adicionar.UseVisualStyleBackColor = false;
            Adicionar.Click += Adicionar_Click;
            // 
            // Sair
            // 
            Sair.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Sair.Location = new Point(879, 476);
            Sair.Name = "Sair";
            Sair.Size = new Size(106, 43);
            Sair.TabIndex = 72;
            Sair.Text = "Cancelar";
            Sair.UseVisualStyleBackColor = true;
            Sair.Click += Sair_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label9.Location = new Point(309, 287);
            label9.Name = "label9";
            label9.Size = new Size(40, 21);
            label9.TabIndex = 74;
            label9.Text = "Ano";
            // 
            // Ano_data
            // 
            Ano_data.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold);
            Ano_data.Location = new Point(309, 338);
            Ano_data.Mask = "0000";
            Ano_data.Name = "Ano_data";
            Ano_data.Size = new Size(93, 43);
            Ano_data.TabIndex = 75;
            // 
            // Horario_professorer_form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(75, 155, 200);
            ClientSize = new Size(1179, 620);
            Controls.Add(Ano_data);
            Controls.Add(label9);
            Controls.Add(Sair);
            Controls.Add(Adicionar);
            Controls.Add(Mes);
            Controls.Add(label8);
            Controls.Add(Classe_selecionada);
            Controls.Add(label7);
            Controls.Add(Turno_aula);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(Termino_minutos);
            Controls.Add(Termino_hora);
            Controls.Add(label2);
            Controls.Add(Dia_data);
            Controls.Add(Inicio_minutos);
            Controls.Add(Inicio_hora);
            Controls.Add(label1);
            Controls.Add(tabela_aulas);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimumSize = new Size(816, 489);
            Name = "Horario_professorer_form";
            Text = "Horario_professores_form";
            Load += Horario_professores_form_Load;
            ((System.ComponentModel.ISupportInitialize)tabela_aulas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public DataGridView tabela_aulas;
        private Label label1;
        private MaskedTextBox Inicio_hora;
        private MaskedTextBox Inicio_minutos;
        private ComboBox Dia_data;
        private Label label2;
        private Label label3;
        private MaskedTextBox Termino_minutos;
        private MaskedTextBox Termino_hora;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox Turno_aula;
        private ComboBox Classe_selecionada;
        private Label label7;
        private ComboBox Mes;
        private Label label8;
        private Button Adicionar;
        private Button Sair;
        private Label label9;
        private MaskedTextBox Ano_data;
    }
}