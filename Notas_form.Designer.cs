namespace projeto_form
{
    partial class Notas_form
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
            label6 = new Label();
            Numero_bimestre = new Label();
            Editar = new Button();
            Enviar_nota = new Button();
            Nome_aluno = new Label();
            Bimestre = new MaskedTextBox();
            Trabalhos = new MaskedTextBox();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label6.Location = new Point(286, 74);
            label6.Margin = new Padding(0);
            label6.Name = "label6";
            label6.Size = new Size(128, 21);
            label6.TabIndex = 132;
            label6.Text = "Pontos/trabalho";
            // 
            // Numero_bimestre
            // 
            Numero_bimestre.AutoSize = true;
            Numero_bimestre.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            Numero_bimestre.Location = new Point(26, 74);
            Numero_bimestre.Margin = new Padding(0);
            Numero_bimestre.Name = "Numero_bimestre";
            Numero_bimestre.Size = new Size(86, 21);
            Numero_bimestre.TabIndex = 125;
            Numero_bimestre.Text = "º bimestre";
            // 
            // Editar
            // 
            Editar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Editar.Location = new Point(189, 368);
            Editar.Name = "Editar";
            Editar.Size = new Size(143, 43);
            Editar.TabIndex = 147;
            Editar.Text = "Sair";
            Editar.UseVisualStyleBackColor = true;
            // 
            // Enviar_nota
            // 
            Enviar_nota.BackColor = Color.FromArgb(12, 124, 89);
            Enviar_nota.FlatStyle = FlatStyle.Flat;
            Enviar_nota.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Enviar_nota.Location = new Point(189, 286);
            Enviar_nota.Name = "Enviar_nota";
            Enviar_nota.Size = new Size(143, 43);
            Enviar_nota.TabIndex = 148;
            Enviar_nota.Text = "Enviar";
            Enviar_nota.UseVisualStyleBackColor = false;
            Enviar_nota.Click += Enviar_nota_Click;
            // 
            // Nome_aluno
            // 
            Nome_aluno.AutoSize = true;
            Nome_aluno.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            Nome_aluno.Location = new Point(26, 9);
            Nome_aluno.Margin = new Padding(0);
            Nome_aluno.Name = "Nome_aluno";
            Nome_aluno.Size = new Size(129, 21);
            Nome_aluno.TabIndex = 149;
            Nome_aluno.Text = "Nome_do_aluno";
            // 
            // Bimestre
            // 
            Bimestre.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Bimestre.Location = new Point(35, 141);
            Bimestre.Mask = "00";
            Bimestre.Name = "Bimestre";
            Bimestre.Size = new Size(141, 27);
            Bimestre.TabIndex = 150;
            // 
            // Trabalhos
            // 
            Trabalhos.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Trabalhos.Location = new Point(286, 141);
            Trabalhos.Mask = "00";
            Trabalhos.Name = "Trabalhos";
            Trabalhos.Size = new Size(141, 27);
            Trabalhos.TabIndex = 151;
            // 
            // Notas_form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(59, 178, 115);
            ClientSize = new Size(513, 463);
            Controls.Add(Trabalhos);
            Controls.Add(Bimestre);
            Controls.Add(Nome_aluno);
            Controls.Add(Enviar_nota);
            Controls.Add(Editar);
            Controls.Add(label6);
            Controls.Add(Numero_bimestre);
            Name = "Notas_form";
            Text = "Notas_form";
            Load += Notas_form_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label6;
        private Label Numero_bimestre;
        private TextBox Bimestre_nota;
        private TextBox Trabalhos_nota;
        private Button Editar;
        private Button Enviar_nota;
        private Label Nome_aluno;
        private MaskedTextBox Bimestre;
        private MaskedTextBox Trabalhos;
    }
}