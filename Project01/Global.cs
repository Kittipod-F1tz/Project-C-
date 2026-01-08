using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project01
{
    internal class Global
    {
        public static string ID = "";
        public static string Name = "-";  
        
        public static bool SignInStatus = false;

        public static string Location = "-";
        public static int Cost = 0;
        public static string Date = "";
        public static string adult = "";
        public static string child = "";
        public static string room = "";
        public static string night = "";
        public static string service = "";
        public static string Credit = "";
        public static string Sumcost = "";

        public static DataTable dt = new DataTable();
    }
}
