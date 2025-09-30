using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ContrastInput : Form
    {
        public ContrastInput()
        {
            InitializeComponent();
            Ok.DialogResult = DialogResult.OK;
            Cancel.DialogResult = DialogResult.Cancel;
        }
        public double ContrastFactor
        {
            get { return (Convert.ToDouble(ContFactor.Value)); }
            set {
                decimal safeValue = Math.Max(ContFactor.Minimum, Math.Min(ContFactor.Maximum, (decimal)value));
                ContFactor.Value = safeValue;
            }

        }
    }
}
