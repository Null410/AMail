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
                form_p.Enabled = menuStrip1.Enabled = true;
                Text = "AMail";
                return;
            }
            Text = "Выполнение операции...";
            form_p.Enabled = menuStrip1.Enabled = false;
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
    }
}
    