using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AMail
{
    public partial class ChangePassword : Form
    {
        public string OldPassword { set; get; }
        public string NewPassword { set; get; }
        public ChangePassword()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OldPassword = textBox1.Text.Trim();
            NewPassword = textBox2.Text.Trim();
            if (OldPassword.Length == 0 || NewPassword.Length == 0)
            {
                MessageBox.Show("Заполните данные!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.Yes;
        }
    }
}
