using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KB6660_SampleApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ultraGanttView1_VerticalSplitterDragging(object sender, Infragistics.Win.UltraWinGanttView.VerticalSplitterDraggingEventArgs e)
        {
            e.Cancel = true;
        }
    }
}
