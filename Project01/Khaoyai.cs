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
    public partial class Khaoyai : Form
    {
        public Khaoyai()
        {
            InitializeComponent();
        }

        private void Khaoyai_Load(object sender, EventArgs e)
        {

        }

        private void RanchoradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Rancho Charnvee Resort";
            Global.Cost = 4125;
        }

        private void YellowstoneradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Yellowstone Camps Resort";
            Global.Cost = 2550;
        }

        private void MuthiradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "MUTHI MAYA Forest";
            Global.Cost = 7400;
        }

        private void ZenNextradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Zen Next Khao Yai";
            Global.Cost = 2400;
        }
    }
}
