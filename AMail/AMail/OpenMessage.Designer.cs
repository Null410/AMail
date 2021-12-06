namespace AMail
{
    partial class OpenMessage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.sbj_l = new System.Windows.Forms.Label();
            this.is_encrypt_cb = new System.Windows.Forms.CheckBox();
            this.is_ecp_cb = new System.Windows.Forms.CheckBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.message_wb = new System.Windows.Forms.WebBrowser();
            this.label4 = new System.Windows.Forms.Label();
            this.attachments_lb = new System.Windows.Forms.ListBox();
            this.attachments_b = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.decrypt_b = new System.Windows.Forms.Button();
            this.ecp_b = new System.Windows.Forms.Button();
            this.delete_b = new System.Windows.Forms.Button();
            this.restore_b = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.from_l = new System.Windows.Forms.Label();
            this.to_l = new System.Windows.Forms.Label();
            this.sent_receive_key_b = new System.Windows.Forms.Button();
            this.date_l = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbl1.Location = new System.Drawing.Point(3, 26);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(63, 26);
            this.lbl1.TabIndex = 0;
            this.lbl1.Text = "От кого:";
            this.lbl1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbl2.Location = new System.Drawing.Point(3, 52);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(63, 26);
            this.lbl2.TabIndex = 1;
            this.lbl2.Text = "Кому:";
            this.lbl2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sbj_l
            // 
            this.sbj_l.AutoSize = true;
            this.tableLayoutPanel2.SetColumnSpan(this.sbj_l, 2);
            this.sbj_l.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.sbj_l.Location = new System.Drawing.Point(3, 0);
            this.sbj_l.Name = "sbj_l";
            this.sbj_l.Size = new System.Drawing.Size(57, 24);
            this.sbj_l.TabIndex = 2;
            this.sbj_l.Text = "Тема";
            // 
            // is_encrypt_cb
            // 
            this.is_encrypt_cb.AutoSize = true;
            this.is_encrypt_cb.Location = new System.Drawing.Point(6, 3);
            this.is_encrypt_cb.Margin = new System.Windows.Forms.Padding(6, 3, 3, 3);
            this.is_encrypt_cb.Name = "is_encrypt_cb";
            this.is_encrypt_cb.Size = new System.Drawing.Size(97, 17);
            this.is_encrypt_cb.TabIndex = 3;
            this.is_encrypt_cb.Text = "Зашифровано";
            this.is_encrypt_cb.UseVisualStyleBackColor = true;
            this.is_encrypt_cb.Click += new System.EventHandler(this.is_encrypt_cb_Click);
            // 
            // is_ecp_cb
            // 
            this.is_ecp_cb.AutoSize = true;
            this.is_ecp_cb.Location = new System.Drawing.Point(6, 30);
            this.is_ecp_cb.Margin = new System.Windows.Forms.Padding(6, 3, 3, 3);
            this.is_ecp_cb.Name = "is_ecp_cb";
            this.is_ecp_cb.Size = new System.Drawing.Size(108, 17);
            this.is_ecp_cb.TabIndex = 4;
            this.is_ecp_cb.Text = "Подписано ЭЦП";
            this.is_ecp_cb.UseVisualStyleBackColor = true;
            this.is_ecp_cb.CheckedChanged += new System.EventHandler(this.is_ecp_cb_CheckedChanged);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(12, 186);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.label4);
            this.splitContainer1.Panel2.Controls.Add(this.attachments_lb);
            this.splitContainer1.Panel2.Controls.Add(this.attachments_b);
            this.splitContainer1.Size = new System.Drawing.Size(626, 285);
            this.splitContainer1.SplitterDistance = 172;
            this.splitContainer1.TabIndex = 5;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.message_wb);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(626, 172);
            this.panel1.TabIndex = 10;
            // 
            // message_wb
            // 
            this.message_wb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.message_wb.Location = new System.Drawing.Point(0, 0);
            this.message_wb.MinimumSize = new System.Drawing.Size(20, 20);
            this.message_wb.Name = "message_wb";
            this.message_wb.Size = new System.Drawing.Size(622, 168);
            this.message_wb.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(4, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Вложения:";
            // 
            // attachments_lb
            // 
            this.attachments_lb.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.attachments_lb.FormattingEnabled = true;
            this.attachments_lb.Location = new System.Drawing.Point(3, 35);
            this.attachments_lb.Name = "attachments_lb";
            this.attachments_lb.Size = new System.Drawing.Size(620, 69);
            this.attachments_lb.TabIndex = 0;
            // 
            // attachments_b
            // 
            this.attachments_b.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.attachments_b.Location = new System.Drawing.Point(492, 6);
            this.attachments_b.Name = "attachments_b";
            this.attachments_b.Size = new System.Drawing.Size(131, 21);
            this.attachments_b.TabIndex = 5;
            this.attachments_b.Text = "Загрузить вложения";
            this.attachments_b.UseVisualStyleBackColor = true;
            this.attachments_b.Click += new System.EventHandler(this.attachments_b_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.is_encrypt_cb, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.is_ecp_cb, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.decrypt_b, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.ecp_b, 1, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 97);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(626, 54);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // decrypt_b
            // 
            this.decrypt_b.Location = new System.Drawing.Point(492, 3);
            this.decrypt_b.Name = "decrypt_b";
            this.decrypt_b.Size = new System.Drawing.Size(131, 21);
            this.decrypt_b.TabIndex = 5;
            this.decrypt_b.Text = "Расшифровать";
            this.decrypt_b.UseVisualStyleBackColor = true;
            this.decrypt_b.Visible = false;
            this.decrypt_b.Click += new System.EventHandler(this.decrypt_b_Click);
            // 
            // ecp_b
            // 
            this.ecp_b.Location = new System.Drawing.Point(492, 30);
            this.ecp_b.Name = "ecp_b";
            this.ecp_b.Size = new System.Drawing.Size(131, 21);
            this.ecp_b.TabIndex = 6;
            this.ecp_b.Text = "Проверить подпись";
            this.ecp_b.UseVisualStyleBackColor = true;
            this.ecp_b.Visible = false;
            this.ecp_b.Click += new System.EventHandler(this.ecp_b_Click);
            // 
            // delete_b
            // 
            this.delete_b.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.delete_b.Location = new System.Drawing.Point(504, 477);
            this.delete_b.Name = "delete_b";
            this.delete_b.Size = new System.Drawing.Size(131, 21);
            this.delete_b.TabIndex = 5;
            this.delete_b.Text = "Удалить";
            this.delete_b.UseVisualStyleBackColor = true;
            // 
            // restore_b
            // 
            this.restore_b.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.restore_b.Location = new System.Drawing.Point(12, 477);
            this.restore_b.Name = "restore_b";
            this.restore_b.Size = new System.Drawing.Size(131, 21);
            this.restore_b.TabIndex = 5;
            this.restore_b.Text = "Восстановить";
            this.restore_b.UseVisualStyleBackColor = true;
            this.restore_b.Visible = false;
            this.restore_b.Click += new System.EventHandler(this.restore_b_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.lbl2, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.lbl1, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.sbj_l, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.from_l, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.to_l, 1, 2);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(12, 12);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(626, 78);
            this.tableLayoutPanel2.TabIndex = 8;
            // 
            // from_l
            // 
            this.from_l.AutoSize = true;
            this.from_l.Dock = System.Windows.Forms.DockStyle.Fill;
            this.from_l.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.from_l.Location = new System.Drawing.Point(72, 26);
            this.from_l.Name = "from_l";
            this.from_l.Size = new System.Drawing.Size(551, 26);
            this.from_l.TabIndex = 3;
            this.from_l.Text = "from";
            this.from_l.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // to_l
            // 
            this.to_l.AutoSize = true;
            this.to_l.Dock = System.Windows.Forms.DockStyle.Fill;
            this.to_l.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.to_l.Location = new System.Drawing.Point(72, 52);
            this.to_l.Name = "to_l";
            this.to_l.Size = new System.Drawing.Size(551, 26);
            this.to_l.TabIndex = 4;
            this.to_l.Text = "to";
            this.to_l.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sent_receive_key_b
            // 
            this.sent_receive_key_b.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.sent_receive_key_b.Location = new System.Drawing.Point(352, 477);
            this.sent_receive_key_b.Name = "sent_receive_key_b";
            this.sent_receive_key_b.Size = new System.Drawing.Size(131, 21);
            this.sent_receive_key_b.TabIndex = 9;
            this.sent_receive_key_b.Text = "Отправить ключ";
            this.sent_receive_key_b.UseVisualStyleBackColor = true;
            this.sent_receive_key_b.Visible = false;
            // 
            // date_l
            // 
            this.date_l.AutoSize = true;
            this.date_l.Location = new System.Drawing.Point(13, 158);
            this.date_l.Name = "date_l";
            this.date_l.Size = new System.Drawing.Size(39, 13);
            this.date_l.TabIndex = 10;
            this.date_l.Text = "Дата: ";
            // 
            // OpenMessage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 510);
            this.Controls.Add(this.date_l);
            this.Controls.Add(this.sent_receive_key_b);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.restore_b);
            this.Controls.Add(this.delete_b);
            this.MinimumSize = new System.Drawing.Size(605, 517);
            this.Name = "OpenMessage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Письмо";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label sbj_l;
        private System.Windows.Forms.CheckBox is_encrypt_cb;
        private System.Windows.Forms.CheckBox is_ecp_cb;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ListBox attachments_lb;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button decrypt_b;
        private System.Windows.Forms.Button ecp_b;
        private System.Windows.Forms.WebBrowser message_wb;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button attachments_b;
        private System.Windows.Forms.Button delete_b;
        private System.Windows.Forms.Button restore_b;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label from_l;
        private System.Windows.Forms.Label to_l;
        private System.Windows.Forms.Button sent_receive_key_b;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label date_l;
    }
}