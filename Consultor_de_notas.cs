using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static projeto_form.Checar;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace projeto_form
{

    public partial class Consultor_de_notas : Form
    {
        Notas_form notas_form;
        string id_professor;
        string classe_turno;
        string classe_responsavel;
        string id_class;
        string materia;
        public Consultor_de_notas(string[] infor_professor_responsavel)
        {

            this.id_professor = infor_professor_responsavel[0];
            this.classe_responsavel = infor_professor_responsavel[1];
            this.classe_turno = infor_professor_responsavel[2];
            this.materia = infor_professor_responsavel[3];
            InitializeComponent();
        }
        public void Carregar()
        {

            DataTable tabela;

            id_class = Banco.dql($@"select id_class from professores join classe on classe.id_class=professores.responsavel_classe where classe.nome_classe='{classe_responsavel}'").Rows[0]["id_class"].ToString();

            Banco.dml($@"  
UPDATE alunos
SET detalhes_aluno = json_insert(
    detalhes_aluno,
    '$.infor_notas[#]',
    json_object(
        'materia', '{materia}',
        'responsavel_classe', '{id_professor}',
        'bimestre_1', '0',
        'trabalhos_1', '0',
        'bimestre_2', '0',
        'trabalhos_2', '0',
        'bimestre_3', '0',
        'trabalhos_3', '0',
        'bimestre_4', '0',
        'trabalhos_4', '0',
        'media', '0',
        'recuperacao', '0'
    )
)
WHERE EXISTS (
    SELECT 1
    FROM alunos AS a2
    WHERE a2.classe = {id_class}
    AND NOT EXISTS (
        SELECT 1
        FROM json_each(a2.detalhes_aluno, '$.infor_notas')
        WHERE json_extract(value, '$.materia') = '{materia}'
    )
    AND a2.id_aluno = alunos.id_aluno
);  

");


            Turno.Text = classe_turno;
            Classe.Text = classe_responsavel;
            Materia.Text = materia;
            if (classe_turno != "inderteminado")
            {
                Turno_filtro.Text = classe_turno;
                Turno_filtro.Enabled = false;

                tabela = Banco.dql($@"
    SELECT a.nome, a.id_aluno,
           json_extract(value, '$.bimestre_1') AS bimestre_1,
           json_extract(value, '$.trabalhos_1') AS trabalhos_1,
           json_extract(value, '$.bimestre_2') AS bimestre_2,
           json_extract(value, '$.trabalhos_2') AS trabalhos_2,
           json_extract(value, '$.bimestre_3') AS bimestre_3,
           json_extract(value, '$.trabalhos_3') AS trabalhos_3,
           json_extract(value, '$.bimestre_4') AS bimestre_4,
           json_extract(value, '$.trabalhos_4') AS trabalhos_4,
           json_extract(value, '$.media') AS media,
           json_extract(value, '$.recuperacao') AS recuperacao
    FROM alunos a
    natural JOIN json_each(a.detalhes_aluno, '$.infor_notas')  
    WHERE json_extract(value, '$.materia') = '{materia}' 
      and classe = {id_class} 
      and turno = '{classe_turno}'
");






                tabela_notas_alunos.DataSource = tabela;
                return;
            }




            tabela = Banco.dql($@"
    SELECT a.nome, a.id_aluno,
           json_extract(value, '$.bimestre_1') AS bimestre_1,
           json_extract(value, '$.trabalhos_1') AS trabalhos_1,
           json_extract(value, '$.bimestre_2') AS bimestre_2,
           json_extract(value, '$.trabalhos_2') AS trabalhos_2,
           json_extract(value, '$.bimestre_3') AS bimestre_3,
           json_extract(value, '$.trabalhos_3') AS trabalhos_3,
           json_extract(value, '$.bimestre_4') AS bimestre_4,
           json_extract(value, '$.trabalhos_4') AS trabalhos_4,
           json_extract(value, '$.media') AS media,
           json_extract(value, '$.recuperacao') AS recuperacao

    FROM alunos a
    natural JOIN json_each(a.detalhes_aluno, '$.infor_notas')  
    WHERE json_extract(value, '$.materia') = '{materia}' 
      and classe = {id_class}       
");


            tabela_notas_alunos.DataSource = tabela;




        }



        private void Enviar_Click(object sender, EventArgs e)
        {
            if (Seletor_bimestre.SelectedItem == null)
            {
                MessageBox.Show("necessita por um bimestre");
                return;
            }
            else if (Id_aluno_selecionado.Text.Length == 0)
            {
                MessageBox.Show("necessita selecionar algum aluno,que tenha id_aluno ao menos");
                return;
            }
            string id_aluno = Id_aluno_selecionado.Text;
            string bimestre = Seletor_bimestre.Text;
            string materia = Materia.Text;
            string nome_aluno = Nome.Text;
            Notas_form notas_form = new Notas_form(this, [id_aluno, bimestre, materia, nome_aluno]);
            notas_form.ShowDialog();
        }

        private void Consultor_de_notas_Load(object sender, EventArgs e)
        {
            Carregar();
        }

        private void tabela_notas_alunos_SelectionChanged(object sender, EventArgs e)
        {
            DataGridView dev = (DataGridView)sender;

            if (dev.SelectedRows.Count > 0)
            {
                var selectedRow = dev.SelectedRows[0];
                Nome.Text = selectedRow.Cells["Nome"].Value?.ToString() ?? "";
                Id_aluno_selecionado.Text = selectedRow.Cells["id_aluno"].Value?.ToString() ?? "";
                Bimestre_1.Text = selectedRow.Cells["bimestre_1"].Value?.ToString() ?? "";
                pontos_1.Text = selectedRow.Cells["trabalhos_1"].Value?.ToString() ?? "";

                Bimestre_2.Text = selectedRow.Cells["bimestre_2"].Value?.ToString() ?? "";
                pontos_2.Text = selectedRow.Cells["trabalhos_2"].Value?.ToString() ?? "";

                Bimestre_3.Text = selectedRow.Cells["bimestre_3"].Value?.ToString() ?? "";
                pontos_3.Text = selectedRow.Cells["trabalhos_3"].Value?.ToString() ?? "";

                Bimestre_4.Text = selectedRow.Cells["bimestre_4"].Value?.ToString() ?? "";
                pontos_4.Text = selectedRow.Cells["trabalhos_4"].Value?.ToString() ?? "";

                Media.Text = selectedRow.Cells["media"].Value?.ToString() ?? "";
            }



        }

        private void Resetar_Click(object sender, EventArgs e)
        {

            DataTable tabela = Banco.dql($@"
    SELECT a.nome, a.id_aluno,
           json_extract(value, '$.bimestre_1') AS bimestre_1,
           json_extract(value, '$.trabalhos_1') AS trabalhos_1,
           json_extract(value, '$.bimestre_2') AS bimestre_2,
           json_extract(value, '$.trabalhos_2') AS trabalhos_2,
           json_extract(value, '$.bimestre_3') AS bimestre_3,
           json_extract(value, '$.trabalhos_3') AS trabalhos_3,
           json_extract(value, '$.bimestre_4') AS bimestre_4,
           json_extract(value, '$.trabalhos_4') AS trabalhos_4,
           json_extract(value, '$.media') AS media,
           json_extract(value, '$.recuperacao') AS recuperacao

    FROM alunos a
    natural JOIN json_each(a.detalhes_aluno, '$.infor_notas')  
    WHERE json_extract(value, '$.materia') = '{materia}' 
      and classe = {id_class} 
      and turno = '{classe_turno}'
");
            tabela_notas_alunos.DataSource = tabela;
        }

        private void Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Buscar_Click(object sender, EventArgs e)
        {
            var tabela = Banco.dql($@"

WITH alunos_pesquisa AS (
    SELECT nome, id_aluno, detalhes_aluno
    FROM alunos 
    WHERE 
        nome LIKE '%{Pesquisa_aluno.Text}%' 
        AND (
            turno = COALESCE(NULLIF('{Turno_filtro.Text}', ''), turno) 
            OR '{Turno_filtro.Text}' = 'todos'
        ) 
        AND classe = {id_class}
)

SELECT 
    a.nome, 
    a.id_aluno,
    json_extract(j.value, '$.bimestre_1') AS bimestre_1,
    json_extract(j.value, '$.trabalhos_1') AS trabalhos_1,
    json_extract(j.value, '$.bimestre_2') AS bimestre_2,
    json_extract(j.value, '$.trabalhos_2') AS trabalhos_2,
    json_extract(j.value, '$.bimestre_3') AS bimestre_3,
    json_extract(j.value, '$.trabalhos_3') AS trabalhos_3,
    json_extract(j.value, '$.bimestre_4') AS bimestre_4,
    json_extract(j.value, '$.trabalhos_4') AS trabalhos_4,
    json_extract(value, '$.media') AS media,
    json_extract(value, '$.recuperacao') AS recuperacao

FROM alunos_pesquisa a
LEFT JOIN json_each(a.detalhes_aluno, '$.infor_notas') j
    ON json_extract(j.value, '$.materia') = '{materia}';
  ");

            tabela_notas_alunos.DataSource = tabela;

        }

        private void Impressao__Click(object sender, EventArgs e)
        {
            Imprimir_ imprimir = new Imprimir_((DataTable)tabela_notas_alunos.DataSource);
            imprimir.Show();
        }
    }
}
