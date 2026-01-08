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
    public partial class Finish : Form
    {
        public Finish()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void Finish_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < Global.dt.Rows.Count; i++)
            {
                if (Global.ID == Global.dt.Rows[i]["ชื่อผู้ใช้"].ToString())
                {
                    IDlabel.Text = Global.dt.Rows[i]["รหัสลูกค้า"].ToString();
                }
            }
            Creditlabel.Text = Global.Credit;
            Namelabel.Text = " : "+Global.Name;
            Locationlabel.Text = " : " + Global.Location;
            Humanlabel.Text = " : " + "ผู้ใหญ่ " + Global.adult + "เด็ก " + Global.child;
            Roomlabel.Text = " : " + Global.room;
            nightlabel.Text = " : " + Global.night;
            totalcostlabel.Text = " : " +  Global.Sumcost;
        }
    }
}
