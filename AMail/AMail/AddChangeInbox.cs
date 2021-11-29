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
            textBox1.Text = inbox.Login;
            textBox2.Text = Encoding.Default.GetString(inbox.Password);
            imap_cb.SelectedIndex = imap_cb.Items.IndexOf(inbox.PortIMAP.ToString());
            smtp_cb.SelectedIndex = smtp_cb.Items.IndexOf(inbox.PortSMTP.ToString());
            pop3_cb.SelectedIndex = pop3_cb.Items.IndexOf(inbox.PortPOP3.ToString());
            
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = textBox1.Text.Length != 0 && textBox2.Text.Length != 0;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = textBox1.Text.Length != 0 && textBox2.Text.Length != 0;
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
            var server = (int) server_cb.SelectedValue;
            string login = $"{textBox1.Text}@{server_cb.Text}";
            ResultInbox = new Inbox(textBox1.Text.Trim(), 
                Encoding.Default.GetBytes(textBox2.Text), server_cb.Text, 
                (int)imap_cb.SelectedItem,
                (int)smtp_cb.SelectedItem, 
                (int)pop3_cb.SelectedItem);
            DialogResult = DialogResult.Yes;
        }

        private void AddChangeInbox_Load(object sender, EventArgs e)
        {
            LoadServers();
            imap_cb.DataSource = Helper.GetImapPorts();
            smtp_cb.DataSource = Helper.GetSmtpPorts();
            pop3_cb.DataSource = Helper.GetPop3Ports();
            imap_cb.SelectedIndex = pop3_cb.SelectedIndex
                = smtp_cb.SelectedIndex = 0;
        }
        private void LoadServers()
        {
            var da = new SqlDataAdapter("SELECT id, name FROM servers", Database.GetInstance().connection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            server_cb.DataSource = dt;
            server_cb.DisplayMember = "name";
            server_cb.ValueMember = "id";
        }
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = e.KeyChar == '@';
        }
    }
}
