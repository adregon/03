using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bakanov51.Forms
{
    public partial class ParrentForm : Form
    {
        public ParrentForm()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ParrentForm_Load(object sender, EventArgs e)
        {
            this.Text = "Лопушок";
        }
    }
}
