using MimeKit;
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
    public partial class RequestKey : Form
    {
        int inboxId;
        List<string> friends;
        string login;
        public RequestKey(int inboxId, string login)
        {
            InitializeComponent();
            this.inboxId = inboxId;
            this.login = login;
            InitializeForm();
        }
        public void InitializeForm()
        {
            friends = Database.GetInstance().GetFriendsWithOutKey(inboxId);
            friends_lb.DataSource = friends;
            textBox1.Text = $"Пользователь {login} желает начать с Вами зашифрованную переписку." +
                " Подтвердите генерацию и/или отправку публичного ключа шифрования" +
                $" для пользователя {login}.";
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var address = address_tb.Text.Trim();
            if (friends.Contains(address))
            {
                MessageBox.Show("Ключ пользователя уже получен!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            if (address.Equals(login))
            {
                MessageBox.Show("Введен Ваш собственный адрес!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            //добавить в БД письмо и отправить
            SqlTransaction transaction = null;

            Enabled = false;
            try
            {
                int boxId = Database.GetInstance().GetBoxId(Helper.Outbox);
                int letterId = Database.GetInstance().GetNewLetterId();
                var messagePath = $@"{Helper.GetInboxDir(login)}\{letterId}.eml";
                transaction = Database.GetInstance().connection.BeginTransaction("SendKeyRequest");
                var message = BuildMessage(address);
                Database.GetInstance().AddLetter(letterId, inboxId,
                    message.Subject, address, boxId, messagePath, transaction);
                Client.GetInstance().SendMessage(message);
                bool isOutboxSent = Client.GetInstance().MessageToSent(message);
                message.WriteTo(messagePath);
                transaction.Commit();
                if (!isOutboxSent)
                {
                    MessageBox.Show("Запрос отправлен получателю," +
                        " но может отсутствовать в папке на сервере!",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    transaction.Rollback();
                }
                MessageBox.Show(ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Enabled = true;
                return;
            }
            Enabled = true;
            MessageBox.Show("Запрос отправлен!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            DialogResult = DialogResult.Yes;
            return;
        }
    
        private MimeMessage BuildMessage(string to)
        {
            var message = new MimeMessage();
            message.Subject = label1.Text;
            message.From.Add(new MailboxAddress("", login));
            message.To.Add(new MailboxAddress("", to));
            message.Headers.Add(Helper.HeaderKeyRequest, "Public key request");
            var builder = new BodyBuilder();
            builder.TextBody = textBox1.Text;
            builder.HtmlBody = textBox1.Text;
            message.Body = builder.ToMessageBody();
            return message;
        }
    }
}
