namespace projeto_form
{
    partial class Alunos_gestao_form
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
            label1 = new Label();
            Classe_aluno = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            Turno = new ComboBox();
            Sair = new Button();
            Enviar = new Button();
            Nome = new MaskedTextBox();
            label4 = new Label();
            Dependecia_ = new ComboBox();
            inserir = new Button();
            pb_foto = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pb_foto).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(41, 29);
            label1.Name = "label1";
            label1.Size = new Size(55, 21);
            label1.TabIndex = 49;
            label1.Text = "Nome";
            // 
            // Classe_aluno
            // 
            Classe_aluno.BackColor = SystemColors.ControlLightLight;
            Classe_aluno.DropDownStyle = ComboBoxStyle.DropDownList;
            Classe_aluno.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            Classe_aluno.ForeColor = SystemColors.MenuText;
            Classe_aluno.FormattingEnabled = true;
            Classe_aluno.Location = new Point(41, 182);
            Classe_aluno.Name = "Classe_aluno";
            Classe_aluno.Size = new Size(223, 33);
            Classe_aluno.TabIndex = 50;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(41, 141);
            label2.Name = "label2";
            label2.Size = new Size(55, 21);
            label2.TabIndex = 51;
            label2.Text = "Classe";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(41, 244);
            label3.Name = "label3";
            label3.Size = new Size(52, 21);
            label3.TabIndex = 53;
            label3.Text = "Turno";
            // 
            // Turno
            // 
            Turno.BackColor = SystemColors.ControlLightLight;
            Turno.DropDownStyle = ComboBoxStyle.DropDownList;
            Turno.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            Turno.ForeColor = SystemColors.MenuText;
            Turno.FormattingEnabled = true;
            Turno.Location = new Point(41, 285);
            Turno.Name = "Turno";
            Turno.Size = new Size(223, 33);
            Turno.TabIndex = 52;
            // 
            // Sair
            // 
            Sair.BackColor = Color.FromArgb(231, 76, 60);
            Sair.FlatStyle = FlatStyle.Flat;
            Sair.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Sair.Location = new Point(162, 558);
            Sair.Name = "Sair";
            Sair.Size = new Size(221, 43);
            Sair.TabIndex = 66;
            Sair.Text = "Sair";
            Sair.UseVisualStyleBackColor = false;
            Sair.Click += Sair_Click;
            // 
            // Enviar
            // 
            Enviar.BackColor = Color.FromArgb(46, 204, 113);
            Enviar.FlatStyle = FlatStyle.Flat;
            Enviar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Enviar.Location = new Point(162, 473);
            Enviar.Name = "Enviar";
            Enviar.Size = new Size(221, 43);
            Enviar.TabIndex = 67;
            Enviar.Text = "enviar";
            Enviar.UseVisualStyleBackColor = false;
            Enviar.Click += Enviar_Click;
            // 
            // Nome
            // 
            Nome.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            Nome.Location = new Point(41, 85);
            Nome.Mask = ">LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL";
            Nome.Name = "Nome";
            Nome.Size = new Size(358, 33);
            Nome.TabIndex = 68;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label4.Location = new Point(41, 341);
            label4.Name = "label4";
            label4.Size = new Size(106, 21);
            label4.TabIndex = 70;
            label4.Text = "Dependência";
            // 
            // Dependecia_
            // 
            Dependecia_.BackColor = SystemColors.ControlLightLight;
            Dependecia_.DropDownStyle = ComboBoxStyle.DropDownList;
            Dependecia_.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            Dependecia_.ForeColor = SystemColors.MenuText;
            Dependecia_.FormattingEnabled = true;
            Dependecia_.Location = new Point(41, 398);
            Dependecia_.Name = "Dependecia_";
            Dependecia_.Size = new Size(223, 33);
            Dependecia_.TabIndex = 71;
            // 
            // inserir
            // 
            inserir.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            inserir.Location = new Point(345, 368);
            inserir.Name = "inserir";
            inserir.Size = new Size(134, 46);
            inserir.TabIndex = 92;
            inserir.Text = "foto";
            inserir.Click += inserir_Click;
            // 
            // pb_foto
            // 
            pb_foto.BorderStyle = BorderStyle.FixedSingle;
            pb_foto.ErrorImage = Properties.Resources.aluno_foto_default;
            pb_foto.Location = new Point(335, 141);
            pb_foto.Name = "pb_foto";
            pb_foto.Size = new Size(153, 191);
            pb_foto.SizeMode = PictureBoxSizeMode.StretchImage;
            pb_foto.TabIndex = 91;
            pb_foto.TabStop = false;
            // 
            // Alunos_gestao_form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(59, 178, 115);
            ClientSize = new Size(519, 653);
            Controls.Add(inserir);
            Controls.Add(pb_foto);
            Controls.Add(Dependecia_);
            Controls.Add(label4);
            Controls.Add(Nome);
            Controls.Add(Enviar);
            Controls.Add(Sair);
            Controls.Add(label3);
            Controls.Add(Turno);
            Controls.Add(label2);
            Controls.Add(Classe_aluno);
            Controls.Add(label1);
            MaximumSize = new Size(535, 692);
            MinimumSize = new Size(535, 692);
            Name = "Alunos_gestao_form";
            Text = "Alunos_gestao";
            Load += Alunos_gestao_form_Load;
            ((System.ComponentModel.ISupportInitialize)pb_foto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox Classe_aluno;
        private Label label2;
        private Label label3;
        private ComboBox Turno;
        private Button Sair;
        private Button Enviar;
        private MaskedTextBox Nome;
        private Label label4;
        private ComboBox Dependecia_;
        private Button inserir;
        private PictureBox pb_foto;
    }
}