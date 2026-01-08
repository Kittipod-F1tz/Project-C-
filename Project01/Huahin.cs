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
    public partial class Huahin : Form
    {
        public Huahin()
        {
            InitializeComponent();
        }

        private void Huahin_Load(object sender, EventArgs e)
        {

        }

        private void HolidayradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Holiday Inn Resort";
            Global.Cost = 4590;
        }

        private void PeriradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "The Peri Hotel Hua Hin";
            Global.Cost = 2700;
        }

        private void HiltonradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "Hilton Hua Hin Resort";
            Global.Cost = 4500;
        }

        private void TheRockradioButton_CheckedChanged(object sender, EventArgs e)
        {
            Global.Location = "The Rock Hua Hin";
            Global.Cost = 2750;
        }
    }
}
