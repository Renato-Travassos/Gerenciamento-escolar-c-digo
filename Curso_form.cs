using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projeto_form
{
    public partial class Curso_form : Form
    {
        Cursos curso;
        private string nome;
        private string id;
        private int index;
        private int item_selecionado;
        private bool editar;
        public Curso_form(Cursos curso, string[] curso_infor, bool edit)
        {
            InitializeComponent();
            this.curso = curso;
            if (edit)
            {
               nome =curso_infor[0];
                id = curso_infor[1];
                Curso_nome.Text = nome;
                editar=true;
            }
        }

        private void Carregar_tabela()
        {

            lista.Items.Clear();                        
            string query = "SELECT nome_curso FROM cursos";
            DataTable dt = Banco.dql(query);
            foreach (DataRow dr in dt.Rows)
            {
                lista.Items.Add(dr[0]);
            }
            if (editar)
            {
                int item_selecionado = lista.FindString(nome);
                lista.SelectedIndex = item_selecionado;
            }
        }

        private void Adicionar_Click(object sender, EventArgs e)
        {

            string query = "SELECT * FROM cursos WHERE nome_curso = '%" + Curso_nome.Text.ToString().Trim() + "%'";

            var resultado = Banco.dql(query);



            if (Curso_nome.Text.Trim().ToString().Length < 2)
            {
                MessageBox.Show("O curso deve conter ao menos 2 caracteres");
                return;
            }
            else if (resultado.Rows.Count == 1)
            {
                MessageBox.Show("Não pode adicionar um curso já existente");
                return;
            }
            else
            {
                DataTable dataTable = (DataTable)curso.tabela_cursos.DataSource;

                if (editar)
                {       
                    query = $@"UPDATE cursos SET nome_curso = '{Curso_nome.Text.ToString().Trim()}' WHERE id_curso = {id};";
                    Banco.dml(query);
                    dataTable.Rows[index]["nome_curso"] = Curso_nome.Text.Trim();
                    return;
                }
                else
                {
                    query = $@"INSERT INTO cursos (nome_curso) VALUES ('{Curso_nome.Text.ToString().Trim()}')";
                    Banco.dml(query);
                    var id = Banco.dql("SELECT id_curso FROM cursos ORDER BY id_curso DESC LIMIT 1;");
                    DataRow newRow = dataTable.NewRow();
                    newRow["nome_curso"] = Curso_nome.Text.ToString().Trim();
                    newRow["id_curso"] = id.Rows[0]["id_curso"];
                    dataTable.Rows.Add(newRow);
                }
                Carregar_tabela();
                Curso_nome.Clear();
            }

        }

        private void Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Curso_form_Load(object sender, EventArgs e)
        {
            Carregar_tabela();
        }
    }
}
