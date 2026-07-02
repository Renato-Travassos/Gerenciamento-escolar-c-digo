using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projeto_form
{
    internal class Globais
    {
        public static string versao = "1.0";
        public static bool logado = false;
        //        public static string caminho = @"C:\Users\Renat\Downloads\projeto_3\";
        public static string BaseDirectory = System.AppDomain.CurrentDomain.BaseDirectory; 
        public static string nomeBanco = "escola.db";
        public static string caminhoBanco = @"Data Source=C:\\Users\\Renat\\Downloads\\projeto_3\\" + nomeBanco;
    }
}
