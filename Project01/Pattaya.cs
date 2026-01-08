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
    public partial class Pattaya : Form
    {
        public Pattaya()
        {
            InitializeComponent();
        }

        private void Pattaya_Load(object sender, EventArgs e)
        {

        }

        private void vScrollBar_Scroll(object sender, ScrollEventArgs e)
        {
            Global.Location = "Oakwood Journeyhub Pattaya";
            Global.Cost = 3460;

        }

        private void Showpanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ResidenceradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Residence By Hello Pattaya";
            Global.Cost = 2500;
        }

        private void OakwoodradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Oakwood Journeyhub Pattaya";
            Global.Cost = 3460;
        }

        private void UnixxradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Unixx Pattaya by Alvin";
            Global.Cost = 1500;
        }

        private void PullmanradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Pullman Pattaya Hotel G";
            Global.Cost = 2455;
        }
    }
}
