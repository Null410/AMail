using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Security.Cryptography;

namespace AMail
{
    public partial class ClientEnter : Form
    {
        string FileName = "password";
        string password;
        byte[] passwordHash;
        public ClientEnter(bool changePassword = false)
        {
            InitializeComponent();
            InitializeForm();
        }
        void InitializeForm()
        {
            if (!File.Exists(FileName))
            {
                menuStrip1.Enabled = false;
                Text = "Регистрация";
                button1.Text = "Ввести пароль";
                button1.Click += reg_button_Click;
                return;
            }
            passwordHash = File.ReadAllBytes(FileName);
            Text = "Вход";
            button1.Text = "Ввести пароль";
            button1.Click += enter_button_Click;
        }
        private void enter_button_Click(object sender, EventArgs e)
        {
            if (!CheckPassword()) return;
            //проверить пароль
            try
            {
                if (!Helper.CompareSHA512(passwordHash, password))
                {
                    MessageBox.Show("Проверьте пароль и повторите попытку!",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                        return;
                }
                //вход
                OpenMainForm();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                Close();
            }
            
        }
        private void reg_button_Click(object sender, EventArgs e)
        {
            if (!CheckPassword()) return;
            File.WriteAllBytes(FileName, Helper.GetSHA512(password));
            //удалить папку, если существует
            string dir = "Inboxes";
            if (Directory.Exists(dir))
            {
                Directory.Delete(dir, true);
            }
            Directory.CreateDirectory(dir);
            MessageBox.Show("Регистрация прошла успешно!",
               "Успешно",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information);
            OpenMainForm();
        }
        bool CheckPassword()
        {
            password = textBox1.Text.Trim();
            if (password.Length != 0) 
                return true;
            MessageBox.Show("Введите пароль!",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }
        void OpenMainForm()
        {
            textBox1.Clear();
            Hide();
            _ = new MainForm(password).ShowDialog();
            Show();
        }
    }
}
