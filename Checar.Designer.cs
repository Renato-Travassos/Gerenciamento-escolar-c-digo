namespace projeto_form
{
    partial class Checar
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
            alunos_presente = new DataGridView();
            label1 = new Label();
            Professor_presente = new ComboBox();
            label2 = new Label();
            Nome = new TextBox();
            label3 = new Label();
            Adicionar = new Button();
            Sair = new Button();
            label4 = new Label();
            Lista_professores = new ComboBox();
            Confirmar_substituto = new Button();
            Confirmar = new Button();
            ((System.ComponentModel.ISupportInitialize)alunos_presente).BeginInit();
            SuspendLayout();
            // 
            // alunos_presente
            // 
            alunos_presente.AllowUserToAddRows = false;
            alunos_presente.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            alunos_presente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            alunos_presente.Location = new Point(521, 56);
            alunos_presente.MultiSelect = false;
            alunos_presente.Name = "alunos_presente";
            alunos_presente.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            alunos_presente.Size = new Size(643, 434);
            alunos_presente.TabIndex = 52;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(799, 19);
            label1.Name = "label1";
            label1.Size = new Size(94, 21);
            label1.TabIndex = 54;
            label1.Text = "Lista alunos";
            // 
            // Professor_presente
            // 
            Professor_presente.DropDownStyle = ComboBoxStyle.DropDownList;
            Professor_presente.FlatStyle = FlatStyle.Flat;
            Professor_presente.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            Professor_presente.FormattingEnabled = true;
            Professor_presente.Location = new Point(12, 247);
            Professor_presente.Name = "Professor_presente";
            Professor_presente.Size = new Size(192, 33);
            Professor_presente.TabIndex = 70;
            Professor_presente.SelectedIndexChanged += Professor_presente_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(12, 56);
            label2.Name = "label2";
            label2.Size = new Size(55, 21);
            label2.TabIndex = 72;
            label2.Text = "Nome";
            // 
            // Nome
            // 
            Nome.Font = new Font("Yu Gothic", 15.75F);
            Nome.Location = new Point(12, 123);
            Nome.Name = "Nome";
            Nome.Size = new Size(419, 41);
            Nome.TabIndex = 71;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(12, 196);
            label3.Name = "label3";
            label3.Size = new Size(74, 21);
            label3.TabIndex = 73;
            label3.Text = "Presente";
            // 
            // Adicionar
            // 
            Adicionar.BackColor = Color.FromArgb(245, 184, 46);
            Adicionar.Enabled = false;
            Adicionar.FlatStyle = FlatStyle.Flat;
            Adicionar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Adicionar.Location = new Point(727, 523);
            Adicionar.Name = "Adicionar";
            Adicionar.Size = new Size(106, 43);
            Adicionar.TabIndex = 74;
            Adicionar.Text = "Fazer check";
            Adicionar.UseVisualStyleBackColor = false;
            Adicionar.Click += Adicionar_Click;
            // 
            // Sair
            // 
            Sair.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Sair.Location = new Point(933, 523);
            Sair.Name = "Sair";
            Sair.Size = new Size(106, 43);
            Sair.TabIndex = 75;
            Sair.Text = "Sair";
            Sair.UseVisualStyleBackColor = true;
            Sair.Click += Sair_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label4.Location = new Point(12, 313);
            label4.Name = "label4";
            label4.Size = new Size(158, 21);
            label4.TabIndex = 77;
            label4.Text = "Professor substituto";
            label4.Visible = false;
            // 
            // Lista_professores
            // 
            Lista_professores.DropDownStyle = ComboBoxStyle.DropDownList;
            Lista_professores.FlatStyle = FlatStyle.Flat;
            Lista_professores.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            Lista_professores.FormattingEnabled = true;
            Lista_professores.Location = new Point(12, 364);
            Lista_professores.Name = "Lista_professores";
            Lista_professores.Size = new Size(192, 33);
            Lista_professores.TabIndex = 76;
            Lista_professores.Visible = false;
            // 
            // Confirmar_substituto
            // 
            Confirmar_substituto.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Confirmar_substituto.Location = new Point(12, 437);
            Confirmar_substituto.Name = "Confirmar_substituto";
            Confirmar_substituto.Size = new Size(192, 43);
            Confirmar_substituto.TabIndex = 78;
            Confirmar_substituto.Text = "Confirmar substituto";
            Confirmar_substituto.UseVisualStyleBackColor = true;
            Confirmar_substituto.Visible = false;
            Confirmar_substituto.Click += Confirmar_substituto_Click;
            // 
            // Confirmar
            // 
            Confirmar.BackColor = Color.FromArgb(70, 204, 113);
            Confirmar.Enabled = false;
            Confirmar.FlatStyle = FlatStyle.Flat;
            Confirmar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Confirmar.Location = new Point(548, 523);
            Confirmar.Name = "Confirmar";
            Confirmar.Size = new Size(106, 43);
            Confirmar.TabIndex = 79;
            Confirmar.Text = "Confirmar";
            Confirmar.UseVisualStyleBackColor = false;
            Confirmar.Click += Confirmar_Click;
            // 
            // Checar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(59, 178, 115);
            ClientSize = new Size(1204, 641);
            Controls.Add(Confirmar);
            Controls.Add(Confirmar_substituto);
            Controls.Add(label4);
            Controls.Add(Lista_professores);
            Controls.Add(Sair);
            Controls.Add(Adicionar);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Nome);
            Controls.Add(Professor_presente);
            Controls.Add(label1);
            Controls.Add(alunos_presente);
            Name = "Checar";
            Text = "Checar";
            Load += Checar_Load;
            ((System.ComponentModel.ISupportInitialize)alunos_presente).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public DataGridView alunos_presente;
        private Label label1;
        private ComboBox Professor_presente;
        private Label label2;
        private TextBox Nome;
        private Label label3;
        private Button Adicionar;
        private Button Sair;
        private Label label4;
        private ComboBox Lista_professores;
        private Button Confirmar_substituto;
        private Button Confirmar;
    }
}