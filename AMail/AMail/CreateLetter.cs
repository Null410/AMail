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
    public partial class CreateLetter : Form
    {
        public CreateLetter()
        {
            InitializeComponent();
        }

        private void is_encrypt_cb_CheckedChanged(object sender, EventArgs e)
        {
            to_cb.Visible = is_encrypt_cb.Checked;
            to_tb.Visible = !is_encrypt_cb.Checked;
        }

        private void bold_b_Click(object sender, EventArgs e)
        {
            Clipboard.SetText($"<b>{message_rtb.SelectedText}</b>");
            if (message_rtb.SelectionLength > 0)
            {
                message_rtb.Paste();
            }
            Clipboard.Clear();
        }

        private void italics_b_Click(object sender, EventArgs e)
        {
            Clipboard.SetText($"<i>{message_rtb.SelectedText}</i>");
            if (message_rtb.SelectionLength > 0)
            {
                message_rtb.Paste();
            }
            Clipboard.Clear();
        }

        private void underlined_b_Click(object sender, EventArgs e)
        {
            Clipboard.SetText($"<u>{message_rtb.SelectedText}</u>");
            if (message_rtb.SelectionLength > 0)
            {
                message_rtb.Paste();
            }
            Clipboard.Clear();
        }

        private void strike_b_Click(object sender, EventArgs e)
        {
            Clipboard.SetText($"<s>{message_rtb.SelectedText}</s>");
            if (message_rtb.SelectionLength > 0)
            {
                message_rtb.Paste();
            }
            Clipboard.Clear();
        }
    }
}
