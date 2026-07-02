using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static projeto_form.Checar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
using System.IO;
namespace projeto_form
{
    public partial class Detalhes_aluno : Form
    {
        Int64 id_aluno;
        string classe_;
        private int cont = 0;
        public Detalhes_aluno(tabela_alunos alunos_Gestao, string[] aluno_infor)
        {
            this.id_aluno = Convert.ToInt64(aluno_infor[0]);
            this.classe_ = aluno_infor[1];
            InitializeComponent();
        }

        private void Carregar()
        {



            Mes_filtro.Items.Clear();
            Materia_filtro.Items.Clear();
            Materia_filtro.Items.Add("todas as materias");
            Materia_filtro.SelectedIndex = 0;
            List<string> mes = new List<string>() { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };
            Mes_filtro.Items.AddRange(mes.ToArray());


            var Data = Banco.dql(@$"select * from alunos where alunos.id_aluno ={id_aluno}");
            var materias = Banco.dql($@"select nome_curso from cursos");


            foreach (DataRow row in materias.Rows)
            {
                Materia_filtro.Items.Add(row["nome_curso"].ToString());
            }




            Nome_aluno.Text = Data.Rows[0].Field<string>("nome").ToString();
            Classe_aluno.Text = classe_;
            Numero_chamada.Text = Data.Rows[0].Field<Int64>("numero_chamada").ToString();
            Cadastro_data.Text = Data.Rows[0].Field<DateTime>("data_cadastro").ToString();
            Cadastro_atualização.Text = Data.Rows[0].Field<DateTime>("data_atualizacao").ToString();
            Dependencia_.Text = Data.Rows[0].Field<bool>("dependencia").ToString();






            tabela_aulas_aluno.DataSource = Banco.dql($@" 
SELECT json_extract(value,'$.professor_nome') AS professores,
                json_extract(value,'$.materia_id') as materia_id,
                json_extract(value,'$.materia') as materia_nome,    
                json_extract(value,'$.aluno_presente') AS presente,    
                json_extract(value,'$.data') AS data,
                json_extract(json_each.value,'$.horario.inicio') AS horario_inicio,
                json_extract(value,'$.horario.termino') AS horario_termino
                FROM alunos   right join  json_each(alunos.detalhes_aluno, '$.infor_aulas')  on alunos.id_aluno={id_aluno} ");




            foreach (DataGridViewRow row in tabela_aulas_aluno.Rows)
            {
                if (row.Cells[5].Value != null && row.Cells[5].Value.ToString() == "0")
                {
                    cont++;
                }
            }


            Faltas.Text = cont.ToString();



        }

        private void Detalhes_aluno_Load(object sender, EventArgs e)
        {
            Carregar();
        }

        private void Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void Filtrar_aulas_Click(object sender, EventArgs e)
        {
            string filtroMateria = Materia_filtro.Text;
            string filtroMes = Mes_filtro.Text;
            string anoAtual = DateTime.Now.Year.ToString();

            string query = $@"SELECT 
    json_extract(value, '$.professor_nome') AS professores,
    json_extract(value, '$.materia_id') AS materia_id,
    json_extract(value, '$.materia') AS materia_nome,
    json_extract(value, '$.aluno_presente') AS presente,
    json_extract(value, '$.data') AS data,
    json_extract(value, '$.horario.inicio') AS horario_inicio,
    json_extract(value, '$.horario.termino') AS horario_termino
FROM alunos 
RIGHT JOIN json_each(alunos.detalhes_aluno, '$.infor_aulas') 
    ON alunos.id_aluno = {id_aluno} 
WHERE 
    ('{filtroMateria}' = 'todas as materias'  OR json_extract(value, '$.materia') = '{filtroMateria}') AND
    json_extract(value, '$.data') BETWEEN 
 
        '{anoAtual}-{0 + filtroMes}-01' AND 
        '{anoAtual}-{0 + filtroMes}-31' ";


            tabela_aulas_aluno.DataSource = Banco.dql(query);
        }


        private void Resetar_Click(object sender, EventArgs e)
        {
            Carregar();
        }




        private void tabela_aulas_aluno_SelectionChanged(object sender, EventArgs e)
        {
            DataGridView dev = (DataGridView)sender;
            int contlinhas = dev.SelectedRows.Count;
            if (contlinhas > 0)
            {
                DataTable dt = new DataTable();
                var selectedRow = dev.SelectedRows[0];
                Horário.Text = selectedRow.Cells["horario_inicio"].Value?.ToString() + "-------" + selectedRow.Cells["horario_termino"].Value?.ToString();
                Professor.Text = selectedRow.Cells["professores"].Value?.ToString();
                Materia.Text = selectedRow.Cells["materia_nome"].Value?.ToString();
            }
        }

        private void Impressao__Click(object sender, EventArgs e)
        {
            Imprimir_ imprimir = new Imprimir_((DataTable)tabela_aulas_aluno.DataSource);
            imprimir.Show();
        }

      
    }
}




