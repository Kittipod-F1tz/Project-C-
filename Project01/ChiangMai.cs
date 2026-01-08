using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Project01
{
    public partial class ChiangMai : Form
    {
        public ChiangMai()
        {
            InitializeComponent();
            
        }

        private void ContentradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Content Villa Chiangmai";
            Global.Cost = 1600;

        }

        private void BaanradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Baansuwanburi";
            Global.Cost = 2300;
        }

        private void FuramaradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Furama Chiang Mai";
            Global.Cost = 900;
        }

        private void MooseradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Moose Hotel Chiangmai";
            Global.Cost = 1875;
        }
    }
}
