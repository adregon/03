using bakanov51.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bakanov51.CustomElements
{
    public partial class PanelControls : UserControl
    {
        public PanelControls()
        {
            InitializeComponent();
        }
        public void PanelControls_Load()
        {
            Model1 model1 = new Model1();
            model1.Product.ToList().ForEach(x =>
            flowLayoutPanel1.Controls.Add(new ProductControl(x)));
        }

        private void PanelControls_Load(object sender, EventArgs e)
        {

        }
    }
}
