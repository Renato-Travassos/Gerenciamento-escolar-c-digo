using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projeto_form
{
    public partial class Notas_form : Form
    { 
        private string numero_;
        private string id_aluno;
        private string materia;
        private string nome_aluno;
        public Notas_form(Consultor_de_notas consultor_notas, string[] infor_notas)
        {
            this.id_aluno = infor_notas[0];
            this.numero_ = infor_notas[1].Trim(); 
            this.materia = infor_notas[2];
            this.nome_aluno = infor_notas[3];
             InitializeComponent();
        }
        private void Carregar()
        {
             Nome_aluno.Text = nome_aluno;
            Numero_bimestre.Text = numero_+ "º bimestre";
        }
        private void Notas_form_Load(object sender, EventArgs e)
        {
            Carregar();
        }

        private void Enviar_nota_Click(object sender, EventArgs e)
        {

            Bimestre.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            Trabalhos.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;

            int bimestre_nota = int.Parse(Bimestre.Text) ;
            int trabalhos_nota = int.Parse(Trabalhos.Text);
            var check_ = bimestre_nota > 10 || trabalhos_nota > 3;

            if (check_)
            {
                MessageBox.Show("valores inválidos");
                return;
            }
           string index= Banco.dql($@"SELECT key 
FROM alunos, json_each(detalhes_aluno, '$.infor_notas')
WHERE json_extract(value, '$.materia') = '{materia}' and id_aluno={id_aluno}").Rows[0]["key"].ToString();
 


            Banco.dml($@" 
UPDATE alunos 
SET detalhes_aluno = JSON_SET(
    detalhes_aluno, 
    '$.infor_notas[{index}].bimestre_{numero_}', {Bimestre.Text.ToString()}, 
    '$.infor_notas[{index}].trabalhos_{numero_}', {Trabalhos.Text.ToString()})
WHERE id_aluno = {id_aluno};
WITH index_materia AS (
    SELECT rowid, value
    FROM json_each(detalhes_aluno, '$.infor_notas')
    WHERE json_extract(value, '$.materia') = '{materia}'
),
numeros AS ( 
    SELECT 
        value AS valor
    FROM 
        alunos,
        json_each(detalhes_aluno, '$.infor_notas[' || (SELECT rowid FROM index_materia LIMIT 1) || ']')
    WHERE 
        alunos.id_aluno = {id_aluno}
    LIMIT 10 OFFSET 2
)



UPDATE alunos 
SET detalhes_aluno = JSON_SET(
    detalhes_aluno, 
    '$.infor_notas[{index}].media',  ( SELECT sum(valor) FROM numeros))

WHERE id_aluno = {id_aluno};

");





            this.Close();
        }
    }
}
