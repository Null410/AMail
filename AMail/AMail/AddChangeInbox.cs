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
            if (isChange)
            {
                Text = "Изменить параметры";
                button1.Text = "Изменить";
                button1.Click += change_button_Click;
                return;
            }
            Text = "Задать параметры";
            button1.Text = "Добавить";
            button1.Click += add_button_Click;
        }
        private void SetParams(Inbox inbox)
        {
            if (inbox == null) return;
            login_tb.Text = inbox.Login;
            password_tb.Text = Encoding.Default.GetString(inbox.Password);
            imap_cb.SelectedIndex = imap_cb.Items.IndexOf(inbox.PortIMAP.ToString());
            smtp_cb.SelectedIndex = smtp_cb.Items.IndexOf(inbox.PortSMTP.ToString());
            pop3_cb.SelectedIndex = pop3_cb.Items.IndexOf(inbox.PortPOP3.ToString());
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
                imap_cb.Enabled = pop3_cb.Enabled = smtp_cb.Enabled = true; 
                return;
            }
            imap_cb.SelectedIndex = pop3_cb.SelectedIndex = smtp_cb.SelectedIndex = 0;
            imap_cb.Enabled = pop3_cb.Enabled = smtp_cb.Enabled = false;
        }
        private void change_button_Click(object sender, EventArgs e)
        {

        }
        private void add_button_Click(object sender, EventArgs e)
        {
            ResultInbox = new Inbox(login_tb.Text.Trim(),
                Encoding.Default.GetBytes(password_tb.Text),
                imap_tb.Text.Trim(),
                smtp_tb.Text.Trim(),
                pop3_tb.Text.Trim(),
                (int)imap_cb.SelectedItem,
                (int)smtp_cb.SelectedItem,
                (int)pop3_cb.SelectedItem); 
            DialogResult = DialogResult.Yes;
        }

        private void AddChangeInbox_Load(object sender, EventArgs e)
        {
            imap_cb.DataSource = Helper.GetImapPorts();
            smtp_cb.DataSource = Helper.GetSmtpPorts();
            pop3_cb.DataSource = Helper.GetPop3Ports();
            imap_cb.SelectedIndex = pop3_cb.SelectedIndex
                = smtp_cb.SelectedIndex = 0;
        }
        private void LoadServers()
        {
            server_cb.Items.Add("настраиваемые");
            foreach(var server in Helper.GetServers())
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
    }
}
