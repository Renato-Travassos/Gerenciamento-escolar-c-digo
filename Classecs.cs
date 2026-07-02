using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace projeto_form
{
    public partial class Classecs : Form
    {
        public Classecs()
        {
            InitializeComponent();
        }

        private void Carregar()
        {
            lista_classes.Items.Clear();
            string query = "SELECT  nome_classe FROM classe";
            DataTable dt = Banco.dql(query);
            foreach (DataRow dr in dt.Rows)
            {
                lista_classes.Items.Add(dr[0]);
            }
        }
        private void Adicionar_Click(object sender, EventArgs e)
        {
            string query = "";
            Classe_nome.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;

            if (Classe_nome.Text.ToString().Length > 1)
            {
                query = "SELECT nome_classe FROM classe WHERE nome_classe LIKE '%" + Classe_nome.Text.ToString() + "%'";
                var search_classe = Banco.dql(query);
                if (search_classe.Rows.Count == 1)
                {
                    MessageBox.Show("já existe tal classe");
                    return;
                }
                query = @"INSERT INTO classe (nome_classe) VALUES ('" + Classe_nome.Text.ToString().Trim() + "')";
                lista_classes.Items.Add(Classe_nome.Text);
                Banco.dml(query);
                Classe_nome.Clear();
            }
            else
            {
                MessageBox.Show("precisa preencher de acordo com o exemplo e campos nulos são inválidos");
            }

        }

        private void Editar_Click(object sender, EventArgs e)
        {
            if (lista_classes.SelectedIndex < 0)
            {
                MessageBox.Show("nenhuma classe selecionada");
                return;
            }

            string res = Interaction.InputBox($"confirmar edição da classe {lista_classes.SelectedItem.ToString()}", Classe_nome.Text.ToString(), "").ToUpper();

            var query = @$"SELECT id_class FROM classe WHERE nome_classe LIKE '%{res}%'";
            DataTable search = Banco.dql(query);
            bool isValid = Regex.IsMatch(res, @"^[A-Z]\d$") && !string.IsNullOrEmpty(res) && res.Length == 2;
            if (search.Rows.Count > 0)
            {
                MessageBox.Show("já existe tal classe com este nome");
                return;
            }
            if (!isValid)
            {
                MessageBox.Show("valor inválido");
                return;
            }
            Banco.dml(@$"UPDATE classe set nome_classe='{res.ToUpper()}' where nome_classe='{lista_classes.SelectedItem}'");
            int index = lista_classes.SelectedIndex;
            lista_classes.Items[index] = res;
        }

        private void Classecs_Load(object sender, EventArgs e)
        {
            Carregar();
        }

        private void Deletar_Click(object sender, EventArgs e)

        {
            if (lista_classes.SelectedIndex < 0)
            {
                MessageBox.Show("nenhuma classe selecionada");
                return;
            }
            DialogResult res = MessageBox.Show("excluir mesmo?", "confirmar", MessageBoxButtons.YesNo);
            if (res == DialogResult.Yes)
            {
                string query = @$"delete from classe where nome_classe ='{lista_classes.SelectedItem.ToString()}'";
                int index = int.Parse(lista_classes.SelectedIndex.ToString());
                lista_classes.Items.RemoveAt(index);
                Banco.dml(query);
            }
        }

        private void Sair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Impressao__Click(object sender, EventArgs e)
        {
            Imprimir_ imprimir = new Imprimir_((DataTable)lista_classes.DataSource);
            imprimir.Show();
        }
    }
}
