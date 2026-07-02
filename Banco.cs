using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace projeto_form
{
    internal class Banco
    {



        //demonstração dql e dml
        private static SQLiteConnection conexao;

        public static SQLiteConnection conexaoBanco()
        {
            conexao = new SQLiteConnection(Globais.caminhoBanco);
            conexao.Open();
            return conexao;
        }


        public static void dml(string q, string msgok = null, string msgerr = null)
        {
            try
            {
                using (var vcon = conexaoBanco())
                {
                    using (var cmd = vcon.CreateCommand())
                    {
                        cmd.CommandText = q;
                        cmd.ExecuteNonQuery();
                    }

                    if (msgok != null)
                    {
                        MessageBox.Show(msgok);
                    }
                }
            }
            catch (Exception ex)
            {
                if (msgerr != null)
                {
                    MessageBox.Show($"{msgerr}\n{ex.Message}");
                }
                else
                {
                    throw;
                }
            }
        }

        public static DataTable dql(string sql)
        {
            SQLiteDataAdapter da = null;
            DataTable dt = new DataTable();

            try
            {


                var vcon = conexaoBanco();
                var cmd = vcon.CreateCommand();
                cmd.CommandText = sql;
                da = new SQLiteDataAdapter(cmd.CommandText, vcon);
                da.Fill(dt);
                vcon.Close();
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

    }
}
