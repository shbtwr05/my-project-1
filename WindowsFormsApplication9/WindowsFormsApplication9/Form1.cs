using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = "اسم الطالب :سالم سعيد محمد حبتور";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            label2.Text = "المستوى:الثاني";
        }

        private void label3_Click(object sender, EventArgs e)
        {
            label3.Text = " التخصص | تقنية المعلومات";
        }

        private void label4_Click(object sender, EventArgs e)
        {
            label4.Text = " العام الدراسي|2025";
        }
    }
}
