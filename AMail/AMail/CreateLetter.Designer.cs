namespace AMail
{
    partial class CreateLetter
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.sbj_tb = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.to_cb = new System.Windows.Forms.ComboBox();
            this.to_tb = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.is_encrypt_cb = new System.Windows.Forms.CheckBox();
            this.is_ecp_cb = new System.Windows.Forms.CheckBox();
            this.bold_b = new System.Windows.Forms.Button();
            this.italics_b = new System.Windows.Forms.Button();
            this.underlined_b = new System.Windows.Forms.Button();
            this.strike_b = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.message_rtb = new System.Windows.Forms.RichTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.attachments_lb = new System.Windows.Forms.ListBox();
            this.add_attachments_b = new System.Windows.Forms.Button();
            this.sent_b = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.delete_attachment_b = new System.Windows.Forms.Button();
            this.delete_draft_b = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 26);
            this.label1.TabIndex = 0;
            this.label1.Text = "Тема:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(3, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 32);
            this.label2.TabIndex = 1;
            this.label2.Text = "Кому:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sbj_tb
            // 
            this.sbj_tb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sbj_tb.Location = new System.Drawing.Point(63, 3);
            this.sbj_tb.Name = "sbj_tb";
            this.sbj_tb.Size = new System.Drawing.Size(560, 20);
            this.sbj_tb.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.to_cb);
            this.panel1.Controls.Add(this.to_tb);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(63, 29);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(560, 26);
            this.panel1.TabIndex = 3;
            // 
            // to_cb
            // 
            this.to_cb.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.to_cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.to_cb.Location = new System.Drawing.Point(0, 2);
            this.to_cb.Name = "to_cb";
            this.to_cb.Size = new System.Drawing.Size(560, 21);
            this.to_cb.TabIndex = 0;
            this.to_cb.Visible = false;
            // 
            // to_tb
            // 
            this.to_tb.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.to_tb.Location = new System.Drawing.Point(0, 3);
            this.to_tb.Name = "to_tb";
            this.to_tb.Size = new System.Drawing.Size(560, 20);
            this.to_tb.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.sbj_tb, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(7, 9);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(626, 58);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // is_encrypt_cb
            // 
            this.is_encrypt_cb.AutoSize = true;
            this.is_encrypt_cb.Location = new System.Drawing.Point(13, 80);
            this.is_encrypt_cb.Name = "is_encrypt_cb";
            this.is_encrypt_cb.Size = new System.Drawing.Size(96, 17);
            this.is_encrypt_cb.TabIndex = 5;
            this.is_encrypt_cb.Text = "Зашифровать";
            this.is_encrypt_cb.UseVisualStyleBackColor = true;
            this.is_encrypt_cb.CheckedChanged += new System.EventHandler(this.is_encrypt_cb_CheckedChanged);
            // 
            // is_ecp_cb
            // 
            this.is_ecp_cb.AutoSize = true;
            this.is_ecp_cb.Location = new System.Drawing.Point(126, 80);
            this.is_ecp_cb.Name = "is_ecp_cb";
            this.is_ecp_cb.Size = new System.Drawing.Size(107, 17);
            this.is_ecp_cb.TabIndex = 5;
            this.is_ecp_cb.Text = "Подписать ЭЦП";
            this.is_ecp_cb.UseVisualStyleBackColor = true;
            // 
            // bold_b
            // 
            this.bold_b.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.bold_b.Location = new System.Drawing.Point(3, 3);
            this.bold_b.Name = "bold_b";
            this.bold_b.Size = new System.Drawing.Size(75, 23);
            this.bold_b.TabIndex = 6;
            this.bold_b.Text = "Ж";
            this.bold_b.UseVisualStyleBackColor = true;
            this.bold_b.Click += new System.EventHandler(this.bold_b_Click);
            // 
            // italics_b
            // 
            this.italics_b.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.italics_b.Location = new System.Drawing.Point(84, 3);
            this.italics_b.Name = "italics_b";
            this.italics_b.Size = new System.Drawing.Size(75, 23);
            this.italics_b.TabIndex = 6;
            this.italics_b.Text = "К";
            this.italics_b.UseVisualStyleBackColor = true;
            this.italics_b.Click += new System.EventHandler(this.italics_b_Click);
            // 
            // underlined_b
            // 
            this.underlined_b.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.underlined_b.Location = new System.Drawing.Point(165, 3);
            this.underlined_b.Name = "underlined_b";
            this.underlined_b.Size = new System.Drawing.Size(75, 23);
            this.underlined_b.TabIndex = 6;
            this.underlined_b.Text = "Ч";
            this.underlined_b.UseVisualStyleBackColor = true;
            this.underlined_b.Click += new System.EventHandler(this.underlined_b_Click);
            // 
            // strike_b
            // 
            this.strike_b.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Strikeout, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.strike_b.Location = new System.Drawing.Point(246, 3);
            this.strike_b.Name = "strike_b";
            this.strike_b.Size = new System.Drawing.Size(75, 23);
            this.strike_b.TabIndex = 6;
            this.strike_b.Text = " З ";
            this.strike_b.UseVisualStyleBackColor = true;
            this.strike_b.Click += new System.EventHandler(this.strike_b_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.Controls.Add(this.bold_b, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.strike_b, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.italics_b, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.underlined_b, 2, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(310, 73);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.Size = new System.Drawing.Size(325, 32);
            this.tableLayoutPanel2.TabIndex = 7;
            // 
            // message_rtb
            // 
            this.message_rtb.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.message_rtb.Location = new System.Drawing.Point(13, 113);
            this.message_rtb.Name = "message_rtb";
            this.message_rtb.Size = new System.Drawing.Size(617, 242);
            this.message_rtb.TabIndex = 8;
            this.message_rtb.Text = "";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 371);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Вложения:";
            // 
            // attachments_lb
            // 
            this.attachments_lb.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.attachments_lb.FormattingEnabled = true;
            this.attachments_lb.Location = new System.Drawing.Point(13, 396);
            this.attachments_lb.Name = "attachments_lb";
            this.attachments_lb.Size = new System.Drawing.Size(617, 69);
            this.attachments_lb.TabIndex = 9;
            // 
            // add_attachments_b
            // 
            this.add_attachments_b.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.add_attachments_b.Location = new System.Drawing.Point(499, 367);
            this.add_attachments_b.Name = "add_attachments_b";
            this.add_attachments_b.Size = new System.Drawing.Size(131, 21);
            this.add_attachments_b.TabIndex = 11;
            this.add_attachments_b.Text = "Добавить вложения";
            this.add_attachments_b.UseVisualStyleBackColor = true;
            this.add_attachments_b.Click += new System.EventHandler(this.attachments_b_Click);
            // 
            // sent_b
            // 
            this.sent_b.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.sent_b.Location = new System.Drawing.Point(500, 477);
            this.sent_b.Name = "sent_b";
            this.sent_b.Size = new System.Drawing.Size(131, 21);
            this.sent_b.TabIndex = 11;
            this.sent_b.Text = "Отправить";
            this.sent_b.UseVisualStyleBackColor = true;
            this.sent_b.Click += new System.EventHandler(this.sent_b_Click);
            // 
            // button6
            // 
            this.button6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button6.Location = new System.Drawing.Point(12, 477);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(131, 21);
            this.button6.TabIndex = 11;
            this.button6.Text = "Сохранить черновик";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.save_draft_b_Click);
            // 
            // delete_attachment_b
            // 
            this.delete_attachment_b.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.delete_attachment_b.Location = new System.Drawing.Point(362, 367);
            this.delete_attachment_b.Name = "delete_attachment_b";
            this.delete_attachment_b.Size = new System.Drawing.Size(131, 21);
            this.delete_attachment_b.TabIndex = 11;
            this.delete_attachment_b.Text = "Удалить вложение";
            this.delete_attachment_b.UseVisualStyleBackColor = true;
            this.delete_attachment_b.Click += new System.EventHandler(this.delete_attachment_b_Click);
            // 
            // delete_draft_b
            // 
            this.delete_draft_b.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.delete_draft_b.Location = new System.Drawing.Point(149, 477);
            this.delete_draft_b.Name = "delete_draft_b";
            this.delete_draft_b.Size = new System.Drawing.Size(131, 21);
            this.delete_draft_b.TabIndex = 11;
            this.delete_draft_b.Text = "Удалить черновик";
            this.delete_draft_b.UseVisualStyleBackColor = true;
            this.delete_draft_b.Visible = false;
            this.delete_draft_b.Click += new System.EventHandler(this.delete_draft_b_Click);
            // 
            // CreateLetter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(639, 510);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.attachments_lb);
            this.Controls.Add(this.delete_draft_b);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.delete_attachment_b);
            this.Controls.Add(this.sent_b);
            this.Controls.Add(this.add_attachments_b);
            this.Controls.Add(this.message_rtb);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.is_ecp_cb);
            this.Controls.Add(this.is_encrypt_cb);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "CreateLetter";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Письмо";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox sbj_tb;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox to_tb;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.ComboBox to_cb;
        private System.Windows.Forms.CheckBox is_encrypt_cb;
        private System.Windows.Forms.CheckBox is_ecp_cb;
        private System.Windows.Forms.Button bold_b;
        private System.Windows.Forms.Button italics_b;
        private System.Windows.Forms.Button underlined_b;
        private System.Windows.Forms.Button strike_b;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.RichTextBox message_rtb;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox attachments_lb;
        private System.Windows.Forms.Button add_attachments_b;
        private System.Windows.Forms.Button sent_b;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button delete_attachment_b;
        private System.Windows.Forms.Button delete_draft_b;
    }
}