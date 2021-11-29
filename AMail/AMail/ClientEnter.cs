using System;
using System.Windows.Forms;
using System.IO;

namespace AMail
{
    public partial class ClientEnter : Form
    {
        SystemData systemData;
        public ClientEnter()
        {
            InitializeComponent();
            InitializeForm(File.Exists(Helper.SystemFile));
        }
        void InitializeForm(bool isEnter)
        {
            if (!isEnter)
            {
                menuStrip1.Enabled = false;
                Text = "Регистрация";
                button1.Text = "Ввести пароль";
                button1.Click += reg_button_Click;
                return;
            }
            try
            {
                systemData = SystemData.LoadData();
                Text = "Вход";
                button1.Text = "Ввести пароль";
                button1.Click += enter_button_Click;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Системный файл повреждён!\n" + ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                Close();
            }
        }
        private void enter_button_Click(object sender, EventArgs e)
        {
            string password = textBox1.Text;
            //проверить пароль
            if (!systemData.TrySetPassword(password))
            {
               MessageBox.Show("Проверьте пароль и повторите попытку!",
                     "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            OpenMainForm();
            
        }
        private void reg_button_Click(object sender, EventArgs e)
        {
            try
            {
                string password = textBox1.Text;
                var systemData = new SystemData(password);
                systemData.SaveData();
                if (Directory.Exists(Helper.IndoxesDir))
                {
                    Directory.Delete(Helper.IndoxesDir, true);
                }
                Directory.CreateDirectory(Helper.IndoxesDir);
                Database.GetInstance().DeleteInboxes();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Что-то пошло не так!\n" +
                    ex.Message,
                     "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
            MessageBox.Show("Регистрация прошла успешно!",
               "Успешно",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information);
            OpenMainForm();
        }
        void OpenMainForm()
        {
            textBox1.Clear();
            Hide();
            _ = new MainForm(systemData).ShowDialog();
            Close();
        }

        private void сброситьПарольToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var answer = MessageBox.Show("Все данные будут потеряны! Сбросить пароль?",
               "Сброс пароля",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;
            try
            {
                Database.GetInstance().DeleteInboxes(); 
                if (File.Exists(Helper.SystemFile))
                {
                    File.Delete(Helper.SystemFile);
                }
                if (Directory.Exists(Helper.IndoxesDir))
                {
                    Directory.Delete(Helper.IndoxesDir, true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Что-то пошло не так!\n" +
                    ex.Message,
                     "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
            }
            button1.Click -= enter_button_Click;
            InitializeForm(false);
            MessageBox.Show("Пароль сброшен!",
               "Успешно",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information);

        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            button1.Enabled = textBox1.Text.Length > 3;
        }
    }
}
