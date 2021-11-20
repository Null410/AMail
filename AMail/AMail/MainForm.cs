using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using MailKit;
using MailKit.Search;
using MailKit.Security;
using MailKit.Net.Imap;

namespace AMail
{
    public partial class MainForm : Form
    {
        public MainForm(string password, SystemData systemData)
        {
            InitializeComponent();
		}
	}
}
