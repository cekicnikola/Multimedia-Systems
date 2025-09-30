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
    public partial class KuwaharaInput : Form
    {
        public KuwaharaInput()
        {
            InitializeComponent();
            Ok.DialogResult = DialogResult.OK;
            Cancel.DialogResult = DialogResult.Cancel;
        }
        public int KuwaharaWindowSize
        {
            get
            {
                return (int)FilterInput.Value;
            }
            set
            {
                // Ograničavamo vrednost između 3 i 9
                int safeValue = Math.Max(3, Math.Min(9, value));
                FilterInput.Value = safeValue;
            }

        }
    }
}
