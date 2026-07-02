using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static projeto_form.Checar;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace projeto_form
{

    public partial class Checar : Form
    {
        public string professor_;
        public string classe_;
        public string data_;
        public string id_horario;
        public string inicio_;
        public string termino_;
        public string turno_;
        public string id_professor;
        public string id_materia;
        public bool check = false;
        public string class_id;
        public string materia_nome;
        public bool substituto = false;
        public class Aluno
        {
            public string Id { get; set; }
            public string Nome { get; set; }
        }
        public Checar(string[] infor_)
        {
            InitializeComponent();
            professor_ = infor_[0];
            classe_ = infor_[1];
            id_horario = infor_[2];
            inicio_ = infor_[3];
            termino_ = infor_[4];
            data_ = infor_[5];
            turno_ = infor_[6];
            id_materia = infor_[7];
            materia_nome=infor_[8];
            Nome.Text = professor_;
            Professor_presente.Items.AddRange(["não","sim"]);
            data_ = DateTime.Parse(data_).ToString("yyyy-MM-dd");
          }

        private void Carregar()
        {

            class_id = Banco.dql($@"select id_class from classe where nome_classe= '{classe_}' ").Rows[0]["id_class"].ToString();


            string query = $@" WITH  recursive alunos_lista AS (
 
    SELECT     json_extract(value, '$.id_aluno') AS id_aluno, 'ausente' AS status  FROM   Horario_aula,        json_each(Horario_aula.alunos_ausentes)
   where id_horario_escolar={id_horario}
  union ALL
     SELECT   json_extract(value, '$.id_aluno') AS id_aluno, 'presente' AS status FROM    Horario_aula,        json_each(Horario_aula.alunos_presentes)    
  WHERE 
        id_horario_escolar ={id_horario}  
)
SELECT   alunos.id_aluno,alunos.nome, alunos.turno, alunos_lista.status FROM  alunos_lista INNER JOIN  alunos  ON 
    alunos.id_aluno = alunos_lista.id_aluno order by nome";

            alunos_presente.DataSource = Banco.dql(query);


            string query_professores = $@"
  
    SELECT nome,id_professor,numero,email
FROM professores
LEFT JOIN Horario_aula 
    ON professores.id_professor = Horario_aula.professor_responsavel
    AND Horario_aula.data = '{data_}' 
WHERE 
    professores.id_professor NOT IN ({id_professor})
    AND professores.materia_id = {id_materia}
    AND (
        Horario_aula.data IS NULL 
       or (
             '{inicio_}' not  BETWEEN Horario_aula.inicia_as AND Horario_aula.termina_as
            AND  '{termino_}' not  BETWEEN Horario_aula.inicia_as AND Horario_aula.termina_as
        )
    );
;";

            DataTable professores = Banco.dql(query_professores);

             Lista_professores.DisplayMember = "nome";  
            Lista_professores.ValueMember = "id_professor"; 

             Lista_professores.DataSource = professores;




        }

        private void Adicionar_Click(object sender, EventArgs e)
        {
            string query = $@"SELECT  nome, id_aluno from alunos where classe={class_id} and alunos.turno ='{turno_}'";

            DataTable dt = Banco.dql(query);

            List<Aluno> alunos = new List<Aluno>();
            List<Aluno> lista_faltantes = new List<Aluno>();


            Form popupForm = new Form
            {
                Text = "Selecionar Alunos",
                Size = new Size(750, 500),
                StartPosition = FormStartPosition.CenterParent
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));      

            CheckedListBox checkedListBox = new CheckedListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 24)
            };

            foreach (DataRow dr in dt.Rows)
            {
                alunos.Add(new Aluno { Nome = dr[0].ToString(), Id = dr[1].ToString() });
                lista_faltantes.Add(new Aluno { Nome = dr[0].ToString(), Id = dr[1].ToString() });

            }
            checkedListBox.Items.AddRange(alunos.Select(a => $"{a.Nome}:{a.Id}").ToArray());




            FlowLayoutPanel buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(10),
            };

            Button btnEnviar = new Button
            {
                Text = "Enviar",
                Dock = DockStyle.Bottom,
                Height = 40,
                Font = new Font("Segoe UI", 14)  
            };

            Button btnCancelar = new Button
            {
                Text = "voltar",
                Dock = DockStyle.Bottom,
                Height = 40,
                Font = new Font("Segoe UI", 14)  
            };



            btnEnviar.Click += (s, ev) =>
            {
                for (int i = alunos.Count - 1; i >= 0; i--)
                {
                    string itemFormatado = $"{alunos[i].Nome}:{alunos[i].Id}";
                    if (!checkedListBox.CheckedItems.Contains(itemFormatado))
                    {
                        alunos.RemoveAt(i);
                    }
                    else
                    {
                        lista_faltantes.RemoveAt(i);
                    }
                }

                query = $@"UPDATE Horario_aula SET  alunos_presentes = '[{string.Join(", ", alunos.Select(aluno => $"{{\"id_aluno\":{aluno.Id}}}"))}]',
                 alunos_ausentes='[{string.Join(", ", lista_faltantes.Select(aluno => $"{{\"id_aluno\":{aluno.Id}}}"))}]',
                presente = '{Professor_presente.SelectedIndex}' WHERE id_horario_escolar = '{id_horario}';";
                Banco.dml(query);
                Carregar();

                popupForm.Close();
            };

            btnCancelar.Click += (s, ev) =>
            {
                popupForm.Close();
            };

            buttonPanel.Controls.Add(btnEnviar);
            buttonPanel.Controls.Add(btnCancelar);

            layout.Controls.Add(checkedListBox, 0, 0);
            layout.Controls.Add(buttonPanel, 0, 1);

            popupForm.Controls.Add(layout);

            popupForm.ShowDialog();
        }

        private void Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Checar_Load(object sender, EventArgs e)
        {
            Carregar();
        }

        private void Professor_presente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Professor_presente.SelectedIndex == 0)
            {
                Lista_professores.Visible = true;
                label4.Visible = true;
                Confirmar_substituto.Visible = true;
                Adicionar.Enabled = true;

                if (Lista_professores.SelectedIndex >= 0 && substituto)
                {
                     string idSelecionado = Lista_professores.SelectedValue?.ToString();
                    if (!string.IsNullOrEmpty(idSelecionado))
                    {

                        string query = $@"                                      
                     INSERT INTO Horario_aula (turno,inicia_as,termina_as,class_turma,data,professor_responsavel,presente,alunos_presentes,alunos_ausentes )
                    SELECT  '{turno_}', '{inicio_}', '{termino_}', '{class_id}', '{data_}', {idSelecionado},1,alunos_presentes,alunos_ausentes
                    FROM Horario_aula
                    WHERE Horario_aula.id_horario_escolar = {id_horario};";
                        Confirmar.Enabled = true;
                        Banco.dml(query);
                        this.Close();
                        return;
                    }
                }


                return;
            }

            if (Professor_presente.SelectedIndex == -1)
            {
                MessageBox.Show("Precisa selecionar alguma opção");
                return;
            }
            Adicionar.Enabled = true;
            Confirmar.Enabled = true;
            Lista_professores.Visible = false;
            Confirmar_substituto.Visible = false;
            label4.Visible = false;
        }

        private void Confirmar_substituto_Click(object sender, EventArgs e)
        {
            Confirmar.Enabled = true;
            id_professor = Lista_professores.ValueMember;
            professor_ = Lista_professores.Text.ToString();
            substituto = true;
        
        }

        private void Confirmar_Click(object sender, EventArgs e)
        {
              string query = $@"                                 

     WITH recursive alunos_presentes AS (
      SELECT json_extract(value, '$.id_aluno') AS id_aluno
      FROM Horario_aula
      JOIN json_each(Horario_aula.alunos_presentes)
      WHERE id_horario_escolar = {id_horario}  
  ),
  alunos_ausentes AS (
      SELECT json_extract(value, '$.id_aluno') AS id_aluno
      FROM Horario_aula
      JOIN json_each(Horario_aula.alunos_ausentes)
      WHERE id_horario_escolar = {id_horario}  
  )

   UPDATE alunos
  SET detalhes_aluno = JSON_SET(
      detalhes_aluno, 
      '$.infor_aulas[#]',  
      json_object(
          'professor_nome', '{professor_.ToString()}',
      'professor_id', '{id_professor}',  
      'materia', '{materia_nome}',
      'materia_id','{id_materia}' ,
      'data', '{data_.ToString()}',
          'aluno_presente', 
          CASE 
              WHEN EXISTS (SELECT 1 FROM alunos_presentes WHERE alunos_presentes.id_aluno = alunos.id_aluno) THEN 1
              ELSE 0
          END,
          'horario', json_object(
              'inicio', '{inicio_}',
          'termino', '{termino_}'
          )
      )
  )
  WHERE EXISTS (
      SELECT 1 FROM alunos_presentes WHERE alunos_presentes.id_aluno = alunos.id_aluno
      UNION ALL
      SELECT 1 FROM alunos_ausentes WHERE alunos_ausentes.id_aluno = alunos.id_aluno
  );"; 
              Banco.dml(query);

            MessageBox.Show("atualizado");
        }
    }
}

