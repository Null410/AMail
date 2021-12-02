using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;

namespace AMail
{
    public partial class AddChangeInbox : Form
    {
        public Inbox ResultInbox { get; private set; }
        public AddChangeInbox(Inbox inbox = null)
        {
            InitializeComponent();
            LoadServers();
            InitializeForm(inbox != null);
            SetParams(inbox);
        }
        public void InitializeForm(bool isChange = false)
        {
            button1.Click += button_Click;
            if (isChange)
            {
                Text = "Изменить параметры";
                button1.Text = "Изменить";
                login_tb.ReadOnly = true;
                return;
            }
            Text = "Задать параметры";
            button1.Text = "Добавить";
            SetDefaultPorts();
        }
        private void SetParams(Inbox inbox)
        {
            if (inbox == null) return;
            login_tb.Text = inbox.Login;
            password_tb.Text = Encoding.Default.GetString(inbox.Password);
            imap_tb.Text = inbox.ServerIMAP;
            smtp_tb.Text = inbox.ServerSMTP;
            pop3_tb.Text = inbox.ServerPOP3;
            imap_nud.Value = inbox.PortIMAP;
            smtp_nud.Value = inbox.PortSMTP;
            pop3_nud.Value = inbox.PortPOP3;
        }
        private void SetDefaultPorts()
        {
            imap_nud.Value = Helper.ImapPort;
            smtp_nud.Value = Helper.SmtpPort;
            pop3_nud.Value = Helper.Pop3Port;
        }
        private bool FieldsValid()
        {
            return login_tb.Text.Trim().Length != 0 &&
                password_tb.Text.Length != 0 && 
                smtp_tb.Text.Trim().Length != 0 &&
                imap_tb.Text.Trim().Length != 0 &&
                pop3_tb.Text.Trim().Length != 0;
        }
        private void login_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = FieldsValid();
        }

        private void password_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = FieldsValid();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox1.Checked)
            {
                imap_nud.Enabled = pop3_nud.Enabled = smtp_nud.Enabled = true; 
                return;
            }
            SetDefaultPorts();
            imap_nud.Enabled = pop3_nud.Enabled = smtp_nud.Enabled = false;
        }
        private void button_Click(object sender, EventArgs e)
        {
            ResultInbox = GetResultInbox();
            DialogResult = DialogResult.Yes;
        }
        private Inbox GetResultInbox()
        {
            return new Inbox(login_tb.Text.Trim(),
                Encoding.Default.GetBytes(password_tb.Text),
                imap_tb.Text.Trim(),
                smtp_tb.Text.Trim(),
                pop3_tb.Text.Trim(),
                (int)imap_nud.Value,
                (int)smtp_nud.Value,
                (int)pop3_nud.Value);
        }

        private void LoadServers()
        {
            server_cb.Items.Add("настраиваемые");
            foreach (var server in Helper.GetServers())
            {
                server_cb.Items.Add(server);
            }
            server_cb.SelectedIndex = 0;
        }

        private void server_cb_SelectedIndexChanged(object sender, EventArgs e)
        {
            var isCustom = server_cb.SelectedIndex == 0;
            smtp_tb.ReadOnly = imap_tb.ReadOnly = pop3_tb.ReadOnly = !isCustom;
            if (isCustom) return;
            var server = server_cb.SelectedItem;
            smtp_tb.Text = $"smtp.{server}";
            imap_tb.Text = $"imap.{server}";
            pop3_tb.Text = $"pop.{server}";
        }

        private void smtp_tb_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = FieldsValid();
        }

        private void imap_tb_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = FieldsValid();
        }

        private void pop3_tb_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = FieldsValid();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
