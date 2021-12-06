using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AMail
{
    public partial class MainForm : Form
    {
        private SystemData systemData;
        private int selectedInboxId;
        private int selectedBoxId;
        private string selectedBoxName;
        private Inbox selectedInbox;
        public MainForm(SystemData systemData)
        {
            InitializeComponent();
            InitializeDirs();
            InitializeInboxes();
            selectedInbox = null;
            selectedBoxName = null;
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
                inboxes_dgv.DataSource = dt;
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
                    FormEnabled(false);
                    var isLogin = await Task.Run(() => Login(addInbox.ResultInbox));
                    FormEnabled(true);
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
        private void FormEnabled(bool isEnabled = true)
        {
            if (isEnabled)
            {
                toolStripProgressBar1.Visible = false;
                form_sc.Enabled = menuStrip1.Enabled = true;
                SetText(selectedInbox != null ? selectedInbox.Login : null);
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
            int lastUID;
            try
            {
                messages = Client.GetInstance().LoginFirst(out lastUID);
                if (messages == null)
                    return false;
                //зашифровать пароль аккаунта
                inbox.Password = systemData.EncryptInboxPassword(inbox.Password);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Проверьте данные и подключение к интернету:\n" + ex.Message,
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                return false;
            }
            SqlTransaction transaction = null;
            try
            {
                //сформировать и сохранить ключи для подписи
                var dirECP = Helper.GetECPDir(inbox.Login);
                var publicECP = Helper.GetKeyPath(dirECP, Helper.PublicSignKey);
                var privateECP = Helper.GetKeyPath(dirECP, Helper.PrivateSignKey);
                Crypto.SaveRandomRSAKeys(publicECP, privateECP);
                //начать транзакцию (в случае ошибки откатиться, папка аккаунта удалится при создании)
                transaction = Database.GetInstance().connection.BeginTransaction("AddInboxTransaction");
                //добавить аккаунт
                var inboxId = Database.GetInstance().AddInbox(inbox, lastUID, publicECP,
                    privateECP, transaction);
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
                    Database.GetInstance().AddLetter(letterId, inboxId, message.Subject,
                        message.From.Mailboxes.FirstOrDefault().Address,
                        boxId, messagePath, transaction);
                }
                transaction.Commit();
            }
            catch (Exception ex)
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
            if (selectedInboxId == 0) return;
            selectedBoxId = (int)dirs_dgv.Rows[e.RowIndex].Cells[0].Value;
            selectedBoxName = dirs_dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
            button3.Visible = String.Equals(selectedBoxName, Helper.Incoming);
            LoadBoxMessages(selectedBoxId, selectedInboxId, GetColumnName(selectedBoxName));
            box_l.Text = $"{selectedBoxName}:";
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
                        var subject = reader.GetString(1);
                        if (subject.Trim().Length == 0)
                            subject = "(без темы)";
                        var lvi = new ListViewItem(subject);
                        var address = reader.GetString(2);
                        if (address.Trim().Length == 0)
                            address = "(не указан)";
                        lvi.SubItems.Add(address);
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
            selectedInboxId = (int)inboxes_dgv.Rows[e.RowIndex].Cells[0].Value;
            SetText(inboxes_dgv.Rows[e.RowIndex].Cells[1].Value.ToString());
            try
            {
                selectedBoxName = Helper.Incoming;
                selectedBoxId = Database.GetInstance().GetBoxId(selectedBoxName);
                box_l.Text = $"{selectedBoxName}:";
                button3.Visible = true;
                selectedInbox = Database.GetInstance().GetInbox(selectedInboxId);
                selectedInbox.Password = systemData.DecryptInboxPassword(selectedInbox.Password);
                Client.SetInboxParameters(selectedInbox);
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
        private void SetText(string address = null)
        {
            Text = "AMail";
            if (address != null)
            {
                Text += $": {address}";
            }
        }
        private async void button3_Click(object sender, EventArgs e)
        {
            SqlTransaction transaction = null;
            try
            {
                transaction = Database.GetInstance().connection.BeginTransaction("AddInboxTransaction");
                FormEnabled(false);
                await Task.Run(() => ResetIncoming(transaction));
                transaction.Commit();
                LoadBoxMessages(selectedBoxId, selectedInboxId);
                FormEnabled();
            }
            catch (Exception ex)
            {
                if (transaction != null)
                    transaction.Rollback();
                MessageBox.Show(ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                FormEnabled();
            }
        }
        private void ResetIncoming(SqlTransaction transaction)
        {
            //получить последний UID 
            int lastUID = Database.GetInstance().GetLastUID(selectedInboxId, transaction);
            //получить сообщения
            var messages = Client.GetInstance().GetNewMessages(ref lastUID);
            foreach (var message in messages)
            {
                //получаем id сообщения
                int letterId = Database.GetInstance().GetNewLetterId(transaction);
                //сохраняем сообщение
                var messagePath = $@"{Helper.GetInboxDir(selectedInbox.Login)}\{letterId}.eml";
                message.WriteTo(messagePath);
                //добавляем в базу
                var boxId = Database.GetInstance().GetBoxId(Helper.Incoming, transaction);
                Database.GetInstance().AddLetter(letterId, selectedInboxId,
                    message.Subject,
                    message.From.Mailboxes.FirstOrDefault().Address,
                    boxId, messagePath, transaction);
                Database.GetInstance().ChangeLastUID(selectedInboxId, lastUID, transaction);
            }
        }

        private async void dltInbox_btn_Click(object sender, EventArgs e)
        {
            if (inboxes_dgv.SelectedRows.Count == 0) return;
            var inboxId = (int)inboxes_dgv.SelectedRows[0].Cells[0].Value;
            var inboxAddress = inboxes_dgv.SelectedRows[0].Cells[1].Value.ToString();
            var result = MessageBox.Show($"Удалить также письма аккаунта {inboxAddress}?",
                "Удаление аккаунта",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);
            if (result == DialogResult.Cancel)
                return;
            bool rmvLetters = result == DialogResult.Yes;
            try
            {
                FormEnabled(false);
                await Task.Run(() => Database.GetInstance().DeleteInbox(inboxId));
                if (rmvLetters)
                {
                    Helper.DeleteIboxDir(inboxAddress);
                }
                FormEnabled();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                FormEnabled();
                return;
            }
            //если выбран
            if (inboxId == selectedInboxId)
            {
                mails_lv.Items.Clear();
                box_l.Text = "Письма:";
                button3.Visible = false;
                selectedBoxId = selectedBoxId = 0;
                selectedInbox = null;
                selectedBoxName = null;
            }
            InitializeInboxes();
            MessageBox.Show("Аккаунт удален!",
                        "Успешно",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
        }
        private async void cngInbox_btn_Click(object sender, EventArgs e)
        {
            if (inboxes_dgv.SelectedRows.Count == 0) return;
            var inboxId = (int)inboxes_dgv.SelectedRows[0].Cells[0].Value;
            try
            {
                var inbox = Database.GetInstance().GetInbox(inboxId);
                inbox.Password = systemData.DecryptInboxPassword(inbox.Password);
                using (var changeInbox = new AddChangeInbox(inbox))
                {
                    do
                    {
                        var result = changeInbox.ShowDialog();
                        if (result != DialogResult.Yes)
                            return;
                        FormEnabled(false);
                        var isChange = await Task.Run(() => ChangeInbox(inboxId,
                            changeInbox.ResultInbox));
                        FormEnabled(true);
                        if (isChange) break;
                    } while (true);
                    InitializeInboxes();
                    MessageBox.Show("Аккаунт измененён!",
                                "Успешно",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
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
        private bool ChangeInbox(int inboxId, Inbox inbox)
        {
            try
            {
                Client.TryLogin(inbox);
                inbox.Password = systemData.EncryptInboxPassword(inbox.Password);
                Database.GetInstance().ChangeInbox(inboxId, inbox);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Проверьте данные и подключение к интернету:\n" + ex.Message,
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private async void mails_lv_DoubleClick(object sender, EventArgs e)
        {
            if (mails_lv.SelectedItems.Count == 0) return;
            int letterId = Int32.Parse(mails_lv.SelectedItems[0].SubItems[2].Text);
            if (!String.Equals(selectedBoxName, Helper.Drafts))
            {
                using (var openMessage = new OpenMessage(selectedBoxName, letterId, selectedInboxId))
                {
                    var result = openMessage.ShowDialog();
                    if (result != DialogResult.Yes) return;
                    LoadBoxMessages(selectedBoxId, selectedInboxId,
                       mails_lv.Columns[1].Text);
                }
                return;
            }
            //если черновики
            var resultCreate = new CreateLetter(selectedInboxId, letterId).ShowDialog();
            if (resultCreate == DialogResult.Cancel) return;
            LoadBoxMessages(selectedBoxId, selectedInboxId, GetColumnName(selectedBoxName));
        }
        private string GetColumnName(string boxName)
        {
            switch (boxName)
            {
                case Helper.Incoming:
                    return "Отправитель";
                case Helper.Outbox:
                    return "Получатель";
                case Helper.Drafts:
                    return "Получатель";
                case Helper.Trash:
                    return "Отправитель/Получатель";
                default:
                    throw new Exception("Unknown box!");
            }
        }
        private void новоеПисьмоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedInboxId == 0) return;
            var result = new CreateLetter(selectedInboxId).ShowDialog();
            if (result == DialogResult.Cancel) return;
            LoadBoxMessages(selectedBoxId, selectedInboxId, GetColumnName(selectedBoxName));
        }

        private void запросПубличногоКлючаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedInboxId == 0) return;
            _ = new RequestKey(selectedInboxId, selectedInbox.Login).ShowDialog();
        }

        private void изменитьПарольToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var changePasword = new ChangePassword();
            do
            {
                var result = changePasword.ShowDialog();
                if (result != DialogResult.Yes) return;
                FormEnabled(false);
                SqlTransaction transaction = null;
                try
                {
                    if (!systemData.CheckPassword(changePasword.OldPassword))
                    {
                        //Пароль клиента не совпал
                        FormEnabled();
                        MessageBox.Show("Проверьте пароль клиента!",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        FormEnabled();
                        continue;
                    }
                    var accounts = Database.GetInstance().GetInboxesPasswords();
                    transaction = Database.GetInstance().connection.BeginTransaction("ChangePasswords");
                    foreach (var acc in accounts)
                    {
                        var newPassword = systemData.RencryptWithPassword(acc.Password,
                            changePasword.NewPassword);
                        Database.GetInstance().SetInboxPassword(acc.Id, newPassword,
                            transaction);
                    }
                    systemData.ChangePassword(changePasword.OldPassword,
                        changePasword.NewPassword);
                    transaction.Commit();
                    FormEnabled();
                    break;
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                        transaction.Rollback();
                    FormEnabled();
                    MessageBox.Show(ex.Message,
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    continue;
                }
            }
            while (true);
            if (selectedInboxId != 0)
            {
                mails_lv.Items.Clear();
                box_l.Text = "Письма:";
                button3.Visible = false;
                selectedBoxId = selectedBoxId = 0;
                selectedInbox = null;
                selectedBoxName = null;
            }
            MessageBox.Show("Пароль клиента измененён!",
                "Успешно",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void сгенерироватьНовуюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedInboxId == 0) return;

            var result = MessageBox.Show("Обновить электронную цифровую подпись?",
                "Внимание",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            SqlTransaction transaction = null;
            FormEnabled(false);
            try
            {
                //сформировать и сохранить ключи для подписи
                var dirECP = Helper.GetECPDir(selectedInbox.Login);
                var publicECP = Helper.GetKeyPath(dirECP, Helper.PublicSignKey);
                var privateECP = Helper.GetKeyPath(dirECP, Helper.PrivateSignKey);
                transaction = Database.GetInstance().connection.BeginTransaction("ChangeECP");
                Database.GetInstance().UpdateECPKeys(selectedInboxId, publicECP,
                    privateECP, transaction);
                Crypto.SaveRandomRSAKeys(publicECP, privateECP);
                transaction.Commit();
                FormEnabled();
                MessageBox.Show("Подпись обновлена!\n" +
                    $"Публичный ключ: {publicECP}\n" +
                    $"Приватный ключ: {privateECP}\n",
                "Успешно",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (transaction != null)
                    transaction.Rollback();
                MessageBox.Show(ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                FormEnabled();
            }
        }
    }
    public struct IndexItem
    {
        public int Id;
        public byte[] Password;
        public IndexItem(int id, byte[] password)
        {
            Id = id;
            Password = password;
        }
    }
}
