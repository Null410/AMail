using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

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
        private void FormEnabled(bool isEnabled = true)
        {
            Enabled = isEnabled;
            progressBar1.Visible = !isEnabled;
        }
        void InitializeForm(bool isEnter)
        {
            if (!isEnter)
            {
                menuStrip1.Enabled = button1.Enabled = false;
                Text = "Регистрация";
                button1.Text = "Ввести пароль";
                button1.Click += reg_button_Click;
                textBox1.TextChanged += textBox1_TextChanged;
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
        private async void reg_button_Click(object sender, EventArgs e)
        {
            try
            {
                FormEnabled(false);
                await Task.Run(() => RegUser());
                FormEnabled();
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
            MessageBox.Show("Регистрация прошла успешно!",
               "Успешно",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information);
            OpenMainForm();
        }
        private void RegUser()
        {
            string password = textBox1.Text;
            systemData = new SystemData(password);
            systemData.SaveData();
            if (Directory.Exists(Helper.IndoxesDir))
            {
                Directory.Delete(Helper.IndoxesDir, true);
            }
            Directory.CreateDirectory(Helper.IndoxesDir);
            Database.GetInstance().DeleteInboxes();
        }
        private async void OpenMainForm()
        {
            FormEnabled(false);
            try
            {
                await Task.Run(() => Database.GetInstance());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
               "Ошибка",
               MessageBoxButtons.OK,
               MessageBoxIcon.Error);
               Close();
               return;
            }
            textBox1.Clear();
            Hide();
            _ = new MainForm(systemData).ShowDialog();
            Close();
        }


        private async void сброситьПарольToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var answer = MessageBox.Show("Все данные будут потеряны! Сбросить пароль?",
               "Сброс пароля",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;
            try
            {
                FormEnabled(false);
                await Task.Run(() => ResetPassword());
                FormEnabled();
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
        private void ResetPassword()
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
