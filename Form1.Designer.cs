namespace projeto_form
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            contextMenuStrip1 = new ContextMenuStrip(components);
            menuStrip1 = new MenuStrip();
            professoresToolStripMenuItem = new ToolStripMenuItem();
            gestãoProfessoresToolStripMenuItem = new ToolStripMenuItem();
            alunosToolStripMenuItem = new ToolStripMenuItem();
            alunosGestãoToolStripMenuItem = new ToolStripMenuItem();
            escolaToolStripMenuItem = new ToolStripMenuItem();
            cursosToolStripMenuItem = new ToolStripMenuItem();
            classesToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { professoresToolStripMenuItem, alunosToolStripMenuItem, escolaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1090, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // professoresToolStripMenuItem
            // 
            professoresToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gestãoProfessoresToolStripMenuItem });
            professoresToolStripMenuItem.Name = "professoresToolStripMenuItem";
            professoresToolStripMenuItem.Size = new Size(79, 20);
            professoresToolStripMenuItem.Text = "Professores";
            professoresToolStripMenuItem.Click += professoresToolStripMenuItem_Click;
            // 
            // gestãoProfessoresToolStripMenuItem
            // 
            gestãoProfessoresToolStripMenuItem.Name = "gestãoProfessoresToolStripMenuItem";
            gestãoProfessoresToolStripMenuItem.Size = new Size(173, 22);
            gestãoProfessoresToolStripMenuItem.Text = "Gestão professores";
            gestãoProfessoresToolStripMenuItem.Click += gestãoProfessoresToolStripMenuItem_Click;
            // 
            // alunosToolStripMenuItem
            // 
            alunosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { alunosGestãoToolStripMenuItem });
            alunosToolStripMenuItem.Name = "alunosToolStripMenuItem";
            alunosToolStripMenuItem.Size = new Size(56, 20);
            alunosToolStripMenuItem.Text = "Alunos";
            // 
            // alunosGestãoToolStripMenuItem
            // 
            alunosGestãoToolStripMenuItem.Name = "alunosGestãoToolStripMenuItem";
            alunosGestãoToolStripMenuItem.Size = new Size(149, 22);
            alunosGestãoToolStripMenuItem.Text = "Alunos gestão";
            alunosGestãoToolStripMenuItem.Click += alunosGestãoToolStripMenuItem_Click;
            // 
            // escolaToolStripMenuItem
            // 
            escolaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cursosToolStripMenuItem, classesToolStripMenuItem });
            escolaToolStripMenuItem.Name = "escolaToolStripMenuItem";
            escolaToolStripMenuItem.Size = new Size(52, 20);
            escolaToolStripMenuItem.Text = "Escola";
            // 
            // cursosToolStripMenuItem
            // 
            cursosToolStripMenuItem.Name = "cursosToolStripMenuItem";
            cursosToolStripMenuItem.Size = new Size(112, 22);
            cursosToolStripMenuItem.Text = "Cursos";
            cursosToolStripMenuItem.Click += cursosToolStripMenuItem_Click;
            // 
            // classesToolStripMenuItem
            // 
            classesToolStripMenuItem.Name = "classesToolStripMenuItem";
            classesToolStripMenuItem.Size = new Size(112, 22);
            classesToolStripMenuItem.Text = "Classes";
            classesToolStripMenuItem.Click += classesToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(1090, 593);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem professoresToolStripMenuItem;
        private ToolStripMenuItem alunosToolStripMenuItem;
        private ToolStripMenuItem escolaToolStripMenuItem;
        private ToolStripMenuItem cursosToolStripMenuItem;
        private ToolStripMenuItem gestãoProfessoresToolStripMenuItem;
        private ToolStripMenuItem classesToolStripMenuItem;
        private ToolStripMenuItem alunosGestãoToolStripMenuItem;
    }
}
