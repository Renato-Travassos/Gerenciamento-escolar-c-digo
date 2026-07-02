using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace projeto_form
{
    public partial class Gestao_professores : Form
    {
        private string id_professor;
        private string classe_professor;
        Gestao_professores_form gestao_Professores_form;
        Horario_professor horario_Professor;
        Consultor_de_notas consultar_Notas;
        public Gestao_professores()
        {
            InitializeComponent();
        }
        public void Carregar_tabela()
        {
            Empregado_opc.Items.Clear();
            Empregado_opc.Items.AddRange(["não", "sim", "os dois"]);
            string query = @"SELECT id_professor,nome,cpf,materia_nome,numero,email,empregado,COALESCE(nome_classe,'nulo') as responsavel_classe,turno_classe_responsavel,foto_professor
FROM professores
  left  join classe on classe.id_class=professores.responsavel_classe
order by nome ";
            tabela_professores.DataSource = Banco.dql(query);
            tabela_professores.Columns["foto_professor"].Visible = false;
        }

        private void Gestao_professores_Load(object sender, EventArgs e)
        {
            Carregar_tabela();
        }

        private void Adicionar_Click(object sender, EventArgs e)
        {
            if (Responsavel_classe.Text=="nulo")
            {
                MessageBox.Show("classe nula não pode marcar aulas");
                return;
            }

            Gestao_professores_form gestao_Professores_form = new Gestao_professores_form(this, null, false);
            gestao_Professores_form.ShowDialog();
        }

        private void Editar_Click(object sender, EventArgs e)
        {
            int cont_linhas = tabela_professores.RowCount;

            if (cont_linhas < 1)
            {
                MessageBox.Show("nenhum foi selecionado");
                return;
            }
            string nome = Nome.Text.ToString();
            string id_professor = tabela_professores.SelectedRows[0].Cells[0].Value.ToString();
            string cpf_professor = Cpf.Text.ToString();
            string materia_professor = Materia.Text.ToString();
            string email_professor = Email.Text.ToString();
            string numero_professor = Numero.Text.ToString();
            string linha = tabela_professores.SelectedRows[0].Index.ToString();
            int empregado = !string.IsNullOrEmpty(tabela_professores.SelectedRows[0].Cells[6].Value?.ToString()) ? 1 : 0;
            string classe_responsavel = Responsavel_classe.Text.ToString();
            string classe_turno = Turno_responsavel_classe.Text.ToString();
            string foto= tabela_professores.SelectedRows[0].Cells[9].Value.ToString();
            Gestao_professores_form gestao_Professores_form = new Gestao_professores_form(this, [nome, id_professor, cpf_professor, materia_professor, email_professor, numero_professor, linha, empregado.ToString(), classe_responsavel, classe_turno,foto], true);
            gestao_Professores_form.ShowDialog();

        }

        private void Deletar_Click(object sender, EventArgs e)
        {
            int cont_linhas = tabela_professores.RowCount;

            if (cont_linhas < 1)
            {
                MessageBox.Show("nenhum foi selecionado");
                return;
            }
            int linha = tabela_professores.SelectedRows[0].Index;
            long id_professor = Convert.ToInt64(tabela_professores.SelectedRows[0].Cells[0].Value);
            DialogResult res = MessageBox.Show("excluir mesmo?", "confirmar", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                string query = $@" BEGIN TRANSACTION; DELETE FROM Horario_aula WHERE professor_responsavel = '{id_professor}';
 DELETE FROM professores WHERE id_professor = '{id_professor}';COMMIT;";
                Banco.dml(query);
                Carregar_tabela();
            }
        }

        private void Horario_Click(object sender, EventArgs e)
        {
            var dev = tabela_professores.Rows.Count;
            int contlinhas = dev;
            
            if (contlinhas > 0)
            {

                if (Responsavel_classe.Text == "nulo")
                {
                    MessageBox.Show("classe nula não pode marcar aulas");
                    return;
                }

                string id_professor = tabela_professores.SelectedRows[0].Cells[0].Value.ToString();
                string nome_professor = tabela_professores.SelectedRows[0].Cells[1].Value.ToString();
                string id_materia = tabela_professores.SelectedRows[0].Cells[3].Value.ToString();
                string materia_nome = Materia.Text;
                string foto = tabela_professores.SelectedRows[0].Cells[9].Value.ToString();
                Horario_professor horario_Professor = new Horario_professor([id_professor, nome_professor, id_materia, materia_nome,foto]);
                horario_Professor.ShowDialog();
                return;
            }
            MessageBox.Show("está vazio");
        }

        private void Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void Pesquisa_Click(object sender, EventArgs e)
        {
            string search = $@"SELECT 
    id_professor,
    nome,
    cpf,
    materia_nome,
    numero,
    email,
    empregado,
    COALESCE(classe.nome_classe, 'nulo') AS responsavel_classe,
    turno_classe_responsavel
FROM professores
LEFT JOIN classe ON classe.id_class = professores.responsavel_classe
WHERE 
    nome LIKE '%' || '{Busca.Text.Trim()}' || '%' 
   AND empregado= COALESCE(NULLIF('{Empregado_opc.SelectedIndex}', ''), empregado) OR '{Empregado_opc.Text}' = 'os dois'
    AND (
        turno_classe_responsavel = COALESCE(NULLIF('{Turno_filtro.Text}', ''), turno_classe_responsavel) 
        OR '{Turno_filtro.Text}' = 'todos'
    ) 

order by nome";
            tabela_professores.DataSource = Banco.dql(search);
        }

        private void tabela_professores_SelectionChanged_1(object sender, EventArgs e)
        {
            DataGridView dev = (DataGridView)sender;
            int contlinhas = dev.SelectedRows.Count;
            if (contlinhas > 0)
            {
                DataTable dt = new DataTable();
                Nome.Text = dev.SelectedRows[0].Cells[1].Value.ToString();
                Cpf.Text = dev.SelectedRows[0].Cells[2].Value.ToString();
                Materia.Text = dev.SelectedRows[0].Cells[3].Value.ToString();
                Numero.Text = dev.SelectedRows[0].Cells[4].Value.ToString();
                Email.Text = dev.SelectedRows[0].Cells[5].Value.ToString();
                CLT.Text = dev.SelectedRows[0].Cells[6].Value.ToString();
                Responsavel_classe.Text = dev.SelectedRows[0].Cells[7].Value.ToString();
                Turno_responsavel_classe.Text = dev.SelectedRows[0].Cells[8].Value.ToString();
                pb_foto.ImageLocation = dev.SelectedRows[0].Cells[9].Value.ToString();
            }
        }

        private void Consultar_notas_Click(object sender, EventArgs e)
        {
            int cont_linhas = tabela_professores.RowCount;
            if (Responsavel_classe.Text == "nulo")
            {
                MessageBox.Show("classe nula não pode lançar notas");
                return;
            }
            if (cont_linhas > 0)
            {
                DataTable id_class_search = Banco.dql($@"select id_class from classe where nome_classe='{Responsavel_classe.Text}'");
                string materia = Materia.Text;
                string turno = Turno_responsavel_classe.Text;
                string classe = Responsavel_classe.Text;
                if (id_class_search.Rows.Count > 0 && turno != "Nenhum")
                {
                    consultar_Notas = new Consultor_de_notas([id_professor, classe, turno, materia]);
                    consultar_Notas.Show();
                    return;

                }
                MessageBox.Show("necessita ser responsável por alguma classe e turno para lançar e checar notas");
                return;
            }
            MessageBox.Show("nenhum selecionado");
        }

        private void Resetar_Click(object sender, EventArgs e)
        {
            string query = @"SELECT id_professor,nome,cpf,materia_nome,numero,email,empregado,COALESCE(nome_classe,'nulo') as responsavel_classe,turno_classe_responsavel
FROM professores
  left  join classe on classe.id_class=professores.responsavel_classe
order by nome ";
            tabela_professores.DataSource = Banco.dql(query);
        }

       

        private void Impressao__Click_1(object sender, EventArgs e)
        {
            Imprimir_ imprimir = new Imprimir_((DataTable)tabela_professores.DataSource);
            imprimir.Show();
        }
    }
}
