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

    public partial class Horario_professor : Form
    {
        private CheckedListBox checkedListBox;
        private string _idProfessor;
        private string _nomeProfessor;
        private string _id_materia;
        private string _materia_nome;
        private string _foto;
         Horario_professorer_form horario_Professores_Form;
        Checar checar;
        public Horario_professor(string[] infor_professor)
        {
            InitializeComponent();                 
            _idProfessor = infor_professor[0];
            _nomeProfessor = infor_professor[1];
            _id_materia = infor_professor[2];
            _materia_nome = infor_professor[3];
            _foto=infor_professor[4];
        }

        private void Carregar()
        {
            Professor_nome.Text = _nomeProfessor;
            pb_foto.ImageLocation = _foto;
            Id_horario.Clear();
            Dia_data.Clear();
            Classe_selecionada.Clear();
            Turno_aula.Clear();
            Turno_aula.Clear();
            Inicio.Clear();
            Termino.Clear();
           

            string query = @$"SELECT  
    Horario_aula.id_horario_escolar AS id_horario,
    Horario_aula.turno,
    strftime('%H:%M', Horario_aula.inicia_as) AS inicia_as,
    strftime('%H:%M', Horario_aula.termina_as) AS termina_as,
    Horario_aula.data,
    coalesce(classe.nome_classe,'deletado') AS classe
FROM Horario_aula  
left JOIN classe 
    ON Horario_aula.class_turma = classe.id_class
left JOIN professores 
    ON Horario_aula.professor_responsavel = professores.id_professor
WHERE Horario_aula.professor_responsavel =  {_idProfessor} order by data desc";
            tabela_horario_professor.DataSource = Banco.dql(query);
            Aulas_presente.Text= Banco.dql($@" SELECT count(presente) as conta from Horario_aula left JOIN professores on  Horario_aula.professor_responsavel ={_idProfessor}  where presente=1").Rows[0]["conta"].ToString();
            aulas_ausente.Text = Banco.dql($@" SELECT count(presente) as conta from Horario_aula left JOIN professores on  Horario_aula.professor_responsavel ={_idProfessor}  where presente=0").Rows[0]["conta"].ToString();


            List<string> mes = new List<string> { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };
            Mes.Items.AddRange(mes.Cast<object>().ToArray());
            Mes.Text = DateTime.Now.Month.ToString();
                return;
            }
          
        private void Horario_professor_Load(object sender, EventArgs e)
        {
            Carregar();
        }

        private void Adicionar_Click(object sender, EventArgs e)
        {            
            Horario_professorer_form horario_Professores_Form = new Horario_professorer_form(this, [_idProfessor,_materia_nome], false);
            
            horario_Professores_Form.ShowDialog();
        }

        private void Editar_Click(object sender, EventArgs e)
        {
            
            string id_horario = Id_horario.Text.ToString();
            string turno = Turno_aula.Text.ToString();
            string inicio = Inicio.Text.ToString();
            string termino = Termino.Text.ToString();
            string data_aula = Dia_data.Text.ToString();
            string classe = Classe_selecionada.Text.ToString();
            string linha = tabela_horario_professor.SelectedRows[0].Index.ToString();
            Horario_professorer_form horario_Professores_Form = new Horario_professorer_form(this, [_idProfessor, id_horario, turno, inicio, termino, data_aula, classe, linha], true);
            horario_Professores_Form.ShowDialog();
        }

        private void tabela_horario_professor_SelectionChanged(object sender, EventArgs e)
        {
            DataGridView dev = (DataGridView)sender;
            int contlinhas = dev.SelectedRows.Count;
            if (contlinhas > 0)
            {
                DataTable dt = new DataTable();
                string id_horario = dev.SelectedRows[0].Cells["id_horario"].Value.ToString();
                string turno = dev.SelectedRows[0].Cells["turno"].Value.ToString();
                string inicio = Convert.ToDateTime(dev.SelectedRows[0].Cells["inicia_as"].Value).ToString("HH:mm");
                string termino = Convert.ToDateTime(dev.SelectedRows[0].Cells["termina_as"].Value).ToString("HH:mm");
                string data_aula = dev.SelectedRows[0].Cells["data"].Value.ToString();
                string classe = dev.SelectedRows[0].Cells["classe"].Value.ToString();


                DateTime data = DateTime.Parse(data_aula);
                TimeSpan time_inicio = TimeSpan.Parse(inicio);
                TimeSpan time_termino = TimeSpan.Parse(termino);

                Id_horario.Text = id_horario;
                Turno_aula.Text = turno;
                Dia_data.Text = data.Date.ToString("dd-MM-yyyy");
                Inicio.Text = time_inicio.ToString();
                Termino.Text = time_termino.ToString();
                Classe_selecionada.Text = classe.ToString();

            }
        }

        private void Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Deletar_Click(object sender, EventArgs e)
        {
            int cont_linhas = tabela_horario_professor.RowCount;

            if (cont_linhas < 1)
            {
                MessageBox.Show("nenhum foi selecionado");
                return;
            }
            int linha = tabela_horario_professor.SelectedRows[0].Index;
            DialogResult res = MessageBox.Show("excluir mesmo?", "confirmar", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                string query = @"DELETE FROM Horario_aula WHERE id_horario_escolar =" + Id_horario.Text;
                Banco.dml(query);
                Carregar();
            }

        }

        private void Check__Click(object sender, EventArgs e)
        {
            int cont_linhas = tabela_horario_professor.RowCount;

            if (cont_linhas < 1)
            {
                MessageBox.Show("nenhum foi selecionado");
                return;
            } 
            string professor_ = Professor_nome.Text;
            string classe_ = Classe_selecionada.Text;
            string id_horario = Id_horario.Text;
            string inicio_ = Inicio.Text;
            string termino_ = Termino.Text;
            string data_ = Dia_data.Text.ToString();
            string turno_ = Turno_aula.Text;

            Checar checar = new Checar([professor_, classe_, id_horario, inicio_, termino_, data_, turno_, _idProfessor, _id_materia, _materia_nome]);
            checar.ShowDialog();
        }

        private void Filtrar_Click(object sender, EventArgs e)
        {

            string filtroMes = Mes.Text;
            string anoAtual = DateTime.Now.Year.ToString();

            string query = @$"SELECT  
    Horario_aula.id_horario_escolar AS id_horario,
    Horario_aula.turno,
    strftime('%H:%M', Horario_aula.inicia_as) AS inicia_as,
    strftime('%H:%M', Horario_aula.termina_as) AS termina_as,
    Horario_aula.data,
    classe.nome_classe AS classe
FROM Horario_aula  
left JOIN classe 
    ON Horario_aula.class_turma = classe.id_class
left JOIN professores 
    ON Horario_aula.professor_responsavel = professores.id_professor
WHERE Horario_aula.professor_responsavel = {_idProfessor}
AND   Horario_aula.data BETWEEN '{anoAtual}-{0 + filtroMes}-01' AND '{anoAtual}-{0 + filtroMes}-31'
ORDER BY Horario_aula.data;";
           Aulas_presente.Text = Banco.dql($@" SELECT count(presente) as conta from Horario_aula left JOIN professores on  Horario_aula.professor_responsavel ={_idProfessor}  where Horario_aula.data BETWEEN '{anoAtual}-{0 + filtroMes}-01' AND '{anoAtual}-{0 + filtroMes}-31'
ORDER BY Horario_aula.data; and  presente=1").Rows[0]["conta"].ToString();
           aulas_ausente.Text = Banco.dql($@" SELECT count(presente) as conta from Horario_aula left JOIN professores on  Horario_aula.professor_responsavel ={_idProfessor}  where Horario_aula.data BETWEEN '{anoAtual}-{0 + filtroMes}-01' AND '{anoAtual}-{0 + filtroMes}-31'
ORDER BY Horario_aula.data; and presente=0").Rows[0]["conta"].ToString();

            tabela_horario_professor.DataSource = Banco.dql(query);
        }

        private void Resetar_Click(object sender, EventArgs e)
        {
            Carregar();
        }
    }
}
