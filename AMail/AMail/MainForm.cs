using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
        private int selectedInboxId;
        private int selectedBoxId;
        public MainForm(SystemData systemData)
        {
            InitializeComponent();
            InitializeDirs();
            InitializeInboxes();
            selectedInboxId = selectedBoxId = 0;
            toolStripProgressBar1.Style = ProgressBarStyle.Marquee;
            toolStripProgressBar1.Visible = false;
            this.systemData = systemData;
        }
        private void InitializeDirs()
        {
            try
            {
                var sql = "SELECT id, name FROM boxes";
                var adapter = new SqlDataAdapter(sql, Database.GetInstance().connection);
                var dt = new DataTable();
                adapter.Fill(dt);
                dirs_dgv.DataSource = dt;
                dirs_dgv.Columns[0].Visible = false;
                dirs_dgv.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dirs_dgv.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                Close();
            }
        }
        private void InitializeInboxes()
        {
            try
            {
                var sql = "SELECT id, login FROM inboxes ORDER BY login";
                var adapter = new SqlDataAdapter(sql, Database.GetInstance().connection);
                var dt = new DataTable();
                adapter.Fill(dt);
                //inboxes_dgv.DataSource = null;
                inboxes_dgv.DataSource = dt;
                //inboxes_dgv.Update();
                //inboxes_dgv.Refresh();
                inboxes_dgv.Columns[0].Visible = false;
                inboxes_dgv.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                inboxes_dgv.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                Close();
            }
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
            dirs_dgv.ClearSelection();
            inboxes_dgv.ClearSelection();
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
                    //проверить наличие inbox
                    if (Database.GetInstance().IsExistsInbox(addInbox.ResultInbox.Login))
                    {
                        MessageBox.Show("Аккаунт с таким логином уже добавлен!",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        continue;
                    }
                    SetFormEnabled(false);
                    var isLogin = await Task.Run(() => Login(addInbox.ResultInbox));
                    SetFormEnabled(true);
                    if (isLogin)
                        break; 
                } while (true);
                InitializeInboxes();
                MessageBox.Show("Аккаунт добавлен!",
                            "Успешно",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
            }
        }
        private void SetFormEnabled(bool isEnabled)
        {
            if (isEnabled)
            {
                toolStripProgressBar1.Visible = false;
                form_sc.Enabled = menuStrip1.Enabled = true;
                Text = "AMail";
                return;
            }
            Text = "Выполнение операции...";
            form_sc.Enabled = menuStrip1.Enabled = false;
            toolStripProgressBar1.Visible = true;
        }
        private bool Login(Inbox inbox)
        {
            Client.SetInboxParameters(inbox);
            var messages = new List<MimeKit.MimeMessage>();
            try
            {
                messages = Client.GetInstance().LoginFirst();
                if (messages == null)
                    return false;
                //зашифровать пароль аккаунта
                inbox.Password = systemData.EncryptInboxPassword(inbox.Password);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Проверьте данные и подключение к интернету:\n"+ex.Message,
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                return false;
            }
            SqlTransaction transaction = null;
            try 
            {
                //начать транзакцию (в случае ошибки откатиться, папка аккаунта удалится при создании)
                transaction = Database.GetInstance().connection.BeginTransaction("AddInboxTransaction");
                //добавить аккаунт
                var inboxId = Database.GetInstance().AddInbox(inbox, transaction);
                //сохранить письма и добавить в базу
                foreach (var message in messages)
                {
                    //получаем id сообщения
                    int letterId = Database.GetInstance().GetNewLetterId(transaction);
                    //сохраняем сообщение
                    var messagePath = $@"{Helper.GetInboxDir(inbox.Login)}\{letterId}.eml";
                    message.WriteTo(messagePath);
                    //добавляем в базу
                    var boxId = Database.GetInstance().GetBoxId(Helper.Incoming, transaction);
                    var sql = "INSERT INTO letters (id, inbox_id, subject, address," +
                        " box_id, message_path)" +
                        " VALUES (@id, @inbox_id, @subject, @address, @box_id, @messagePath)";
                    var cmd = new SqlCommand(sql, Database.GetInstance().connection);
                    cmd.Transaction = transaction;
                    cmd.Parameters.AddWithValue("@id", letterId);
                    cmd.Parameters.AddWithValue("@inbox_id", inboxId);
                    cmd.Parameters.AddWithValue("@subject", message.Subject);
                    cmd.Parameters.AddWithValue("@address", message.From.Mailboxes.FirstOrDefault().Address);
                    cmd.Parameters.AddWithValue("@box_id", boxId);
                    cmd.Parameters.AddWithValue("@messagePath", messagePath);
                    cmd.ExecuteNonQuery();
                }
                transaction.Commit();
            }
            catch(Exception ex)
            {
                //сильно мы поломались
                if (transaction != null)
                    transaction.Rollback();
                MessageBox.Show("Что-то пошло не так:\n" + ex.Message,
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!form_sc.Enabled)
            {
                e.Cancel = true;
                return;
            }
            Application.Exit();
        }

        private void dirs_dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedBoxId = (int)dirs_dgv.Rows[e.RowIndex].Cells[0].Value;
            string boxName = dirs_dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
            button3.Visible = String.Equals(boxName, Helper.Incoming);
            LoadBoxMessages(selectedBoxId, selectedInboxId);
            label1.Text = $"{boxName}:";
        }
        private void LoadBoxMessages(int boxId, int inboxId, string addressesName = "Отправитель")
        {
            if (selectedInboxId == 0) return;
            mails_lv.Items.Clear();
            mails_lv.Columns[1].Text = addressesName;
            try
            {
                var sql = "SELECT l.id, subject, address FROM letters l" +
                    " INNER JOIN boxes b ON l.box_id = b.id" +
                    " WHERE inbox_id = @inbox_id AND box_id = @box_id ORDER BY l.id DESC;";
                var cmd = new SqlCommand(sql, Database.GetInstance().connection);
                cmd.Parameters.AddWithValue("@inbox_id", inboxId);
                cmd.Parameters.AddWithValue("@box_id", boxId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var lvi = new ListViewItem(reader.GetString(1));
                        lvi.SubItems.Add(reader.GetString(2));
                        lvi.SubItems.Add(reader.GetInt32(0).ToString());
                        mails_lv.Items.Add(lvi);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }
        private void inboxes_dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedInboxId = (int) inboxes_dgv.Rows[e.RowIndex].Cells[0].Value;
            SetText(inboxes_dgv.Rows[e.RowIndex].Cells[1].Value.ToString());
            try
            {
                selectedBoxId = Database.GetInstance().GetBoxId(Helper.Incoming);
                label1.Text = "Входящие:";
                button3.Visible = true;
                LoadBoxMessages(selectedBoxId, selectedInboxId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }
        private void SetText(string address)
        {
            Text = $"AMail: {address}";
        }
        private void button3_Click(object sender, EventArgs e)
        {
            
        }
    }
}
    