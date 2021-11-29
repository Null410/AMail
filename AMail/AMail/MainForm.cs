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
    public partial class MainForm : Form
    {
        private SystemData systemData;
        public MainForm(SystemData systemData)
        {
            InitializeComponent();
            toolStripProgressBar1.Style = ProgressBarStyle.Marquee;
            toolStripProgressBar1.Visible = false;
            this.systemData = systemData;
        }

        private void statusStrip1_SizeChanged(object sender, EventArgs e)
        {
            FixProgressBarSize();
        }
        private void FixProgressBarSize()
        {
            toolStripProgressBar1.Width = statusStrip1.Width - 20;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            FixProgressBarSize();
            toolStripProgressBar1.Visible = false;
        }

        private void addInbox_btn_Click(object sender, EventArgs e)
        {
            AddInbox();
        }
        private async void AddInbox()
        {
            using (var addInbox = new AddChangeInbox())
            {
                do
                {
                    var result = addInbox.ShowDialog();
                    if (result != DialogResult.Yes)
                        return;
                    Client.SetInboxParameters(addInbox.ResultInbox);
                    toolStripProgressBar1.Visible = true;
                    var isLogin = await Task.Run(() => TryLogin());
                    toolStripProgressBar1.Visible = false;
                    if (isLogin)
                        break;
                    MessageBox.Show("WRONG");
                } while (true);
                MessageBox.Show("COOL");
            }
        }
        private bool TryLogin()
        {
            return Client.GetInstance().LoginFirst();
        }
    }
}
    