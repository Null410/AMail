using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MimeKit;

namespace AMail
{
    public partial class OpenMessage : Form
    {
        int letterId;
        bool isEncrypted;
        bool isECP;
        MimeMessage message;

        public OpenMessage(string boxName, int letterId)
        {
            InitializeComponent();
            this.letterId = letterId;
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
            isECP = message.Headers.IndexOf(Helper.HeaderECP) != -1;
            date_l.Text += message.Date;
            is_ecp_cb.Checked = isECP;
            try
            {
                switch (boxName)
                {
                    case Helper.Incoming:
                        encrypt_b.Visible = ecp_b.Visible = true;
                        encrypt_b.Enabled = isEncrypted;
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
        private void sent_key_b_Click(object sender, EventArgs e)
        {
            //проверить наличие ключа для получателя в БД in_key
            //сформировать ключ, если не существует и добавить в базу
            //отправить ключ собеседнику и добавить письмо на сервер
        }
        private void receive_key_b_Click(object sender, EventArgs e)
        {
            //проверить наличие ключа в БД
            //добавить или перезаписать ключ в БД out_key
            //сохранить в папке собеседника
            //теперь можем отправлять ему зашифрованные письма!
        }
    }
}
