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
    public partial class RequestKey : Form
    {
        int inboxId;
        List<string> friends;
        public RequestKey(int inboxId, string login)
        {
            InitializeComponent();
            this.inboxId = inboxId;
            SetFriendsWithOutKey();
        }
        public void SetFriendsWithOutKey()
        {
            friends = Database.GetInstance().GetFriendsWithOutKey(inboxId);
            listBox1.DataSource = friends;
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }
    }
}
