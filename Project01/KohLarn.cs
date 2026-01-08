using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project01
{
    public partial class KohLarn : Form
    {
        public KohLarn()
        {
            InitializeComponent();
        }

        private void LareenaradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Lareena Resort Koh Larn";
            Global.Cost = 2000;
        }

        private void SadonaradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Sadona Beach Resort";
            Global.Cost = 2185;
        }

        private void CastelloradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "The Castello Resort";
            Global.Cost = 1250;
        }

        private void TCradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "TC villa on beach";
            Global.Cost = 1990;
        }
    }
}
