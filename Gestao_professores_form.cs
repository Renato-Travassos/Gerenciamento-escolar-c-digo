using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Collections;
using static System.Windows.Forms.LinkLabel;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace projeto_form
{
    public partial class Gestao_professores_form : Form
    {
        Gestao_professores gestao_Professores;

        private string nome;
        private long id;
        private string cpf;
        private string materia;
        private string email;
        private string numero;
        private int index;
        private string Empregado;
        private string classe_reponsavel;
        private string classe_turno;
        private bool editar = false;
        string destinocompleto;
        string origemcompleto;
        public Gestao_professores_form(Gestao_professores gestao_Professores, string[] Professor_infor, bool edit)
        {
            InitializeComponent();
            this.gestao_Professores = gestao_Professores;

            if (edit)
            {
                editar = true;
                nome = Professor_infor[0];
                Nome.Text = Professor_infor[0];
                id = Convert.ToInt64(Professor_infor[1]);
                Cpf.Text = Professor_infor[2];
                Email.Text = Professor_infor[4];
                Numero.Text = Professor_infor[5];
                index = int.Parse(Professor_infor[6]);
                materia = Professor_infor[3];
                Empregado = Professor_infor[7];
                classe_reponsavel = Professor_infor[8];
                classe_turno = Professor_infor[9];
                pb_foto.ImageLocation = Professor_infor[10];
            }
        }

        public bool ValidarEmailComRegex(string email)
        {
            string padrao = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, padrao);
        }

        private void Carregar()
        {

            lista_materias.Items.Clear();
            Lista_professores_.Items.Clear();
            Empregado_opc.Items.Clear();
            Empregado_opc.Items.AddRange(["não", "sim"]);
            string query = "SELECT nome_curso FROM cursos";
            DataTable dt = Banco.dql(query);
            foreach (DataRow dr in dt.Rows)
            {
                lista_materias.Items.Add(dr[0]);
            }

            query = "SELECT nome FROM professores";
            DataTable dp = Banco.dql(query);
            foreach (DataRow dr in dp.Rows)
            {
                Lista_professores_.Items.Add(dr[0]);
            }
            query = "select nome_classe from classe";

            DataTable classe_responsavel = Banco.dql(query);

            foreach (DataRow dr in classe_responsavel.Rows)
            {
                Class_responsavel.Items.Add(dr[0]);
            }



            if (editar)
            {
                int materia_selecionada = lista_materias.FindString(materia);
                lista_materias.SelectedIndex = materia_selecionada;
                Empregado_opc.SelectedIndex = int.Parse(Empregado);
                int turno_responsavel_selecionada = Turno_class_responsavel.FindString(classe_turno);
                Turno_class_responsavel.SelectedIndex = turno_responsavel_selecionada;
                int class_responsavel_selecionada = Class_responsavel.FindString(classe_reponsavel);
                Class_responsavel.SelectedIndex = class_responsavel_selecionada;
            }

        }

        private void Gestao_professores_form_Load(object sender, EventArgs e)
        {
            Carregar();
        }

        private void Adicionar_Click(object sender, EventArgs e)
        {

            if (pb_foto.Image != null)
            {
                if (destinocompleto == "" || destinocompleto == null)
                {
                    if (MessageBox.Show("sem foto selecionada,deseja continuar?", "erro", MessageBoxButtons.YesNo) == DialogResult.No)
                    {
                        return;
                    }
                }
                if (destinocompleto != "")
                {
                    System.IO.File.Copy(origemcompleto, destinocompleto, true);
                    if (File.Exists(destinocompleto))
                    {
                        pb_foto.ImageLocation = destinocompleto;
                    }
                    else
                    {
                        MessageBox.Show("erro ao localizar foto");
                    }



                }
            }


            string data = DateTime.Now.ToString("yyyy-MM-dd");
            Numero.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            Cpf.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;

            var search_class = Class_responsavel.SelectedItem != null && Class_responsavel.SelectedItem.ToString() != "null"
    ? Banco.dql($@"select id_class from classe where nome_classe='{Class_responsavel.Text}'").Rows[0]["id_class"].ToString()
    : null;

            var search_cpf = Cpf.Text.ToString().Length > 10 ? Banco.dql($@"SELECT cpf FROM professores WHERE cpf={Cpf.Text.ToString()}") : null;
            var search_email = Banco.dql($@"select email from professores where email='{Email.Text}'");
            string query = @"SELECT id_curso FROM cursos where nome_curso like '%" + lista_materias.Text.ToString() + "%'";


            DataTable materia_escolhida = Banco.dql(query);

            Professor professor = new Professor();
            professor.numero = Numero.Text.Trim();
            professor.email = Email.Text;
            professor.nome = Nome.Text.Trim();
            professor.materia = lista_materias.Text;
            professor.id_curso = Convert.ToInt64(materia_escolhida.Rows[0]["id_curso"].ToString());
            professor.cpf = Cpf.Text.ToString();




            if (editar)
            {


                DataTable dataTable = (DataTable)gestao_Professores.tabela_professores.DataSource;

                if (!ValidarEmailComRegex(Email.Text.ToString()))
                {
                    MessageBox.Show("email inválido");
                    return;
                }
                var search = Banco.dql($@" SELECT id_professor, email, cpf FROM professores  WHERE email = '{Email.Text}' AND cpf = '{Cpf.Text}'  AND id_professor <> {id}");
                if (search.Rows.Count == 0)
                {
                    Banco.dml($@"
        UPDATE professores 
        SET nome = '{professor.nome}', 
            cpf = '{professor.cpf}', 
            materia_nome = '{professor.materia}', 
            numero = '{professor.numero}', 
            email = '{professor.email}' ,
            empregado = '{Empregado_opc.SelectedIndex}',
           data_atualizacao='{data}',
           responsavel_classe='{search_class.ToString()}',turno_classe_responsavel='{Turno_class_responsavel.Text.ToString()}',
           foto_professor='{destinocompleto}' 
        WHERE id_professor = {id}");


                    dataTable.Rows[index]["nome"] = Nome.Text.Trim();
                    dataTable.Rows[index]["cpf"] = Cpf.Text;
                    dataTable.Rows[index]["materia_nome"] = professor.materia;
                    dataTable.Rows[index]["numero"] = professor.numero;
                    dataTable.Rows[index]["email"] = professor.email;
                    dataTable.Rows[index]["empregado"] = Empregado_opc.SelectedIndex;
                    dataTable.Rows[index]["responsavel_classe"] = classe_reponsavel.ToString();
                    dataTable.Rows[index]["turno_classe_responsavel"] = Turno_class_responsavel.Text;
                    dataTable.Rows[index]["foto_professor"] = destinocompleto;
                    this.Close();
                    return;

                }

                return;
            }

            if (search_email.Rows.Count == 1)

            {

                MessageBox.Show(" email já cadastrado");

                return;

            }
            else if (Turno_class_responsavel.SelectedItem == null)
            {
                MessageBox.Show("necessita por um turno");
            }
            else if (Numero.Text.Length < 11)
            {
                MessageBox.Show("coloque o número");

                return;

            }
            else if (search_cpf == null || search_cpf.Rows.Count >= 1)

            {

                MessageBox.Show("cpf inválido");

                return;

            }

            else if (Cpf.Text.ToString().Length < 11)

            {

                MessageBox.Show("cpf precisa conter 11 digitos");

                return;

            }

            else if (lista_materias.SelectedItem == null)

            {

                MessageBox.Show("precisa colocar uma matéria ");

                return;

            }
            else if (!ValidarEmailComRegex(Email.Text.ToString()))

            {

                MessageBox.Show("email inválido");

                return;

            }

            else

            {

                DataTable dataTable = (DataTable)gestao_Professores.tabela_professores.DataSource;




                query = $@" 
BEGIN IMMEDIATE TRANSACTION;
INSERT INTO professores (nome, cpf, materia_id, materia_nome, numero, email,empregado,data_cadastro,data_atualizacao,responsavel_classe,turno_classe_responsavel,foto_professor)
                  VALUES ('{professor.nome}', '{professor.cpf}', '{professor.id_curso}','{professor.materia}', '{professor.numero}', '{professor.email}','{Empregado_opc.SelectedIndex}','{data}','{data}','{search_class}','{Turno_class_responsavel.Text.ToString()}','{destinocompleto}');
COMMIT;
";

                Banco.dml(query);

                var Informacao = Banco.dql("SELECT id_professor,materia_nome FROM professores ORDER BY id_professor DESC LIMIT 1;");

                DataRow newRow = dataTable.NewRow();
                newRow["id_professor"] = Informacao.Rows[0]["id_professor"].ToString();
                newRow["nome"] = professor.nome;
                newRow["cpf"] = professor.cpf;
                newRow["materia_nome"] = Informacao.Rows[0]["materia_nome"].ToString();
                newRow["email"] = professor.email;
                newRow["numero"] = professor.numero;
                newRow["empregado"] = Empregado_opc.SelectedIndex;
                newRow["responsavel_classe"] = Class_responsavel.Text;
                newRow["turno_classe_responsavel"] = Turno_class_responsavel.Text;
                newRow["foto_professor"] = destinocompleto;
                dataTable.Rows.Add(newRow);
                Lista_professores_.Items.Add(Nome.Text);
                Nome.Clear();
                Cpf.Clear();
                Email.Clear();
                Empregado_opc.Text = "";
                Numero.Clear();
                Class_responsavel.Text = "Nenhum";
                Turno_class_responsavel.Text = "";
                lista_materias.Text = "";
            }



        }

        private void Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void inserir_Click(object sender, EventArgs e)
        {
            origemcompleto = "";
            string foto = "";
            destinocompleto = "";
            string pastadestino = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fotos_professores\\");
           
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Imagens JPG (*.jpg)|*.jpg|Imagens JPEG (*.jpeg)|*.jpeg";
             

            if (!Directory.Exists(pastadestino))
            {
                Directory.CreateDirectory(pastadestino);
            }

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                origemcompleto = openFileDialog.FileName;
                foto = openFileDialog.SafeFileName;
                destinocompleto = pastadestino + foto;
            }
            if (File.Exists(destinocompleto))
            {
                if (MessageBox.Show("arquivo já existente,substitui-lo?", "substituir", MessageBoxButtons.OK) == DialogResult.No)
                {
                    return;
                }
            }
            pb_foto.ImageLocation = origemcompleto;
                
        }
    }
}
