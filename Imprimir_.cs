using PdfSharp.Drawing.Layout;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System.Collections.Generic;
using System.Data;
using System.Text.Json.Nodes;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace projeto_form
{
    public partial class Imprimir_ : Form
    {
        private DataTable tabela;

        public Imprimir_(DataTable tabela_)
        {
            this.tabela = tabela_;
            InitializeComponent();
        }



        private void Cancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

     

        private void Imprimir__Load(object sender, EventArgs e)
        {
         

            foreach (DataColumn coluna in tabela.Columns)
            {
                tabela_colunas_selecionada.Items.Add(coluna.ColumnName);
            }




        }

        private void Cancelar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
 

        private void button1_Click(object sender, EventArgs e)
        {
 

            string tamanho_folha = Tamanho_folha.Text.ToString();
            string nomeArquivo = Nome_pdf.Text + ".pdf";
            string fonte = Estilo_fonte.Text;
            int tamanhoFonte = (int)Tamanho_fonte.Value;
            string caminho;

            if (Tamanho_folha.SelectedItem == null)
            {
                MessageBox.Show("selecione o tamanho da folha");
                return;
            }
            else if (Estilo_fonte.SelectedItem == null)
            {
                MessageBox.Show("necessita colocar um estilo de fonte");
                return;
            }
            else if (tamanhoFonte < 1)
            {
                MessageBox.Show("valor inválido,necessita por um tamanho de fonte");
                return;
            }
            else if (Nome_pdf.Text.Trim().Length < 3)
            {
                MessageBox.Show("necessita ter ao menos 3 carateres");
                return;
            }
            else if (tabela_colunas_selecionada.CheckedItems.Count < 1 || tabela_colunas_selecionada.CheckedItems.Count == null)
            {
                MessageBox.Show("necessita marcar algum campo que queira imprimir");
                return;
            }



            List<string> colunas = new List<string>();
            foreach (var item in tabela_colunas_selecionada.CheckedItems)
            {
                colunas.Add(item.ToString());
            }

            List<Dictionary<string, string>> dadosTabela = new List<Dictionary<string, string>>();

            foreach (DataRow row in tabela.Rows)
            {
                Dictionary<string, string> linha = new Dictionary<string, string>();
                foreach (string coluna in colunas)
                {
                    linha[coluna] = row[coluna].ToString();
                }
                dadosTabela.Add(linha);
            }

            PdfDocument document = new PdfDocument();
            PdfPage page = document.AddPage();
            XGraphics graphics = XGraphics.FromPdfPage(page);
            XTextFormatter textFormatter = new XTextFormatter(graphics);

            XFont fonteTitulo = new XFont(fonte, tamanhoFonte);
            XFont fonteTexto = new XFont(fonte, tamanhoFonte * 0.8);

            int margem = 50;
            int alturaLinha = 25;
            int larguraColuna = (int)(page.Width - 2 * margem) / colunas.Count;
            int yPos = 50;


            int xPos = margem;
            foreach (string coluna in colunas)
            {
                graphics.DrawRectangle(XBrushes.LightGray, new XRect(xPos, yPos, larguraColuna, alturaLinha));

                graphics.DrawString(coluna, fonteTitulo, XBrushes.Black, new XRect(xPos, yPos, larguraColuna, alturaLinha), XStringFormats.Center);

                xPos += larguraColuna;
            }
            yPos += alturaLinha;

            foreach (var linha in dadosTabela)
            {
                xPos = margem;
                foreach (string coluna in colunas)
                {
                    graphics.DrawRectangle(XPens.Black, new XRect(xPos, yPos, larguraColuna, alturaLinha));

                    graphics.DrawString(linha[coluna], fonteTexto, XBrushes.Black, new XRect(xPos, yPos, larguraColuna, alturaLinha), XStringFormats.Center);

                    xPos += larguraColuna;
                }
                yPos += alturaLinha;

                if (yPos + alturaLinha > page.Height - margem)
                {
                    page = document.AddPage();
                    graphics = XGraphics.FromPdfPage(page);
                    textFormatter = new XTextFormatter(graphics);
                    yPos = margem;
                }
            }

            string caminhoPasta = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string caminhoCompleto = Path.Combine(caminhoPasta, nomeArquivo);
            document.Save(caminhoCompleto);
            MessageBox.Show("PDF gerado com sucesso: " + caminhoCompleto);
        }
    }


}

