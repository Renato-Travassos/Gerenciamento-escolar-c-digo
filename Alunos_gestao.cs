using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static projeto_form.Checar;
using System.IO;
using System.IO; 

namespace projeto_form
{

    public partial class tabela_alunos : Form
    {
        Alunos_gestao_form alunos_Gestao;
        bool cancelar = false;
        string id_aluno;
        int dependencia;
        public tabela_alunos()
        {
            InitializeComponent();
        }

        private void Carregar()
        {
            Turno_filtro.Items.Clear();
            Classe_filtro.Items.Clear();
            List<string> Turnos = new List<string> { "todos os turnos", "manhã", "tarde", "noite" };


            Turno_filtro.Items.AddRange(Turnos.ToArray());

            DataTable classes = Banco.dql("SELECT nome_classe FROM classe");

            Classe_filtro.Items.Add("todos");

            foreach (DataRow row in classes.Rows)
            {
                Classe_filtro.Items.Add(row["nome_classe"].ToString());
            }


            string query = @"SELECT alunos.id_aluno,alunos.nome,alunos.dependencia,coalesce(classe.nome_classe,'sem classe ') as classe,alunos.turno,alunos.numero_chamada as n_chamada,foto_aluno 
           from alunos left join classe on classe.id_class=alunos.classe  order by alunos.classe,alunos.turno,n_chamada";
            tabela_alunos_.DataSource = Banco.dql(query);

            tabela_alunos_.Columns["nome"].Width = 320;
            tabela_alunos_.Columns["foto_aluno"].Visible = false;

        }
        private void Adicionar_Click(object sender, EventArgs e)
        {
            alunos_Gestao = new Alunos_gestao_form(this, null, false);
            alunos_Gestao.Show();
        }

        private void Editar_Click(object sender, EventArgs e)
        {
            int cont_linhas = tabela_alunos_.RowCount;

            if (cont_linhas < 1)
            {
                MessageBox.Show("nenhum foi selecionado");
                return;
            }
            string nome = Nome.Text.ToString().Trim();
            string classe = Classe.Text.ToString();
            string turno = Turno_aula.Text.ToString();
            string index = tabela_alunos_.SelectedRows[0].Index.ToString();
            string foto = pb_foto.ImageLocation;
            alunos_Gestao = new Alunos_gestao_form(this, [id_aluno, nome, classe, turno, dependencia.ToString(), index, foto], true);
            alunos_Gestao.Show();
        }

