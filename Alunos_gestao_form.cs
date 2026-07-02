using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static projeto_form.Checar;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace projeto_form
{
    public partial class Alunos_gestao_form : Form
    {
        tabela_alunos alunos_Gestao;
        string id_aluno;
        private string class_;
        private string turno_;
        private int index;
        private string Dependencia_status;
        bool editar = false;
        string destinocompleto;
        string origemcompleto;
        public Alunos_gestao_form(tabela_alunos alunos_Gestao, string[] aluno_infor, bool edit)
        {
            InitializeComponent();
            this.alunos_Gestao = alunos_Gestao;
            if (edit)
            {
                id_aluno = aluno_infor[0];
                Nome.Text = aluno_infor[1];
                class_ = aluno_infor[2];
                turno_ = aluno_infor[3];
                Dependencia_status = aluno_infor[4];
                index = int.Parse(aluno_infor[5]);
                pb_foto.ImageLocation = aluno_infor[6];
                editar = true;

            }
        }
        private string Gerar()
        {
            Random random = new Random();
            string matricula = string.Empty;
            for (int i = 0; i < 10; i++)
            {
                matricula += random.Next(0, 10);
            }

            return matricula;
        }

        private void Carregar_tabela()
        {
            string query = @"";

            List<string> turno = new List<string> { "manhã", "tarde", "noite" };
            Turno.Items.AddRange(turno.ToArray());

            Dependecia_.Items.AddRange(["não", "sim"]);

            query = @"SELECT  nome_classe from classe";
            DataTable lista_class = Banco.dql(query);
            foreach (DataRow item in lista_class.Rows)
            {
                Classe_aluno.Items.Add(item.Field<string>("nome_classe").ToString());
            }

            if (editar)
            {
                int class_selecionada = Classe_aluno.FindString(class_);
                Classe_aluno.SelectedIndex = class_selecionada;
                int turno_selecionado = Turno.FindString(turno_);
                Dependecia_.SelectedIndex = int.Parse(Dependencia_status);
                Turno.SelectedIndex = turno_selecionado;

            }
        }

        private void Enviar_Click(object sender, EventArgs e)
        {

            if (pb_foto.Image != null ) 
            {

                if (destinocompleto == "")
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
            bool matricula_existente = false;
            Aluno aluno = new Aluno();
            aluno.nome = Nome.Text.ToString().Trim();

            var classe_aluno = Banco.dql(@$"SELECT  id_class from classe where nome_classe='{Classe_aluno.Text}'");
            aluno.turno = Turno.Text;
            aluno.depedencia = Dependecia_.SelectedIndex.ToString();
            if (Nome.Text.Length < 14)
            {
                MessageBox.Show("o nome precisa ter ao menos 14 caracteres");
                return;
            }
            else if (Classe_aluno.SelectedItem == null)
            {
                MessageBox.Show("selecione uma classe para o aluno");
                return;
            }
            else if (Turno.SelectedItem == null)
            {
                MessageBox.Show("precisa por um turno ");
                return;
            }
            else if (classe_aluno.Rows.Count > 0)
            {
                aluno.classe = classe_aluno.Rows[0]["id_class"].ToString();
            }
            else
            {
                MessageBox.Show("Classe não encontrada.");
                return;
            }

            if (editar)
            {

                DataTable dataTable = (DataTable)alunos_Gestao.tabela_alunos_.DataSource;
                var alunos_check = class_ != aluno.classe || turno_ != aluno.turno;

                if (alunos_check)
                {
                    Banco.dml($@"
WITH novo_numero AS ( 
    SELECT COALESCE(MAX(numero_chamada), 0) + 1 AS novo_numero_chamada 
    FROM alunos 
    WHERE classe = {aluno.classe}
     AND turno = '{aluno.turno}'
)
UPDATE alunos 
SET numero_chamada = (SELECT novo_numero_chamada FROM novo_numero)
WHERE id_aluno = {id_aluno};


WITH atualizar_chamada AS (
    SELECT id_aluno,
            ROW_NUMBER() OVER (ORDER BY id_aluno) AS novo_numero_chamada
    FROM alunos
    WHERE classe = '{class_}'
     AND turno = '{turno_}'
)
UPDATE alunos
SET numero_chamada = atualizar_chamada.novo_numero_chamada
FROM atualizar_chamada
WHERE alunos.id_aluno = atualizar_chamada.id_aluno;
;");
                }
                string query = $@"UPDATE alunos set nome='{aluno.nome.Trim()}',turno='{aluno.turno}',classe='{aluno.classe}',dependencia='{aluno.depedencia}',data_atualizacao='{data}',foto_aluno='{destinocompleto}' where id_aluno='{id_aluno}'";

                Banco.dml(query);
                dataTable.Rows[index]["nome"] = aluno.nome;
                dataTable.Rows[index]["turno"] = aluno.turno;
                dataTable.Rows[index]["classe"] = Classe_aluno.Text;
                dataTable.Rows[index]["dependencia"] = Dependecia_.SelectedIndex;
                dataTable.Rows[index]["foto_aluno"]= destinocompleto;
                Nome.Clear();
                Classe_aluno.Text = "";
                Turno.Text = "";
                Dependecia_.Text = "";
                this.Close();
                return;

            }

            var matricula_aluno = Gerar();

            while (!matricula_existente)
            {
                string query = "SELECT matricula FROM alunos WHERE matricula = '" + matricula_aluno + "'";
                DataTable search = Banco.dql(query);
                if (search.Rows.Count == 0)
                {

                    DataTable dataTable = (DataTable)alunos_Gestao.tabela_alunos_.DataSource;

                    aluno.numero_chamada = Convert.ToInt32(Banco.dql($@"
    SELECT CAST(COUNT(numero_chamada) + 1 AS INT) AS numero_chamada    
    FROM alunos     
    WHERE classe = {aluno.classe} AND turno = '{aluno.turno}' 
").Rows[0]["numero_chamada"]);


                    matricula_existente = true;
                    aluno.matricula = Convert.ToInt64(matricula_aluno);
                     query = $@"INSERT INTO alunos (nome, turno, classe, matricula, dependencia,numero_chamada,data_cadastro, data_atualizacao,foto_aluno) 
            VALUES('{aluno.nome}', '{aluno.turno}', '{aluno.classe}', '{aluno.matricula}', '{aluno.depedencia}',{aluno.numero_chamada},'{data}','{data}','{destinocompleto}')";

                    Banco.dml(query);
                    var id = Banco.dql("SELECT id_aluno FROM alunos ORDER BY id_aluno DESC LIMIT 1;");
                    DataRow newRow = dataTable.NewRow();
                    newRow["id_aluno"] = id.Rows[0]["id_aluno"];
                    newRow["nome"] = aluno.nome;
                    newRow["turno"] = aluno.turno;
                    newRow["classe"] = Classe_aluno.Text;
                    newRow["n_chamada"] = aluno.numero_chamada;
                    newRow["dependencia"] = Dependecia_.SelectedIndex;
                    dataTable.Rows.Add(newRow);
                    Nome.Clear();
                    Classe_aluno.Text = "";
                    Turno.Text = "";
                    Dependecia_.Text = "";
                    return;
                }
            }
        }

        private void Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Alunos_gestao_form_Load(object sender, EventArgs e)
        {
            Carregar_tabela();
        }

        private void inserir_Click(object sender, EventArgs e)
        {


            
                origemcompleto = "";
                string foto = "";
                destinocompleto = "";
                string pastadestino = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fotos_alunos\\");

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
