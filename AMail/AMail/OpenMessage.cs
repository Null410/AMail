using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MimeKit;

namespace AMail
{
    public partial class OpenMessage : Form
    {
        int letterId;
        int inboxId;
        bool isEncrypted;
        bool isECP;
        MimeMessage message;

        public OpenMessage(string boxName, int letterId, int inboxId)
        {
            InitializeComponent();
            this.letterId = letterId;
            this.inboxId = inboxId;
            LoadMessage();
            InitializeForm(boxName);
            SetMessage();
        }
        void LoadMessage()
        {
            try
            {
                var messagePath = Database.GetInstance().GetLetterPath(letterId);
                this.message = MimeMessage.Load(messagePath);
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
        void SetKeySentOrRequest()
        {
            //если запрос ключа
            if (message.Headers.IndexOf(Helper.HeaderKeyRequest) != -1)
            {
                sent_receive_key_b.Text = "Отправить ключ";
                sent_receive_key_b.Click += sent_key_b_Click;
                sent_receive_key_b.Visible = true;
                return;
            }
            //если ключ пришёл
            if (message.Headers.IndexOf(Helper.HeaderKeySent) != -1)
            {
                sent_receive_key_b.Text = "Принять ключ";
                sent_receive_key_b.Click += receive_key_b_Click;
                sent_receive_key_b.Visible = true;
                return;
            }
        }
        void InitializeForm(string boxName)
        {
            isEncrypted = message.Headers.IndexOf(Helper.HeaderEncrypt) != -1;
            is_encrypt_cb.Checked = isEncrypted;
            isECP = message.Headers.IndexOf(Helper.HeaderECPSign) != -1;
            date_l.Text += message.Date;
            is_ecp_cb.Checked = isECP;
            try
            {
                switch (boxName)
                {
                    case Helper.Incoming:
                        decrypt_b.Visible = ecp_b.Visible = true;
                        decrypt_b.Enabled = isEncrypted;
                        ecp_b.Enabled = isECP;
                        delete_b.Click += trash_Click;
                        SetKeySentOrRequest();
                        break;
                    case Helper.Outbox:
                        delete_b.Click += trash_Click;
                        break;
                    case Helper.Trash:
                        restore_b.Visible = true;
                        delete_b.Click += delete_Click;
                        break;
                    default:
                        throw new Exception("Unexpected box!");
                }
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
        void SetMessage()
        {
            sbj_l.Text = message.Subject;
            if (sbj_l.Text.Trim().Length == 0)
            {
                sbj_l.Text = "(без темы)";
            }
            from_l.Text = message.From.ToString();
            to_l.Text = message.To.ToString();
            message_wb.DocumentText = message.HtmlBody != null 
                ? message.HtmlBody 
                : message.TextBody;
            var attachments = new List<string>();
            foreach (var attachment in message.Attachments)
            {
                var fileName = ((MimePart)attachment).FileName;
                if (string.IsNullOrEmpty(fileName)) continue;
                attachments.Add(fileName);
            }
            attachments_lb.DataSource = attachments;
            splitContainer1.Panel2Collapsed = attachments.Count == 0;
            attachments_lb.ClearSelected();
        }
        private void delete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Удалить письмо из корзины?",
                "Удаление письма",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            try
            {
                var path = Database.GetInstance().GetLetterPath(letterId);
                Database.GetInstance().DeleteLetter(letterId);
                Helper.DeleteLetter(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Сообщение удалено из корзины!",
                "Успешно",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            DialogResult = DialogResult.Yes;
        }
        private void trash_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Переместить письмо в корзину?",
                "Удаление письма",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            try
            {
                //переместить в корзину
                int trashId = Database.GetInstance().GetBoxId(Helper.Trash);
                Database.GetInstance().ChangeLetterBox(letterId, trashId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Сообщение перемещено в корзину!",
                "Успешно",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            DialogResult = DialogResult.Yes;
        }

        private void is_encrypt_cb_Click(object sender, EventArgs e)
        {
            is_encrypt_cb.Checked = isEncrypted;
        }

        private void is_ecp_cb_CheckedChanged(object sender, EventArgs e)
        {
            is_ecp_cb.Checked = isECP;
        }

        private void restore_b_Click(object sender, EventArgs e)
        {
            try
            {
                bool isSent = Database.GetInstance().IsSentLetter(letterId);
                string boxName = isSent ? Helper.Outbox : Helper.Incoming;
                int boxId = Database.GetInstance().GetBoxId(boxName);
                Database.GetInstance().ChangeLetterBox(letterId, boxId);
                MessageBox.Show($"Сообщение перемещено в папку \"{boxName}\"!",
                "Успешно",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                DialogResult = DialogResult.Yes;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                return;
            }
        }

        private void attachments_b_Click(object sender, EventArgs e)
        {
            var folderDialog = new FolderBrowserDialog();
            folderDialog.Description = "Выберите папку для сохранения вложений письма";
            if (folderDialog.ShowDialog() != DialogResult.OK) return;
            var folder = folderDialog.SelectedPath;
            try
            { 
                foreach (var attachment in message.Attachments)
                {
                    var mimePart = (MimePart)attachment;
                    using(var stream = System.IO.File.Create($@"{folder}\{mimePart.FileName}"))
                    {
                        mimePart.Content.DecodeTo(stream);
                    }
                }
                MessageBox.Show($"Вложения загружены:\n \"{folder}\"",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                return;
            }
        }
        private void CreateSaveInKeys(string login, string friend, out string publicPath, out string privatePath)
        {
            string friendDir = Helper.GetFriendDir(login, friend);
            //создаем директорию
            Helper.CreateDir(friendDir);
            //формируем ключи и сохраняем по указанным путям
            publicPath = Helper.GetKeyPath(friendDir, Helper.PublicInKey);
            privatePath = Helper.GetKeyPath(friendDir, Helper.PrivateInKey);
            Crypto.SaveRandomRSAKeys(publicPath, privatePath);  
        }
        public MimeMessage BuildKeyMessage(string publicKeyPath, string from, string to)
        {
            var message = new MimeMessage();
            message.Subject = "Отправка публичного ключа для шифрования";
            message.From.Add(new MailboxAddress("", from));
            message.To.Add(new MailboxAddress("", to));
            message.Headers.Add(Helper.HeaderKeySent, "Public key sent");
            var builder = new BodyBuilder();
            var text = $"Ваш запрос на получение публичного ключа от {from}" +
                " одобрен пользователем! Подвердите принятие ключа для шифрования.";
            builder.TextBody = text;
            builder.HtmlBody = text;
            builder.Attachments.Add(publicKeyPath);
            message.Body = builder.ToMessageBody();
            return message;
        }
        private void sent_key_b_Click(object sender, EventArgs e)
        {
            SqlTransaction transaction = null;
            try
            {
                FormEnabled(false);
                //проверить наличие пользователя
                var address = message.From.Mailboxes.FirstOrDefault().Address;
                int friendId = Database.GetInstance().GetFriendId(address, inboxId);
                var login = Database.GetInstance().GetInboxLogin(inboxId);
                string publicPath, privatePath;
                //если пользователь не существует сформировать ключи и добавить
                if (friendId == 0)
                {
                    CreateSaveInKeys(login, address, out publicPath, out privatePath);
                    //добавляем в базу пользователя и пути
                    Database.GetInstance().AddFriend(inboxId, address, publicPath,
                        privatePath);
                }
                else
                {
                    //если получатель существует проверить наличие ключа в БД in_key_path
                    publicPath = Database.GetInstance().GetPublicInKeyPath(friendId);
                    //если ключа нет
                    if (publicPath == String.Empty)
                    {
                        CreateSaveInKeys(login, address, out publicPath, out privatePath);
                        //обновляем в базе пути
                        Database.GetInstance().UpdateFriendInKeys(friendId, publicPath,
                            privatePath);
                    }
                }
                Text = "Ключи сгенерированы. Выполнение операции...";
                //отправить ключ собеседнику и добавить письмо на сервер
                int boxId = Database.GetInstance().GetBoxId(Helper.Outbox);
                int letterId = Database.GetInstance().GetNewLetterId();
                var messagePath = $@"{Helper.GetInboxDir(login)}\{letterId}.eml";
                var keyMessage = BuildKeyMessage(publicPath, login, address);
                transaction = Database.GetInstance().connection.BeginTransaction("SendPublicKey");
                Database.GetInstance().AddLetter(letterId, inboxId,
                    keyMessage.Subject, address, boxId, messagePath, transaction);
                Client.GetInstance().SendMessage(keyMessage);
                bool isOutboxSent = Client.GetInstance().MessageToSent(keyMessage);
                keyMessage.WriteTo(messagePath);
                transaction.Commit();
                if (!isOutboxSent)
                {
                    MessageBox.Show("Письмо с ключом отправлено получателю," +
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
                FormEnabled();
                return;
            }
            FormEnabled();
            MessageBox.Show("Письмо с ключом отправлено!",
                        "Успешно",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
            DialogResult = DialogResult.Yes;
        }
        public void SaveOutKey(string login, string friend, MimePart mimePart, out string publicKeyPath)
        {
            string friendDir = Helper.GetFriendDir(login, friend);
            //создаем директорию, если нет
            Helper.CreateDir(friendDir);
            //получаем путь и сохраняем ключ
            publicKeyPath = Helper.GetKeyPath(friendDir, Helper.PublicOutKey);
            using (var stream = System.IO.File.Create(publicKeyPath))
            {
                mimePart.Content.DecodeTo(stream);
            }
        }
        private void receive_key_b_Click(object sender, EventArgs e)
        {
            //пользователь отправил нам его in key
            string keyFileName = Helper.PublicInKey;
            MimePart mimePart = null;
            foreach (var attachment in message.Attachments)
            {
                if (((MimePart)attachment).FileName.Equals(keyFileName))
                {
                    mimePart = (MimePart)attachment;
                    break;
                }
            }
            if (mimePart == null)
            {
                MessageBox.Show("Публичный ключ не найден!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                //проверить наличие пользователя
                var address = message.From.Mailboxes.FirstOrDefault().Address;
                int friendId = Database.GetInstance().GetFriendId(address, inboxId);
                var login = Database.GetInstance().GetInboxLogin(inboxId);
                string publicPath;
                //если пользователь не существует сформировать ключи и добавить
                if (friendId == 0)
                {
                    //добавляем в базу пользователя и путь к его открытому ключу
                    SaveOutKey(login, address, mimePart, out publicPath);
                    Database.GetInstance().AddFriend(inboxId, address, publicPath);
                }
                else
                {
                    //если получатель существует проверить наличие ключа в БД out_key_path
                    publicPath = Database.GetInstance().GetPublicOutKeyPath(friendId);
                    //если ключ есть, спросить о перезаписи
                    if (publicPath != String.Empty || System.IO.File.Exists(publicPath))
                    {
                        var result = MessageBox.Show("Публичный ключ пользователя уже существует!\n" +
                            "Перезаписать ключ?",
                            "Внимание",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);
                        if (result != DialogResult.Yes) return;
                    }
                    SaveOutKey(login, address, mimePart, out publicPath);
                    //обновляем в базе путь
                    Database.GetInstance().UpdateFriendOutKey(friendId, publicPath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Ключ пользователя сохранен!",
                        "Успешно",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
            Close();
        }
        void FormEnabled(bool isEnabled = true)
        {
            Enabled = isEnabled;
            Text = isEnabled ? "Письмо" : "Выполнение операции...";
        }

        private void decrypt_b_Click(object sender, EventArgs e)
        {
            var from = message.From.Mailboxes.FirstOrDefault().Address;
            int friendId = Database.GetInstance().GetFriendId(from, inboxId);
            string RSAInPath;
            var answer = MessageBox.Show("Выбрать другой приватный ключ?",
                "Расшифровать сообщение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (answer == DialogResult.Yes)
            {
                var openFileDialog = new OpenFileDialog();
                openFileDialog.Title = "Выбор приватного ключа";
                var result = openFileDialog.ShowDialog();
                if (result != DialogResult.OK) return;
                RSAInPath = openFileDialog.FileName;
            }
            else
            {
                RSAInPath = Database.GetInstance().GetPrivateInKeyPath(friendId);
            }
            //расшифровать текст и добавить на форму
            try
            {
                DecryptMessage(RSAInPath);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            SetMessage();
            decrypt_b.Enabled = false;
        }
        private void DecryptMessage(string RSAFileName)
        {
            var encryptedKey = message.Headers[message.Headers
                .IndexOf(Helper.HeaderEncrypt)].Value;
            var symmetricKey = Crypto.DecryptKey(System.IO.File.ReadAllText(RSAFileName),
                Convert.FromBase64String(encryptedKey));
            //расшифровать текст сообщения из HTML body
            var data = Crypto.Decrypt(Convert.FromBase64String(message.HtmlBody),
                symmetricKey);//Encording.Default.
            var builder = new BodyBuilder();
            builder.TextBody = "-";
            builder.HtmlBody = Encoding.Default.GetString(data);
            //расшифровать вложения
            foreach (var attachment in message.Attachments)
            {
                var mimePart = (MimePart)attachment;
                var fileName = mimePart.FileName;
                if (string.IsNullOrEmpty(fileName)) continue;
                using (MemoryStream stream = new MemoryStream())
                {
                    mimePart.Content.DecodeTo(stream);
                    data = Crypto.Decrypt(stream.ToArray(), symmetricKey);
                }
                builder.Attachments.Add(fileName, data);
            }
            message.Body = builder.ToMessageBody();
        }

        private void ecp_b_Click(object sender, EventArgs e)
        {
            var messagePath = Database.GetInstance().GetLetterPath(letterId);
            if (VerifyMessage(MimeMessage.Load(messagePath)))
            {
                MessageBox.Show("Подпись прошла проверку!",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }
            MessageBox.Show("Подпись не прошла проверку!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
        }
        private bool VerifyMessage(MimeMessage message)
        {
            var publicRSA = message.Headers[message.Headers
                .IndexOf(Helper.HeaderECPKey)].Value;
            var signature = Convert.FromBase64String(message.Headers[message.Headers
                .IndexOf(Helper.HeaderECPSign)].Value);
            byte[] hash;
            using (var stream = new MemoryStream())
            {
                byte[] tmp = Encoding.Default.GetBytes(message.HtmlBody);
                stream.Write(tmp, 0, tmp.Length); 
                tmp = Encoding.Default.GetBytes(message.TextBody);
                stream.Write(tmp, 0, tmp.Length);
                foreach (var a in message.Attachments)
                {
                    if (a is MessagePart) continue;
                    var part = (MimePart)a;
                    part.Content.DecodeTo(stream);
                }
                hash = SHA512.Create().ComputeHash(stream.ToArray());
            }
            return Crypto.VerifyHash(publicRSA, hash, signature);
        }
    }
}
