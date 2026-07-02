namespace projeto_form
{
    partial class Imprimir_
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
            tabela_colunas_selecionada = new CheckedListBox();
            Estilo_fonte = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            Tamanho_folha = new ComboBox();
            label4 = new Label();
            Nome_pdf = new TextBox();
            label5 = new Label();
            Tamanho_fonte = new NumericUpDown();
            Cancelar = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)Tamanho_fonte).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label1.Location = new Point(537, 44);
            label1.Name = "label1";
            label1.Size = new Size(67, 21);
            label1.TabIndex = 16;
            label1.Text = "Colunas";
            // 
            // tabela_colunas_selecionada
            // 
            tabela_colunas_selecionada.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            tabela_colunas_selecionada.FormattingEnabled = true;
            tabela_colunas_selecionada.Location = new Point(537, 93);
            tabela_colunas_selecionada.Name = "tabela_colunas_selecionada";
            tabela_colunas_selecionada.Size = new Size(391, 274);
            tabela_colunas_selecionada.TabIndex = 17;
            // 
            // Estilo_fonte
            // 
            Estilo_fonte.DropDownStyle = ComboBoxStyle.DropDownList;
            Estilo_fonte.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            Estilo_fonte.FormattingEnabled = true;
            Estilo_fonte.Items.AddRange(new object[] { "Arial", "Arial Black", "Courier", "Courier New", "Georgia", "Lucida Console", "Times New Roman", "Verdana" });
            Estilo_fonte.Location = new Point(27, 77);
            Estilo_fonte.Name = "Estilo_fonte";
            Estilo_fonte.Size = new Size(213, 33);
            Estilo_fonte.TabIndex = 18;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label2.Location = new Point(27, 30);
            label2.Name = "label2";
            label2.Size = new Size(93, 21);
            label2.TabIndex = 19;
            label2.Text = "Estilo fonte";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label3.Location = new Point(27, 140);
            label3.Name = "label3";
            label3.Size = new Size(116, 21);
            label3.TabIndex = 21;
            label3.Text = "Tamanho folha";
            // 
            // Tamanho_folha
            // 
            Tamanho_folha.DropDownStyle = ComboBoxStyle.DropDownList;
            Tamanho_folha.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            Tamanho_folha.FormattingEnabled = true;
            Tamanho_folha.Items.AddRange(new object[] { "A4", "A3", "A5", "Letter", "Legal", "Tabloid", "Folio", "Quarto" });
            Tamanho_folha.Location = new Point(27, 203);
            Tamanho_folha.Name = "Tamanho_folha";
            Tamanho_folha.Size = new Size(213, 33);
            Tamanho_folha.TabIndex = 22;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label4.Location = new Point(27, 281);
            label4.Name = "label4";
            label4.Size = new Size(156, 21);
            label4.TabIndex = 23;
            label4.Text = "Nome da impressão";
            // 
            // Nome_pdf
            // 
            Nome_pdf.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            Nome_pdf.Location = new Point(27, 332);
            Nome_pdf.Name = "Nome_pdf";
            Nome_pdf.Size = new Size(213, 32);
            Nome_pdf.TabIndex = 24;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            label5.Location = new Point(270, 30);
            label5.Name = "label5";
            label5.Size = new Size(119, 21);
            label5.TabIndex = 25;
            label5.Text = "Tamanho fonte";
            // 
            // Tamanho_fonte
            // 
            Tamanho_fonte.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            Tamanho_fonte.Location = new Point(270, 78);
            Tamanho_fonte.Name = "Tamanho_fonte";
            Tamanho_fonte.Size = new Size(166, 33);
            Tamanho_fonte.TabIndex = 153;
            // 
            // Cancelar
            // 
            Cancelar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cancelar.Location = new Point(435, 402);
            Cancelar.Name = "Cancelar";
            Cancelar.Size = new Size(108, 48);
            Cancelar.TabIndex = 154;
            Cancelar.Text = "Cancelar";
            Cancelar.Click += Cancelar_Click_1;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(597, 402);
            button1.Name = "button1";
            button1.Size = new Size(108, 48);
            button1.TabIndex = 155;
            button1.Text = "Imprimir";
            button1.Click += button1_Click;
            // 
            // Imprimir_
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(961, 613);
            Controls.Add(button1);
            Controls.Add(Cancelar);
            Controls.Add(Tamanho_fonte);
            Controls.Add(label5);
            Controls.Add(Nome_pdf);
            Controls.Add(label4);
            Controls.Add(Tamanho_folha);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Estilo_fonte);
            Controls.Add(tabela_colunas_selecionada);
            Controls.Add(label1);
            Name = "Imprimir_";
            Load += Imprimir__Load;
            ((System.ComponentModel.ISupportInitialize)Tamanho_fonte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private CheckedListBox tabela_colunas_selecionada;
        private ComboBox Estilo_fonte;
        private Label label2;
        private Label label3;
        private ComboBox Tamanho_folha;
        private Label label4;
        private TextBox Nome_pdf;
        private Label label5;
        private NumericUpDown Tamanho_fonte;
        private Button Cancelar;
        private Button button1;
    }
}