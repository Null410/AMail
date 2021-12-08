using MimeKit;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace AMail
{
    public partial class CreateLetter : Form
    {
        int letterId;
        MimeMessage loadedMessage;
        List<string> attachments;
        List<string> friends;
        int inboxId;
        public CreateLetter(int inboxId, int letterId = 0)
        {
            InitializeComponent();
            attachments = new List<string>();
            this.letterId = letterId;
            this.inboxId = inboxId;
            LoadFriends();
            if (letterId == 0) return;
            LoadMessage();
            SetMessage();
        }
        void LoadFriends()
        {
            to_cb.Items.Add("(получатель не выбран)");
            friends = Database.GetInstance().GetFriendsWithOutKey(inboxId);
            to_cb.Items.AddRange(friends.ToArray());
            to_cb.SelectedIndex = 0;
        }
        void LoadMessage()
        {
            try
            {
                var messagePath = Database.GetInstance().GetLetterPath(letterId);
                this.loadedMessage = MimeMessage.Load(messagePath);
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
            sbj_tb.Text = loadedMessage.Subject;
            is_encrypt_cb.Checked = loadedMessage.Headers.IndexOf(Helper.HeaderEncrypt) != -1;
            is_ecp_cb.Checked = loadedMessage.Headers.IndexOf(Helper.HeaderECPSign) != -1;
            SetTo(is_encrypt_cb.Checked);
            message_rtb.Text = loadedMessage.HtmlBody != null
                ? loadedMessage.HtmlBody
                : loadedMessage.TextBody;
            foreach (var attachment in loadedMessage.Attachments)
            {
                var fileName = ((MimePart)attachment).FileName;
                if (string.IsNullOrEmpty(fileName)) continue;
                attachments.Add(fileName);
                attachments_lb.Items.Add(new MarkedAttachment(fileName));
            }
            attachments_lb.ClearSelected();
            delete_draft_b.Visible = true;
        }
        void SetTo(bool isEncrypt = false)
        {
            var mailBox = loadedMessage.To.Mailboxes.FirstOrDefault();
            if (mailBox == null)
                return;
            var address = mailBox.Address;
            if (!isEncrypt)
            {
                to_tb.Text = address;
                return;
            }
            to_tb.Visible = false;
            to_cb.Visible = true;
            if (friends.Contains(address))
            {
                to_cb.SelectedItem = address;
            }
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
        private MimeMessage BuildMessage(string from, string to)
        {
            var message = new MimeMessage();
            message.Subject = sbj_tb.Text.Trim();
            message.From.Add(new MailboxAddress("", from));
            if (!String.IsNullOrEmpty(to))
                message.To.Add(new MailboxAddress("", to));
            var builder = new BodyBuilder();
            builder.TextBody = "-";
            builder.HtmlBody = message_rtb.Text.Replace("\n", "<br>");
            //если новый черновик или отправляемое письмо
            if (letterId == 0)
            {
                foreach (var fileName in attachments)
                {
                    try
                    {
                        builder.Attachments.Add(fileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message,
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        continue;
                    }
                }
                message.Body = builder.ToMessageBody();
                return message;
            }
            //изменяем черновик или отправляемое письмо (если выбрано из черновика)
            if (attachments.Count != 0)
            {
                //записать старые вложения которые есть в новом списке
                foreach (var attachment in this.loadedMessage.Attachments)
                {
                    var mimePart = (MimePart)attachment;
                    var fileName = mimePart.FileName;
                    if (string.IsNullOrEmpty(fileName)
                        || !attachments.Contains(fileName)) continue;
                    builder.Attachments.Add(mimePart);
                }
                foreach (MarkedAttachment attachment in attachments_lb.Items)
                {
                    if (attachment.IsOld) continue;
                    try
                    {
                        builder.Attachments.Add(attachment.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message,
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        continue;
                    }
                }
            }
            message.Body = builder.ToMessageBody();
            return message;
        }
        private void save_draft_b_Click(object sender, EventArgs e)
        {
            string messagePath;
            var login = Database.GetInstance().GetInboxLogin(inboxId);
            var to = GetTo();
            var message = BuildMessage(login, to);
            if (is_encrypt_cb.Checked)
            {
                message.Headers.Add(Helper.HeaderEncrypt, "");
            }
            if (is_ecp_cb.Checked)
            {
                message.Headers.Add(Helper.HeaderECPSign, "");
            }
            if (letterId == 0)
            {
                //добавить новый черновик
                try
                {
                    int letterId = Database.GetInstance().GetNewLetterId();
                    messagePath = $@"{Helper.GetInboxDir(login)}\{letterId}.eml";
                    message.WriteTo(messagePath);
                    int boxId = Database.GetInstance().GetBoxId(Helper.Drafts);
                    Database.GetInstance().AddLetter(letterId, inboxId,
                        message.Subject, to, boxId, messagePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                MessageBox.Show("Черновик добавлен!",
                        "Успешно",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                DialogResult = DialogResult.Yes;
                return;
            }

            //перезаписать старый черновик
            try
            {
                messagePath = Database.GetInstance().GetLetterPath(letterId);
                message.WriteTo(messagePath);
                Database.GetInstance().UpdateLetter(letterId, message.Subject, to);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Черновик изменён!",
                        "Успешно",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
            DialogResult = DialogResult.Yes;
        }

        private void attachments_b_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = true;
            if (openFileDialog.ShowDialog() != DialogResult.OK) return;
            foreach (var file in openFileDialog.FileNames)
            {
                if (attachments.Contains(file)
                    || attachments.Contains(System.IO.Path.GetFileName(file)))
                    continue;
                attachments.Add(file);
                attachments_lb.Items.Add(new MarkedAttachment(file, false));
            }
        }

        private void delete_attachment_b_Click(object sender, EventArgs e)
        {
            if (attachments_lb.SelectedItems.Count == 0)
                return;
            var attachment = attachments_lb.SelectedItem;
            attachments.Remove(Convert.ToString(attachment));
            attachments_lb.Items.RemoveAt(attachments_lb.SelectedIndex);
        }
        /// <summary>
        /// Получение адреса из text_box или combo_box
        /// </summary>
        /// <returns>Указанный адрес</returns>
        private string GetTo()
        {
            if (is_encrypt_cb.Checked)
            {
                if (to_cb.SelectedIndex == 0)
                    return String.Empty;
                return to_cb.SelectedItem.ToString().Trim();
            }
            return to_tb.Text.Trim();
        }
        private bool CheckTo(string to)
        {
            if (String.IsNullOrEmpty(to))
            {
                MessageBox.Show("Получатель не указан!",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private void EncryptMessage(ref MimeMessage message, string RSAFileName)
        {
            var symmetricKey = Crypto.GetRandomKey();
            var data = Crypto.Encrypt(Encoding.Default.GetBytes(message.HtmlBody),
                symmetricKey);
            //зашифровать текст сообщения из HTML body
            var builder = new BodyBuilder();
            builder.TextBody = "-";
            builder.HtmlBody = Convert.ToBase64String(data);
            //зашифровать вложения (для каждого свой вектор инициализации) 
            foreach (var attachment in message.Attachments)
            {
                var mimePart = (MimePart)attachment;
                var fileName = mimePart.FileName;
                if (string.IsNullOrEmpty(fileName)) continue;
                using (MemoryStream stream = new MemoryStream())
                {
                    mimePart.Content.DecodeTo(stream);
                    data = Crypto.Encrypt(stream.ToArray(), symmetricKey);
                }
                builder.Attachments.Add(fileName, data);
            }
            var encryptKey = Crypto.EncryptKey(System.IO.File.ReadAllText(RSAFileName), symmetricKey);
            message.Headers.Add(Helper.HeaderEncrypt, Convert.ToBase64String(encryptKey));
            message.Body = builder.ToMessageBody();
        }
        private void SignMessage(ref MimeMessage message, string publicRSAFile,
            string privateRSAFile)
        {
            //подписать приватным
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
            var signature = Crypto.SignHash(File.ReadAllText(privateRSAFile), hash);
            //добавить публичный ключ в Header
            message.Headers.Add(Helper.HeaderECPKey, File.ReadAllText(publicRSAFile));
            //добавить подпись в Header
            message.Headers.Add(Helper.HeaderECPSign, Convert.ToBase64String(signature));
        }
        void CreateSaveECPKeys(string login, string friend, out string publicECPFile,
            out string privateECPFile)
        {
            string friendDir = Helper.GetFriendDir(login, friend);
            //создаем директорию
            Helper.CreateDir(friendDir);
            //формируем ключи и сохраняем по указанным путям
            publicECPFile = Helper.GetKeyPath(friendDir, Helper.PublicSignKey);
            privateECPFile = Helper.GetKeyPath(friendDir, Helper.PrivateSignKey);
            Crypto.SaveRandomRSAKeys(publicECPFile, privateECPFile);
        }
        void GetSetECPKeys(string login, string address, out string publicECPFile,
            out string privateECPFile)
        {
            //проверить наличие пользователя
            int friendId = Database.GetInstance().GetFriendId(address, inboxId);
            //если пользователь не существует сформировать ключи и добавить
            if (friendId == 0)
            {
                CreateSaveECPKeys(login, address, out publicECPFile, out privateECPFile);
                //добавляем в базу пользователя и пути
                Database.GetInstance().AddFriend(inboxId, address, publicECPFile,
                    privateECPFile, true);
            }
            else
            {
                //если получатель существует проверить наличие ключей в БД
                publicECPFile = Database.GetInstance().GetPublicECPPath(friendId);
                privateECPFile = Database.GetInstance().GetPrivateECPPath(friendId);
                //если хоть одного ключа нет
                if (String.IsNullOrEmpty(publicECPFile)
                    || String.IsNullOrEmpty(privateECPFile))
                {
                    CreateSaveECPKeys(login, address, out publicECPFile, out privateECPFile);
                    //обновляем в базе пути
                    Database.GetInstance().UpdateFriendKeys(friendId, publicECPFile,
                        privateECPFile, true);
                }
            }
        }
        private void sent_b_Click(object sender, EventArgs e)
        {
            var to = GetTo();
            if (!CheckTo(to)) return;
            string messagePath;
            var login = Database.GetInstance().GetInboxLogin(inboxId);
            var message = BuildMessage(login, to);
            FormEnabled(false);
            try
            {
                if (is_encrypt_cb.Checked)
                {
                    int friendId = Database.GetInstance().GetFriendId(to, inboxId);
                    var RSAOutPath = Database.GetInstance().GetPublicOutKeyPath(friendId);
                    EncryptMessage(ref message, RSAOutPath);
                    Text = "Письмо зашифровано. Выполнение операции...";
                }
                if (is_ecp_cb.Checked)
                {
                    string publicECPFile, privateECPFile;
                    GetSetECPKeys(login, to, out publicECPFile, out privateECPFile);
                    Text = "Ключи подписи сгенерированы. Выполнение подписи...";
                    SignMessage(ref message, publicECPFile, privateECPFile);
                }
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

            SqlTransaction transaction = null;
            int boxId = Database.GetInstance().GetBoxId(Helper.Outbox);
            Text = "Отправка письма. Выполнение операции...";
            if (letterId == 0)
            {
                //отправить новое сообщение
                try
                {
                    int letterId = Database.GetInstance().GetNewLetterId();
                    messagePath = $@"{Helper.GetInboxDir(login)}\{letterId}.eml";
                    transaction = Database.GetInstance().connection.BeginTransaction("SendMessage");
                    Database.GetInstance().AddLetter(letterId, inboxId,
                        message.Subject, to, boxId, messagePath, transaction);
                    Client.GetInstance().SendMessage(message);
                    Text = "Синхронизация отправленных. Выполнение операции...";
                    bool isOutboxSent = Client.GetInstance().MessageToSent(message);
                    message.WriteTo(messagePath);
                    transaction.Commit();
                    if (!isOutboxSent)
                    {
                        MessageBox.Show("Письмо отправленно получателю," +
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
                MessageBox.Show("Сообщение отправлено!",
                        "Успешно",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                DialogResult = DialogResult.Yes;
                return;
            }
            //отправить из черновика
            try
            {
                messagePath = Database.GetInstance().GetLetterPath(letterId);
                transaction = Database.GetInstance().connection.BeginTransaction("SendDraftMessage");
                Database.GetInstance().UpdateLetter(letterId, message.Subject, to, transaction);
                Database.GetInstance().ChangeLetterBox(letterId, boxId, transaction);
                Client.GetInstance().SendMessage(message);
                Text = "Синхронизация отправленных. Выполнение операции...";
                bool isOutboxSent = Client.GetInstance().MessageToSent(message);
                message.WriteTo(messagePath);
                transaction.Commit();
                if (!isOutboxSent)
                {
                    MessageBox.Show("Сообщение отправленно получателю," +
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
            MessageBox.Show("Письмо отправлено из черновиков!",
                        "Успешно",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
            DialogResult = DialogResult.Yes;
        }
        void FormEnabled(bool isEnabled = true)
        {
            Enabled = isEnabled;
            Text = isEnabled ? "Письмо" : "Выполнение операции...";
        }
        struct MarkedAttachment
        {
            public string FileName;
            public bool IsOld;
            public MarkedAttachment(string fileName, bool isOld = true)
            {
                FileName = fileName;
                IsOld = isOld;
            }
            public override string ToString()
            {
                return FileName;
            }
        }

        private void delete_draft_b_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Черновик будет навсегда удален!" +
                " Удалить черновик?",
                "Удаление черновика",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            try
            {
                var messagePath = Database.GetInstance().GetLetterPath(letterId);
                Database.GetInstance().DeleteLetter(letterId);
                Helper.DeleteLetter(messagePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Черновик удалён!",
                "Успешно",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            DialogResult = DialogResult.Yes;
        }
    }
}
