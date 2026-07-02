using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projeto_form
{
    public partial class Horario_professorer_form : Form
    {
        public   int ano_valor = 0;
        Horario_professor horario_Professor;

        private string Professor_responsavel;
        private string id_horario;
        private string inicio;
        private string termino;
        private string turno;
        private string data;
        private string classe;
        private int index;
        private string materia;
        private bool editar;
        public Horario_professorer_form(Horario_professor horario_Professor, string[] infor_professor, bool edit)
        {
 
            InitializeComponent();
            this.horario_Professor = horario_Professor;
            Professor_responsavel = infor_professor[0];
            materia= infor_professor[1];
            if (edit)
            {
                id_horario = infor_professor[1];
                turno = infor_professor[2];
                inicio = infor_professor[3];
                termino = infor_professor[4];
                data = infor_professor[5];
                classe = infor_professor[6];
                index=int.Parse(infor_professor[7]);
                editar = true;
            }

        }

        private TimeSpan? Horario_formato(int hora, int minutos)
        {
            return new TimeSpan(hora, minutos, 0);
        }


        private void Carregar_tabela()
        {

            Dia_data.Items.Clear();
            Turno_aula.Items.Clear();
            Mes.Items.Clear();
            Classe_selecionada.Items.Clear();
            Inicio_hora.Clear();
            Inicio_minutos.Clear();
            Termino_minutos.Clear();
            Termino_hora.Clear();

            List<string> turno_select = new List<string> { "manhã", "tarde", "noite" };

            Turno_aula.Items.AddRange(turno_select.Cast<object>().ToArray());

            List<string> mes = new List<string> { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };
            Mes.Items.AddRange(mes.Cast<object>().ToArray());

            Banco.dql("");

            Mes.Text = DateTime.Now.Month.ToString();
            Dia_data.Text = DateTime.Now.Day.ToString();
            Ano_data.Text = DateTime.Now.Year.ToString();
            string query = @$"SELECT  
    Horario_aula.id_horario_escolar AS id_horario,
    Horario_aula.turno,
    strftime('%H:%M', Horario_aula.inicia_as) AS inicia_as,
    strftime('%H:%M', Horario_aula.termina_as) AS termina_as,
    Horario_aula.data,
    classe.nome_classe AS classe,foto_professor
FROM Horario_aula  
INNER JOIN classe 
    ON Horario_aula.class_turma = classe.id_class
INNER JOIN professores 
    ON Horario_aula.professor_responsavel = professores.id_professor
WHERE Horario_aula.professor_responsavel ={Professor_responsavel}  order by data desc";
            
            query = "select nome_classe from classe";
            DataTable listagem_classe = Banco.dql(query);
            foreach (DataRow item in listagem_classe.Rows)
            {
                Classe_selecionada.Items.Add(item.Field<string>("nome_classe").ToString());
            }
            if (editar)
            {
                Turno_aula.Text = turno;
                Classe_selecionada.Text = classe;
                Mes.Text = DateTime.Parse(data).Month.ToString();
                Dia_data.Text = DateTime.Parse(data).Day.ToString();
                Ano_data.Text = DateTime.Parse(data).Year.ToString();
                TimeSpan time_inicio = TimeSpan.Parse(inicio);
                TimeSpan time_termino = TimeSpan.Parse(termino);
                Inicio_hora.Text = time_inicio.Hours.ToString();
                Inicio_minutos.Text = time_inicio.Minutes.ToString();
                Termino_hora.Text = time_termino.Hours.ToString();
                Termino_minutos.Text = time_termino.Minutes.ToString();
                query = @$"SELECT Horario_aula.id_horario_escolar AS id_horario,
                  Horario_aula.turno,
                  strftime('%H:%M', Horario_aula.inicia_as) AS inicia_as,
                  strftime('%H:%M', Horario_aula.termina_as) AS termina_as,
                  Horario_aula.data,
                  classe.nome_classe AS classe 
           FROM Horario_aula 
           INNER JOIN classe ON Horario_aula.class_turma = classe.id_class  
           WHERE Horario_aula.id_horario_escolar = '{id_horario}'";
                tabela_aulas.DataSource = Banco.dql(query);
                tabela_aulas.DataSource = Banco.dql(query);
                tabela_aulas.DefaultCellStyle.Font = new Font("Arial", 14);
                tabela_aulas.Columns["classe"].Width = 50;
                tabela_aulas.Columns["inicia_as"].Width = 80;
                tabela_aulas.Columns["termina_as"].Width = 80;
                return;
            }

        }

        private void Horario_professores_form_Load(object sender, EventArgs e)
        {
            Carregar_tabela();
        }

        private void Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void Adicionar_Click(object sender, EventArgs e)
        {

            Ano_data.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            if (Mes.SelectedItem == null)
            {
                MessageBox.Show("Necessita escolher um mês.");
                return;
            }

            if (!int.TryParse(Ano_data.Text, out int ano_) && ano_>=DateTime.Now.Year)
            {
                MessageBox.Show("Ano inválido. Insira um ano com 4 dígitos que não exceda o ano atual.");
                return;
            }
      

            if (Dia_data.SelectedItem == null)
            {
                MessageBox.Show("Necessita escolher um dia.");
                return;
            }
            if (Turno_aula.SelectedItem == null)
            {
                MessageBox.Show("Precisa colocar o turno da aula.");
                return;
            }
            if (Classe_selecionada.SelectedItem == null)
            {
                MessageBox.Show("Precisa escolher a classe para reservar o horário.");
                return;
            }
            if (Inicio_hora.Text.Length < 2 || Inicio_minutos.Text.Length < 2 || Termino_hora.Text.Length < 2 || Termino_minutos.Text.Length < 2)
            {
                MessageBox.Show("Horário inválido.");
                return;
            }

             int mes = int.Parse(Mes.Text);
            int dia = int.Parse(Dia_data.Text);

            string data = DateTime.Parse($"{ano_}-{mes}-{dia}").ToString("yyyy-MM-dd");

            int inicio_hora = int.Parse(Inicio_hora.Text);
            int inicio_minutos = int.Parse(Inicio_minutos.Text);

            int termino_hora = int.Parse(Termino_hora.Text);
            int termino_minutos = int.Parse(Termino_minutos.Text);

            if (inicio_hora > 23 || termino_hora > 23 || termino_minutos > 60 || inicio_minutos > 60)
            {
                MessageBox.Show("Formato de horário inválido.");
                return;
            }

            var termino_aula = Horario_formato(termino_hora, termino_minutos);
            var inicio_aula = Horario_formato(inicio_hora, inicio_minutos);

            if (termino_aula <= inicio_aula)
            {
                MessageBox.Show("O término não pode ser antes do início da aula.");
                return;
            }

            string turno = Turno_aula.SelectedItem.ToString();

            var classe = Banco.dql($"SELECT id_class FROM classe WHERE nome_classe = '{Classe_selecionada.SelectedItem}'").Rows[0].Field<Int64>("id_class").ToString();

            var check_horario = Banco.dql(@$"
        SELECT inicia_as, termina_as, class_turma 
        FROM Horario_aula 
        WHERE data = '{data}' 
        AND class_turma = {classe} 
        AND (
            ('{inicio_aula}' BETWEEN inicia_as AND termina_as) 
            OR ('{termino_aula}' BETWEEN inicia_as AND termina_as)
            OR ('{inicio_aula}' < inicia_as AND '{termino_aula}' > termina_as)
        );
    ");
            DataTable dataTable = (DataTable)horario_Professor.tabela_horario_professor.DataSource;

            if (editar && check_horario.Rows.Count==1)
            {
                string query = @$"UPDATE Horario_aula 
                          SET turno = '{Turno_aula.Text}', inicia_as = '{inicio_aula}', termina_as = '{termino_aula}', 
                              class_turma = '{classe}', data = '{data}' 
                          WHERE id_horario_escolar = '{id_horario}'";               
                Banco.dml(query);
                dataTable.Rows[index]["classe"] = Classe_selecionada.Text;
                dataTable.Rows[index]["turno"] = Turno_aula.Text;
                dataTable.Rows[index]["inicia_as"] = inicio_aula.Value.ToString(@"hh\:mm");
                dataTable.Rows[index]["termina_as"] = termino_aula.Value.ToString(@"hh\:mm");
                dataTable.Rows[index]["data"] = data;
                this.Close();
                return;
            }

            if (check_horario.Rows.Count == 0)
            {
                string query = @$"INSERT INTO Horario_aula (turno, inicia_as, termina_as, class_turma, data, professor_responsavel,materia_professor) 
                          VALUES ('{Turno_aula.Text}', '{inicio_aula}', '{termino_aula}', '{classe}', '{data}', '{Professor_responsavel}','{materia}')";
                Banco.dml(query);
                var id = Banco.dql("SELECT id_horario_escolar FROM Horario_aula ORDER BY id_horario_escolar DESC LIMIT 1;");
                DataRow newRow = dataTable.NewRow();
                newRow["id_horario"] = id.Rows[0]["id_horario_escolar"];
                newRow["turno"] = Turno_aula.Text;
                newRow["inicia_as"] = inicio_aula.Value.ToString(@"hh\:mm");
                newRow["termina_as"] = termino_aula.Value.ToString(@"hh\:mm");
                newRow["data"] = data;
                newRow["classe"] = Classe_selecionada.Text;
                dataTable.Rows.Add(newRow);


                Dia_data.Text="";
                Turno_aula.Text="";
                Mes.Text = "";
                Classe_selecionada.Text="";
                Inicio_hora.Clear();
                Inicio_minutos.Clear();
                Termino_minutos.Clear();
                Termino_hora.Clear();
                return;
            }

            DialogResult res = MessageBox.Show($"Horário não disponível com a turma {Classe_selecionada.SelectedItem}.\nDeseja ver os horários deste dia?", "Confirmar", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                string query = $@"
WITH class_id_selecionada AS (
    SELECT id_class
    FROM classe
    WHERE classe.nome_classe = '{Classe_selecionada.Text}'
)
SELECT 
    Horario_aula.id_horario_escolar AS id_horario,
    Horario_aula.turno,
    strftime('%H:%M', Horario_aula.inicia_as) AS inicia_as,
    strftime('%H:%M', Horario_aula.termina_as) AS termina_as,
    Horario_aula.data,
    classe.nome_classe
FROM 
    Horario_aula
     join classe on classe.id_class=Horario_aula.class_turma
WHERE 
    Horario_aula.data = '{data}' and Horario_aula.class_turma=(select id_class  from class_id_selecionada )";
                tabela_aulas.DataSource = Banco.dql(query);
            }
        }


        private void Mes_SelectedIndexChanged(object sender, EventArgs e)
        {
            Dia_data.Items.Clear();
            Dia_data.Text ="";
            int ano = DateTime.Now.Year;
            int mes = int.Parse(Mes.Text.ToString());
            int dias_mes = DateTime.DaysInMonth(ano, mes);
            int dias = 1;
            while (dias <= dias_mes)
            {
                Dia_data.Items.Add(dias);
                dias++;
            }
            return;
        }

       
    }
}
