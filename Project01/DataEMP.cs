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
    public partial class DataEMP : Form
    {
        public DataEMP()
        {
            InitializeComponent();
        }

        private void DataEMP_Load(object sender, EventArgs e)
        {            
            dataGridView1.DataSource = Global.dt;
            RefreshGrid();
        }
        void RefreshGrid()
        {
            dataGridView1.DefaultCellStyle.Font = new Font("Tahoma", 10);
            dataGridView1.ColumnHeadersHeight = 10;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10);
            for (int i = 0; i < dataGridView1.Columns.Count; i++)
                dataGridView1.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
                dataGridView1.Rows[i].Height = 20;
        }

        private void Updatebutton_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = Global.dt;
            RefreshGrid();
        }
    }
}