        private void Deletar_Click(object sender, EventArgs e)
        {
            int cont_linhas = tabela_alunos_.RowCount;

            if (cont_linhas < 1)
            {
                MessageBox.Show("nenhum foi selecionado");
                return;
            }
            DialogResult res = MessageBox.Show("excluir mesmo?", "confirmar", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                if (File.Exists(pb_foto.ImageLocation))
                {
                    File.Delete(pb_foto.ImageLocation);
                }

                string query = $@"DELETE FROM alunos WHERE id_aluno = '{id_aluno}'
 
";
                Banco.dml(query);
                Banco.dml($@"

 WITH classe_pesquisa as (
SELECT id_class from classe where nome_classe='{Classe.Text.ToString()}'

),Numeracao AS (
   
    SELECT id_aluno, 
           ROW_NUMBER() OVER (ORDER BY id_aluno) AS novo_numero_chamada
    FROM alunos
    WHERE classe = (select id_class from classe_pesquisa) and alunos.turno='{Turno_aula.Text.ToString()}'
)

UPDATE alunos
SET numero_chamada = (SELECT novo_numero_chamada FROM Numeracao WHERE Numeracao.id_aluno = alunos.id_aluno)
WHERE classe = (select id_class from classe_pesquisa) and turno ='{Turno_aula.Text.ToString()}'
");
                Carregar();
                return;
            }
            return;
        }

        private void Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Buscar_Click(object sender, EventArgs e)
        {
            Pesquisa_aluno.Text = Pesquisa_aluno.Text.Trim();
            string query = $@"
  
        SELECT alunos.id_aluno,alunos.nome,alunos.dependencia,
               classe.nome_classe as classe,alunos.turno,alunos.numero_chamada as n_chamada

    FROM alunos
    LEFT JOIN classe ON classe.id_class = alunos.classe
    WHERE 
        ( alunos.nome LIKE '%{Pesquisa_aluno.Text}%') 
        AND (alunos.turno = COALESCE(NULLIF('{Turno_filtro.Text}', ''), alunos.turno)
            or '{Turno_filtro.Text}'='todos os turnos') 
        AND (
            classe.nome_classe = COALESCE(NULLIF('{Classe_filtro.Text}', ''), classe.nome_classe) 
            OR '{Classe_filtro.Text}' = 'todos'
        )
    ORDER BY alunos.classe,alunos.turno,n_chamada;
";

            tabela_alunos_.DataSource = Banco.dql(query);
        }

        private void Alunos_gestao_Load(object sender, EventArgs e)
        {
            Carregar();
        }

        private void tabela_alunos__SelectionChanged(object sender, EventArgs e)
        {
            DataGridView dev = (DataGridView)sender;
            int contlinhas = dev.SelectedRows.Count;
            if (contlinhas > 0)
            {
                DataTable dt = new DataTable();

                id_aluno = dev.SelectedRows[0].Cells[0].Value.ToString();
                Nome.Text = dev.SelectedRows[0].Cells[1].Value.ToString();
                Dependencia.Text = dev.SelectedRows[0].Cells[2].Value.ToString();
                Classe.Text = dev.SelectedRows[0].Cells[3].Value.ToString();
                Turno_aula.Text = dev.SelectedRows[0].Cells[4].Value.ToString();
                N_chamada.Text = dev.SelectedRows[0].Cells[5].Value.ToString();
                pb_foto.ImageLocation = dev.SelectedRows[0].Cells[6].Value.ToString();

                bool dependencia = Convert.ToBoolean(dev.SelectedRows[0].Cells[2].Value);
                int dependenciaInt = dependencia ? 1 : 0;
            }
        }

        private void Detalhes_Click(object sender, EventArgs e)
        {
            string Id_ = id_aluno;
            string classe = Classe.Text.ToString();
            Detalhes_aluno detalhes_Aluno = new Detalhes_aluno(this, [Id_, classe]);
            detalhes_Aluno.Show();
        }


        private void Deletar_alunos_Click(object sender, EventArgs e)
        {


            if (!cancelar)
            {
                MessageBox.Show("Você entrou no modo deletar vários");
                cancelar = true;
                DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
                checkBoxColumn.Name = "Selecionado";
                checkBoxColumn.HeaderText = "Selecionar";
                checkBoxColumn.Width = 50;
                tabela_alunos_.Columns.Add(checkBoxColumn);
                Confirmar_delete_alunos.Visible = true;
                Cancelar_delete.Visible = true;
                Detalhes.Enabled = false;
                Adicionar.Enabled = false;
                Editar.Enabled = false;
                Deletar.Enabled = false;
            }



        }

        private void Confirmar_delete_alunos_Click(object sender, EventArgs e)
        {
            int linhasMarcadas = tabela_alunos_.Rows.Cast<DataGridViewRow>()
    .Count(row => Convert.ToBoolean(row.Cells["Selecionado"].Value));

            if (linhasMarcadas < 2)
            {
                MessageBox.Show("Selecione ao menos duas linhas!");
                return;
            }
            List<string> alunos = new List<string>();

            DialogResult res = MessageBox.Show("excluir mesmo?", "confirmar", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                for (int i = tabela_alunos_.Rows.Count - 1; i >= 0; i--)
                {
                    DataGridViewRow row = tabela_alunos_.Rows[i];
                    bool marcado = Convert.ToBoolean(row.Cells["Selecionado"].Value);
                    if (marcado)
                    {
                        string _id_aluno = tabela_alunos_.Rows[i].Cells[0].Value.ToString();
                        alunos.Add(_id_aluno);
                        Banco.dml(@$"DELETE  from alunos where alunos.id_aluno='{_id_aluno}'");
                        tabela_alunos_.Rows.RemoveAt(i);
                    }
                }




                Confirmar_delete_alunos.Visible = false;
                Cancelar_delete.Visible = false;
                cancelar = false;

                string idsAlunos = string.Join(",", alunos);




                Banco.dml(@$"
WITH aluno_class AS (
    SELECT classe, turno
    FROM alunos
    WHERE id_aluno IN ({idsAlunos}) 
    GROUP BY classe, turno
), 
Numeracao AS (
    SELECT id_aluno, 
           ROW_NUMBER() OVER (ORDER BY numero_chamada) AS novo_numero_chamada
    FROM alunos
    WHERE classe = (SELECT classe FROM aluno_class  ) 
      AND turno = (SELECT turno FROM aluno_class  )
    ORDER BY id_aluno
)
UPDATE alunos
SET numero_chamada = Numeracao.novo_numero_chamada
FROM Numeracao
WHERE alunos.id_aluno = Numeracao.id_aluno
  AND alunos.classe = (SELECT classe FROM aluno_class  )
  AND alunos.turno = (SELECT turno FROM aluno_class );
");
                Carregar();
                idsAlunos = "";
                id_aluno = "";
                Nome.Clear();
                Dependencia.Clear();
                Classe.Clear();
                Turno_aula.Clear();
                N_chamada.Clear();
                Detalhes.Enabled = true;
                Adicionar.Enabled = true;
                Editar.Enabled = true;
                Deletar.Enabled = true;
                return;
            }

        }

        private void Cancelar_delete_Click(object sender, EventArgs e)
        {

            tabela_alunos_.Columns.Remove("Selecionado");
            Confirmar_delete_alunos.Visible = false;
            Cancelar_delete.Visible = false;
            cancelar = false;
            Detalhes.Enabled = true;
            Adicionar.Enabled = true;
            Editar.Enabled = true;
            Deletar.Enabled = true;
        }

        private void Resetar_Click(object sender, EventArgs e)
        {
            Turno_filtro.Text = "";
            Classe_filtro.Text = "";
            id_aluno = "";
            Nome.Clear();
            Dependencia.Clear();
            Classe.Clear();
            Turno_aula.Clear();
            N_chamada.Clear();
            Carregar();
        }

        private void Impressao__Click(object sender, EventArgs e)
        {
            Imprimir_ imprimir = new Imprimir_((DataTable)tabela_alunos_.DataSource);
            imprimir.Show();
        }

       

        
    }
}


