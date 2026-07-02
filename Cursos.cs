using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.UniversalAccessibility.Drawing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projeto_form
{
    public partial class Cursos : Form
    {
        Curso_form curso_Form;
        Imprimir_ imprimir;
        public Cursos()
        {
            InitializeComponent();
        }
        public void Carregar()
        {
            string query = @"select * from cursos";
            tabela_cursos.DataSource = Banco.dql(query);

        }
        private void Adicionar_Click(object sender, EventArgs e)
        {
            Curso_form curso_Form = new Curso_form(this, null, false);
            curso_Form.ShowDialog();
        }

        private void Editar_Click(object sender, EventArgs e)
        {
            int cont_linhas = tabela_cursos.RowCount;
            if (cont_linhas < 1)
            {
                MessageBox.Show("nenhum foi selecionado");
                return;
            }
            string nome_curso = Nome.Text.ToString();
            string id_curso = Id_curso.Text.ToString();
            string linha = tabela_cursos.SelectedRows[0].Index.ToString();
            Curso_form curso_Form = new Curso_form(this, [nome_curso, id_curso, linha], true);
            curso_Form.ShowDialog();
        }

        private void Deletar_Click(object sender, EventArgs e)
        {
            int cont_linhas = tabela_cursos.RowCount;

            if (cont_linhas < 1)
            {
                MessageBox.Show("nenhum foi selecionado");
                return;
            }
            int linha = tabela_cursos.SelectedRows[0].Index;
            DialogResult res = MessageBox.Show("excluir mesmo?", "confirmar", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                string query = @"DELETE FROM cursos WHERE id_curso =" + Id_curso.Text.ToString();
                Banco.dml(query);
                Carregar();
            }
        }

        private void Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tabela_cursos_SelectionChanged(object sender, EventArgs e)
        {
            DataGridView dev = (DataGridView)sender;
            int contlinhas = dev.SelectedRows.Count;
            if (contlinhas > 0)
            {
                DataTable dt = new DataTable();
                Id_curso.Text = dev.SelectedRows[0].Cells[0].Value.ToString();
                Nome.Text = dev.SelectedRows[0].Cells[1].Value.ToString();
            }
        }

        private void Cursos_Load(object sender, EventArgs e)
        {
            Carregar();
        }

        private void Pesquisa_Click(object sender, EventArgs e)
        {
            string query = $@"SELECT * FROM cursos WHERE nome_curso LIKE '%{Busca.Text.ToString().ToUpper().Trim()}%'";
            tabela_cursos.DataSource = Banco.dql(query);
        }

        private void Atualizar_Click(object sender, EventArgs e)
        {
            Carregar();
        }

        private void Impressao__Click(object sender, EventArgs e)
        {

            Imprimir_ imprimir = new Imprimir_((DataTable)tabela_cursos.DataSource);
            imprimir.Show();
        }
    }
}
