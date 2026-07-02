namespace projeto_form
{
    partial class Curso_form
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
            lista = new ListBox();
            Adicionar = new Button();
            Sair = new Button();
            label1 = new Label();
            label2 = new Label();
            Curso_nome = new MaskedTextBox();
            SuspendLayout();
            // 
            // lista
            // 
            lista.Font = new Font("Yu Gothic", 15.75F);
            lista.FormattingEnabled = true;
            lista.ItemHeight = 27;
            lista.Location = new Point(54, 62);
            lista.Name = "lista";
            lista.Size = new Size(213, 112);
            lista.TabIndex = 0;
            // 
            // Adicionar
            // 
            Adicionar.BackColor = Color.FromArgb(12, 124, 89);
            Adicionar.FlatStyle = FlatStyle.Flat;
            Adicionar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Adicionar.Location = new Point(98, 362);
            Adicionar.Name = "Adicionar";
            Adicionar.Size = new Size(106, 43);
            Adicionar.TabIndex = 6;
            Adicionar.Text = "Enviar";
            Adicionar.UseVisualStyleBackColor = false;
            Adicionar.Click += Adicionar_Click;
            // 
            // Sair
            // 
            Sair.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Sair.Location = new Point(98, 441);
            Sair.Name = "Sair";
            Sair.Size = new Size(106, 43);
            Sair.TabIndex = 7;
            Sair.Text = "Cancelar";
            Sair.UseVisualStyleBackColor = true;
            Sair.Click += Sair_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(126, 207);
            label1.Name = "label1";
            label1.Size = new Size(55, 21);
            label1.TabIndex = 8;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(95, 18);
            label2.Name = "label2";
            label2.Size = new Size(109, 21);
            label2.TabIndex = 9;
            label2.Text = "Lista matérias";
            // 
            // Curso_nome
            // 
            Curso_nome.Font = new Font("Yu Gothic", 15.75F);
            Curso_nome.Location = new Point(54, 259);
            Curso_nome.Mask = ">LLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLLL";
            Curso_nome.Name = "Curso_nome";
            Curso_nome.Size = new Size(213, 41);
            Curso_nome.TabIndex = 10;
            // 
            // Curso_form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(59, 178, 115);
            ClientSize = new Size(314, 533);
            Controls.Add(Curso_nome);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Sair);
            Controls.Add(Adicionar);
            Controls.Add(lista);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximumSize = new Size(330, 572);
            Name = "Curso_form";
            Text = "Curso_form";
            Load += Curso_form_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lista;
        private Button Adicionar;
        private Button Sair;
        private Label label1;
        private Label label2;
        private MaskedTextBox Curso_nome;
    }
}