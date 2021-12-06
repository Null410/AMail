namespace AMail
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.опцииToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.новоеПисьмоToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.изменитьПарольToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.шифрованиеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.запросПубличногоКлючаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripProgressBar1 = new System.Windows.Forms.ToolStripProgressBar();
            this.form_sc = new System.Windows.Forms.SplitContainer();
            this.dirs_dgv = new System.Windows.Forms.DataGridView();
            this.inboxes_dgv = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cngInbox_btn = new System.Windows.Forms.Button();
            this.dltInbox_btn = new System.Windows.Forms.Button();
            this.addInbox_btn = new System.Windows.Forms.Button();
            this.box_l = new System.Windows.Forms.Label();
            this.mails_lv = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.button3 = new System.Windows.Forms.Button();
            this.подписьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сгенерироватьНовуюToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.form_sc)).BeginInit();
            this.form_sc.Panel1.SuspendLayout();
            this.form_sc.Panel2.SuspendLayout();
            this.form_sc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dirs_dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.inboxes_dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.опцииToolStripMenuItem,
            this.шифрованиеToolStripMenuItem,
            this.подписьToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(660, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // опцииToolStripMenuItem
            // 
            this.опцииToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.новоеПисьмоToolStripMenuItem,
            this.toolStripMenuItem1,
            this.изменитьПарольToolStripMenuItem,
            this.выходToolStripMenuItem});
            this.опцииToolStripMenuItem.Name = "опцииToolStripMenuItem";
            this.опцииToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
            this.опцииToolStripMenuItem.Text = "Опции";
            // 
            // новоеПисьмоToolStripMenuItem
            // 
            this.новоеПисьмоToolStripMenuItem.Name = "новоеПисьмоToolStripMenuItem";
            this.новоеПисьмоToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.новоеПисьмоToolStripMenuItem.Text = "Новое письмо";
            this.новоеПисьмоToolStripMenuItem.Click += new System.EventHandler(this.новоеПисьмоToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(177, 6);
            // 
            // изменитьПарольToolStripMenuItem
            // 
            this.изменитьПарольToolStripMenuItem.Name = "изменитьПарольToolStripMenuItem";
            this.изменитьПарольToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.изменитьПарольToolStripMenuItem.Text = "Изменить пароль";
            this.изменитьПарольToolStripMenuItem.Click += new System.EventHandler(this.изменитьПарольToolStripMenuItem_Click);
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.выходToolStripMenuItem.Text = "Выход";
            // 
            // шифрованиеToolStripMenuItem
            // 
            this.шифрованиеToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.запросПубличногоКлючаToolStripMenuItem});
            this.шифрованиеToolStripMenuItem.Name = "шифрованиеToolStripMenuItem";
            this.шифрованиеToolStripMenuItem.Size = new System.Drawing.Size(92, 20);
            this.шифрованиеToolStripMenuItem.Text = "Шифрование";
            // 
            // запросПубличногоКлючаToolStripMenuItem
            // 
            this.запросПубличногоКлючаToolStripMenuItem.Name = "запросПубличногоКлючаToolStripMenuItem";
            this.запросПубличногоКлючаToolStripMenuItem.Size = new System.Drawing.Size(153, 22);
            this.запросПубличногоКлючаToolStripMenuItem.Text = "Запрос ключа";
            this.запросПубличногоКлючаToolStripMenuItem.Click += new System.EventHandler(this.запросПубличногоКлючаToolStripMenuItem_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripProgressBar1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 428);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(660, 22);
            this.statusStrip1.TabIndex = 4;
            this.statusStrip1.Text = "statusStrip1";
            this.statusStrip1.SizeChanged += new System.EventHandler(this.statusStrip1_SizeChanged);
            // 
            // toolStripProgressBar1
            // 
            this.toolStripProgressBar1.AutoSize = false;
            this.toolStripProgressBar1.Name = "toolStripProgressBar1";
            this.toolStripProgressBar1.Size = new System.Drawing.Size(100, 16);
            // 
            // form_sc
            // 
            this.form_sc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.form_sc.Location = new System.Drawing.Point(0, 24);
            this.form_sc.Name = "form_sc";
            // 
            // form_sc.Panel1
            // 
            this.form_sc.Panel1.Controls.Add(this.dirs_dgv);
            this.form_sc.Panel1.Controls.Add(this.inboxes_dgv);
            this.form_sc.Panel1.Controls.Add(this.label3);
            this.form_sc.Panel1.Controls.Add(this.label2);
            this.form_sc.Panel1.Controls.Add(this.cngInbox_btn);
            this.form_sc.Panel1.Controls.Add(this.dltInbox_btn);
            this.form_sc.Panel1.Controls.Add(this.addInbox_btn);
            // 
            // form_sc.Panel2
            // 
            this.form_sc.Panel2.Controls.Add(this.box_l);
            this.form_sc.Panel2.Controls.Add(this.mails_lv);
            this.form_sc.Panel2.Controls.Add(this.button3);
            this.form_sc.Size = new System.Drawing.Size(660, 404);
            this.form_sc.SplitterDistance = 223;
            this.form_sc.TabIndex = 6;
            // 
            // dirs_dgv
            // 
            this.dirs_dgv.AllowUserToAddRows = false;
            this.dirs_dgv.AllowUserToDeleteRows = false;
            this.dirs_dgv.AllowUserToResizeColumns = false;
            this.dirs_dgv.AllowUserToResizeRows = false;
            this.dirs_dgv.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dirs_dgv.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dirs_dgv.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dirs_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dirs_dgv.ColumnHeadersVisible = false;
            this.dirs_dgv.Location = new System.Drawing.Point(7, 310);
            this.dirs_dgv.MultiSelect = false;
            this.dirs_dgv.Name = "dirs_dgv";
            this.dirs_dgv.ReadOnly = true;
            this.dirs_dgv.RowHeadersVisible = false;
            this.dirs_dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dirs_dgv.Size = new System.Drawing.Size(210, 91);
            this.dirs_dgv.TabIndex = 7;
            this.dirs_dgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dirs_dgv_CellDoubleClick);
            // 
            // inboxes_dgv
            // 
            this.inboxes_dgv.AllowUserToAddRows = false;
            this.inboxes_dgv.AllowUserToDeleteRows = false;
            this.inboxes_dgv.AllowUserToResizeColumns = false;
            this.inboxes_dgv.AllowUserToResizeRows = false;
            this.inboxes_dgv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.inboxes_dgv.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.inboxes_dgv.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.inboxes_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.inboxes_dgv.ColumnHeadersVisible = false;
            this.inboxes_dgv.Location = new System.Drawing.Point(7, 33);
            this.inboxes_dgv.MultiSelect = false;
            this.inboxes_dgv.Name = "inboxes_dgv";
            this.inboxes_dgv.ReadOnly = true;
            this.inboxes_dgv.RowHeadersVisible = false;
            this.inboxes_dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.inboxes_dgv.Size = new System.Drawing.Size(210, 179);
            this.inboxes_dgv.TabIndex = 6;
            this.inboxes_dgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.inboxes_dgv_CellDoubleClick);
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 285);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Папки:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Аккаунты:";
            // 
            // cngInbox_btn
            // 
            this.cngInbox_btn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cngInbox_btn.Location = new System.Drawing.Point(7, 247);
            this.cngInbox_btn.Name = "cngInbox_btn";
            this.cngInbox_btn.Size = new System.Drawing.Size(210, 23);
            this.cngInbox_btn.TabIndex = 7;
            this.cngInbox_btn.TabStop = false;
            this.cngInbox_btn.Text = "Изменить параметры подключения";
            this.cngInbox_btn.UseVisualStyleBackColor = true;
            this.cngInbox_btn.Click += new System.EventHandler(this.cngInbox_btn_Click);
            // 
            // dltInbox_btn
            // 
            this.dltInbox_btn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.dltInbox_btn.Location = new System.Drawing.Point(120, 218);
            this.dltInbox_btn.Name = "dltInbox_btn";
            this.dltInbox_btn.Size = new System.Drawing.Size(97, 23);
            this.dltInbox_btn.TabIndex = 6;
            this.dltInbox_btn.TabStop = false;
            this.dltInbox_btn.Text = "Удалить";
            this.dltInbox_btn.UseVisualStyleBackColor = true;
            this.dltInbox_btn.Click += new System.EventHandler(this.dltInbox_btn_Click);
            // 
            // addInbox_btn
            // 
            this.addInbox_btn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.addInbox_btn.Location = new System.Drawing.Point(7, 218);
            this.addInbox_btn.Name = "addInbox_btn";
            this.addInbox_btn.Size = new System.Drawing.Size(97, 23);
            this.addInbox_btn.TabIndex = 5;
            this.addInbox_btn.TabStop = false;
            this.addInbox_btn.Text = "Добавить";
            this.addInbox_btn.UseVisualStyleBackColor = true;
            this.addInbox_btn.Click += new System.EventHandler(this.addInbox_btn_Click);
            // 
            // box_l
            // 
            this.box_l.AutoSize = true;
            this.box_l.Location = new System.Drawing.Point(3, 9);
            this.box_l.Name = "box_l";
            this.box_l.Size = new System.Drawing.Size(50, 13);
            this.box_l.TabIndex = 2;
            this.box_l.Text = "Письма:";
            // 
            // mails_lv
            // 
            this.mails_lv.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.mails_lv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mails_lv.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.mails_lv.HideSelection = false;
            this.mails_lv.Location = new System.Drawing.Point(6, 33);
            this.mails_lv.MultiSelect = false;
            this.mails_lv.Name = "mails_lv";
            this.mails_lv.Size = new System.Drawing.Size(421, 368);
            this.mails_lv.TabIndex = 1;
            this.mails_lv.UseCompatibleStateImageBehavior = false;
            this.mails_lv.View = System.Windows.Forms.View.Details;
            this.mails_lv.DoubleClick += new System.EventHandler(this.mails_lv_DoubleClick);
            // 
            // columnHeader1
            // 
            this.columnHeader1.DisplayIndex = 2;
            this.columnHeader1.Text = "Тема";
            this.columnHeader1.Width = 216;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Отправитель";
            this.columnHeader2.Width = 170;
            // 
            // columnHeader3
            // 
            this.columnHeader3.DisplayIndex = 0;
            this.columnHeader3.Text = "ID";
            this.columnHeader3.Width = 39;
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.Location = new System.Drawing.Point(320, 4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(107, 23);
            this.button3.TabIndex = 8;
            this.button3.TabStop = false;
            this.button3.Text = "Обновить";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Visible = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // подписьToolStripMenuItem
            // 
            this.подписьToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.сгенерироватьНовуюToolStripMenuItem});
            this.подписьToolStripMenuItem.Name = "подписьToolStripMenuItem";
            this.подписьToolStripMenuItem.Size = new System.Drawing.Size(67, 20);
            this.подписьToolStripMenuItem.Text = "Подпись";
            // 
            // сгенерироватьНовуюToolStripMenuItem
            // 
            this.сгенерироватьНовуюToolStripMenuItem.Name = "сгенерироватьНовуюToolStripMenuItem";
            this.сгенерироватьНовуюToolStripMenuItem.Size = new System.Drawing.Size(196, 22);
            this.сгенерироватьНовуюToolStripMenuItem.Text = "Сгенерировать новую";
            this.сгенерироватьНовуюToolStripMenuItem.Click += new System.EventHandler(this.сгенерироватьНовуюToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(660, 450);
            this.Controls.Add(this.form_sc);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AMail";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.form_sc.Panel1.ResumeLayout(false);
            this.form_sc.Panel1.PerformLayout();
            this.form_sc.Panel2.ResumeLayout(false);
            this.form_sc.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.form_sc)).EndInit();
            this.form_sc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dirs_dgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.inboxes_dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem опцииToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar1;
        private System.Windows.Forms.SplitContainer form_sc;
        private System.Windows.Forms.Button addInbox_btn;
        private System.Windows.Forms.ListView mails_lv;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.Button cngInbox_btn;
        private System.Windows.Forms.Label box_l;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button dltInbox_btn;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataGridView dirs_dgv;
        private System.Windows.Forms.DataGridView inboxes_dgv;
        private System.Windows.Forms.ToolStripMenuItem новоеПисьмоToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem изменитьПарольToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem шифрованиеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem запросПубличногоКлючаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem подписьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сгенерироватьНовуюToolStripMenuItem;
    }
}

