namespace projeto_form
{
    partial class Classecs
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
            Adicionar = new Button();
            Sair = new Button();
            lista_classes = new ListBox();
            Classe_nome = new MaskedTextBox();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            Editar = new Button();
            Deletar = new Button();
            Impressao_ = new Button();
            SuspendLayout();
            // 
            // Adicionar
            // 
            Adicionar.BackColor = Color.FromArgb(12, 124, 89);
            Adicionar.FlatStyle = FlatStyle.Flat;
            Adicionar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Adicionar.Location = new Point(127, 407);
            Adicionar.Name = "Adicionar";
            Adicionar.Size = new Size(106, 43);
            Adicionar.TabIndex = 52;
            Adicionar.Text = "Adicionar";
            Adicionar.UseVisualStyleBackColor = false;
            Adicionar.Click += Adicionar_Click;
            // 
            // Sair
            // 
            Sair.BackColor = Color.White;
            Sair.FlatStyle = FlatStyle.Flat;
            Sair.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Sair.Location = new Point(127, 482);
            Sair.Name = "Sair";
            Sair.Size = new Size(106, 43);
            Sair.TabIndex = 53;
            Sair.Text = "Sair";
            Sair.UseVisualStyleBackColor = false;
            Sair.Click += Sair_Click;
            // 
            // lista_classes
            // 
            lista_classes.Font = new Font("Yu Gothic", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lista_classes.FormattingEnabled = true;
            lista_classes.ItemHeight = 35;
            lista_classes.Location = new Point(118, 34);
            lista_classes.Name = "lista_classes";
            lista_classes.Size = new Size(259, 109);
            lista_classes.TabIndex = 54;
            // 
            // Classe_nome
            // 
            Classe_nome.Font = new Font("Segoe UI", 12F);
            Classe_nome.Location = new Point(118, 311);
            Classe_nome.Mask = ">L-0";
            Classe_nome.Name = "Classe_nome";
            Classe_nome.Size = new Size(237, 29);
            Classe_nome.TabIndex = 55;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(118, 166);
            label2.Name = "label2";
            label2.Size = new Size(73, 21);
            label2.TabIndex = 56;
            label2.Text = "Exemplo";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonHighlight;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(118, 208);
            label1.Name = "label1";
            label1.Size = new Size(149, 21);
            label1.TabIndex = 57;
            label1.Text = "Letra-número / Z-3";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(207, 258);
            label3.Name = "label3";
            label3.Size = new Size(55, 21);
            label3.TabIndex = 58;
            label3.Text = "Classe";
            // 
            // Editar
            // 
            Editar.BackColor = Color.FromArgb(245, 184, 46);
            Editar.FlatStyle = FlatStyle.Flat;
            Editar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Editar.Location = new Point(249, 407);
            Editar.Name = "Editar";
            Editar.Size = new Size(106, 43);
            Editar.TabIndex = 59;
            Editar.Text = "Editar";
            Editar.UseVisualStyleBackColor = false;
            Editar.Click += Editar_Click;
            // 
            // Deletar
            // 
            Deletar.BackColor = Color.FromArgb(219, 50, 77);
            Deletar.FlatStyle = FlatStyle.Flat;
            Deletar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Deletar.Location = new Point(254, 482);
            Deletar.Name = "Deletar";
            Deletar.Size = new Size(106, 43);
            Deletar.TabIndex = 60;
            Deletar.Text = "Deletar";
            Deletar.UseVisualStyleBackColor = false;
            Deletar.Click += Deletar_Click;
            // 
            // Impressao_
            // 
            Impressao_.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Impressao_.Location = new Point(358, 183);
            Impressao_.Name = "Impressao_";
            Impressao_.Size = new Size(96, 46);
            Impressao_.TabIndex = 61;
            Impressao_.Text = "Impressão";
            Impressao_.Click += Impressao__Click;
            // 
            // Classecs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(59, 178, 115);
            ClientSize = new Size(466, 564);
            Controls.Add(Impressao_);
            Controls.Add(Deletar);
            Controls.Add(Editar);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(Classe_nome);
            Controls.Add(lista_classes);
            Controls.Add(Sair);
            Controls.Add(Adicionar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "Classecs";
            Text = "Classecs";
            Load += Classecs_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Adicionar;
        private Button Sair;
        private ListBox lista_classes;
        private MaskedTextBox Classe_nome;
        private Label label2;
        private Label label1;
        private Label label3;
        private Button Editar;
        private Button Deletar;
        private Button Impressao_;
    }
}