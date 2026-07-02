namespace projeto_form
{
    partial class Gestao_professores_form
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
            Sair = new Button();
            Adicionar = new Button();
            Nome = new MaskedTextBox();
            label1 = new Label();
            Cpf = new MaskedTextBox();
            label2 = new Label();
            Numero = new MaskedTextBox();
            label3 = new Label();
            label4 = new Label();
            Email = new TextBox();
            lista_materias = new ComboBox();
            label5 = new Label();
            Lista_professores_ = new ListBox();
            label6 = new Label();
            Empregado_opc = new ComboBox();
            label7 = new Label();
            Turno_class_responsavel = new ComboBox();
            label8 = new Label();
            label9 = new Label();
            Class_responsavel = new ComboBox();
            inserir = new Button();
            pb_foto = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pb_foto).BeginInit();
            SuspendLayout();
            // 
            // Sair
            // 
            Sair.BackColor = Color.FromArgb(224, 224, 224);
            Sair.FlatStyle = FlatStyle.Flat;
            Sair.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Sair.Location = new Point(364, 925);
            Sair.Name = "Sair";
            Sair.Size = new Size(230, 43);
            Sair.TabIndex = 9;
            Sair.Text = "Cancelar";
            Sair.UseVisualStyleBackColor = false;
            Sair.Click += Sair_Click;
            // 
            // Adicionar
            // 
            Adicionar.BackColor = Color.FromArgb(12, 124, 89);
            Adicionar.FlatStyle = FlatStyle.Flat;
            Adicionar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Adicionar.Location = new Point(80, 925);
            Adicionar.Name = "Adicionar";
            Adicionar.Size = new Size(230, 43);
            Adicionar.TabIndex = 8;
            Adicionar.Text = "Enviar";
            Adicionar.UseVisualStyleBackColor = false;
            Adicionar.Click += Adicionar_Click;
            // 
            // Nome
            // 
            Nome.Font = new Font("Yu Gothic", 15.75F);
            Nome.Location = new Point(135, 218);
            Nome.Mask = ">LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL";
            Nome.Name = "Nome";
            Nome.Size = new Size(406, 41);
            Nome.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(300, 174);
            label1.Name = "label1";
            label1.Size = new Size(55, 21);
            label1.TabIndex = 11;
            label1.Text = "Nome";
            // 
            // Cpf
            // 
            Cpf.Font = new Font("Yu Gothic", 15.75F);
            Cpf.Location = new Point(94, 370);
            Cpf.Mask = "0000000000-0";
            Cpf.Name = "Cpf";
            Cpf.Size = new Size(223, 41);
            Cpf.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(166, 318);
            label2.Name = "label2";
            label2.Size = new Size(37, 21);
            label2.TabIndex = 13;
            label2.Text = "CPF";
            // 
            // Numero
            // 
            Numero.Font = new Font("Yu Gothic", 15.75F);
            Numero.Location = new Point(364, 543);
            Numero.Mask = "(99) 0 0000-0000";
            Numero.Name = "Numero";
            Numero.Size = new Size(223, 41);
            Numero.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(436, 491);
            label3.Name = "label3";
            label3.Size = new Size(70, 21);
            label3.TabIndex = 15;
            label3.Text = "Número";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label4.Location = new Point(155, 490);
            label4.Name = "label4";
            label4.Size = new Size(48, 21);
            label4.TabIndex = 17;
            label4.Text = "Email";
            // 
            // Email
            // 
            Email.Font = new Font("Yu Gothic", 15.75F);
            Email.Location = new Point(83, 542);
            Email.Name = "Email";
            Email.Size = new Size(230, 41);
            Email.TabIndex = 18;
            // 
            // lista_materias
            // 
            lista_materias.DropDownStyle = ComboBoxStyle.DropDownList;
            lista_materias.Font = new Font("Yu Gothic", 15.75F);
            lista_materias.FormattingEnabled = true;
            lista_materias.Location = new Point(364, 689);
            lista_materias.Name = "lista_materias";
            lista_materias.Size = new Size(227, 35);
            lista_materias.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label5.Location = new Point(440, 631);
            label5.Name = "label5";
            label5.Size = new Size(66, 21);
            label5.TabIndex = 20;
            label5.Text = "Matéria";
            // 
            // Lista_professores_
            // 
            Lista_professores_.Font = new Font("Yu Gothic", 15.75F);
            Lista_professores_.FormattingEnabled = true;
            Lista_professores_.ItemHeight = 27;
            Lista_professores_.Location = new Point(135, 12);
            Lista_professores_.Name = "Lista_professores_";
            Lista_professores_.Size = new Size(406, 139);
            Lista_professores_.TabIndex = 21;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label6.Location = new Point(155, 610);
            label6.Name = "label6";
            label6.Size = new Size(95, 21);
            label6.TabIndex = 22;
            label6.Text = "Empregado";
            // 
            // Empregado_opc
            // 
            Empregado_opc.DropDownStyle = ComboBoxStyle.DropDownList;
            Empregado_opc.Font = new Font("Yu Gothic", 15.75F);
            Empregado_opc.FormattingEnabled = true;
            Empregado_opc.Location = new Point(83, 678);
            Empregado_opc.Name = "Empregado_opc";
            Empregado_opc.Size = new Size(227, 35);
            Empregado_opc.TabIndex = 24;
            // 
            // label7
            // 
            label7.Location = new Point(0, 0);
            label7.Name = "label7";
            label7.Size = new Size(100, 23);
            label7.TabIndex = 30;
            // 
            // Turno_class_responsavel
            // 
            Turno_class_responsavel.DropDownStyle = ComboBoxStyle.DropDownList;
            Turno_class_responsavel.Font = new Font("Yu Gothic", 15.75F);
            Turno_class_responsavel.FormattingEnabled = true;
            Turno_class_responsavel.Items.AddRange(new object[] { "nenhum", "manhã", "tarde", "noite", "inderteminado" });
            Turno_class_responsavel.Location = new Point(83, 819);
            Turno_class_responsavel.Name = "Turno_class_responsavel";
            Turno_class_responsavel.Size = new Size(227, 35);
            Turno_class_responsavel.TabIndex = 28;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label8.Location = new Point(155, 751);
            label8.Name = "label8";
            label8.Size = new Size(121, 21);
            label8.TabIndex = 27;
            label8.Tag = "";
            label8.Text = "Turno da classe";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label9.Location = new Point(388, 764);
            label9.Name = "label9";
            label9.Size = new Size(183, 21);
            label9.TabIndex = 31;
            label9.Text = "Responsável pela classe";
            // 
            // Class_responsavel
            // 
            Class_responsavel.DropDownStyle = ComboBoxStyle.DropDownList;
            Class_responsavel.Font = new Font("Yu Gothic", 15.75F);
            Class_responsavel.FormattingEnabled = true;
            Class_responsavel.Items.AddRange(new object[] { "null" });
            Class_responsavel.Location = new Point(364, 819);
            Class_responsavel.Name = "Class_responsavel";
            Class_responsavel.Size = new Size(227, 35);
            Class_responsavel.TabIndex = 32;
            // 
            // inserir
            // 
            inserir.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            inserir.Location = new Point(407, 434);
            inserir.Name = "inserir";
            inserir.Size = new Size(134, 46);
            inserir.TabIndex = 99;
            inserir.Text = "foto";
            inserir.Click += inserir_Click;
            // 
            // pb_foto
            // 
            pb_foto.BorderStyle = BorderStyle.FixedSingle;
            pb_foto.ErrorImage = Properties.Resources.professor_foto_default;
            pb_foto.Location = new Point(388, 265);
            pb_foto.Name = "pb_foto";
            pb_foto.Size = new Size(165, 163);
            pb_foto.SizeMode = PictureBoxSizeMode.StretchImage;
            pb_foto.TabIndex = 98;
            pb_foto.TabStop = false;
            // 
            // Gestao_professores_form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(75, 155, 200);
            ClientSize = new Size(635, 988);
            Controls.Add(inserir);
            Controls.Add(pb_foto);
            Controls.Add(Class_responsavel);
            Controls.Add(label9);
            Controls.Add(Turno_class_responsavel);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(Empregado_opc);
            Controls.Add(label6);
            Controls.Add(Lista_professores_);
            Controls.Add(label5);
            Controls.Add(lista_materias);
            Controls.Add(Email);
            Controls.Add(label4);
            Controls.Add(Numero);
            Controls.Add(label3);
            Controls.Add(Cpf);
            Controls.Add(label2);
            Controls.Add(Nome);
            Controls.Add(label1);
            Controls.Add(Sair);
            Controls.Add(Adicionar);
            Name = "Gestao_professores_form";
            Text = "Gestao_professores_form";
            Load += Gestao_professores_form_Load;
            ((System.ComponentModel.ISupportInitialize)pb_foto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lista_professores;
        private Button Sair;
        private Button Adicionar;
        private MaskedTextBox Nome;
        private Label label1;
        private MaskedTextBox Cpf;
        private Label label2;
        private MaskedTextBox Numero;
        private Label label3;
        private Label label4;
        private TextBox Email;
        private ComboBox lista_materias;
        private Label label5;
        private ListBox Lista_professores_;
        private Label label6;
        private ComboBox Empregado_opc;
         private ComboBox Class_responsavel;
        private Label label7;
        private ComboBox Turno_class_responsavel;
        private Label label8;
        private Label label9;
        private Button inserir;
        private PictureBox pb_foto;
    }
 }