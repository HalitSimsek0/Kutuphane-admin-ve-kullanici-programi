namespace UI
{
    partial class XtraForm5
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
            textBox2 = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            button1 = new Button();
            labelControl6 = new DevExpress.XtraEditors.LabelControl();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            labelControl5 = new DevExpress.XtraEditors.LabelControl();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            textBox2.Location = new Point(213, 85);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(205, 43);
            textBox2.TabIndex = 11;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(button1, 0, 6);
            tableLayoutPanel1.Controls.Add(labelControl6, 0, 5);
            tableLayoutPanel1.Controls.Add(textBox4, 1, 4);
            tableLayoutPanel1.Controls.Add(textBox3, 1, 3);
            tableLayoutPanel1.Controls.Add(textBox2, 1, 2);
            tableLayoutPanel1.Controls.Add(labelControl5, 0, 4);
            tableLayoutPanel1.Controls.Add(labelControl4, 0, 3);
            tableLayoutPanel1.Controls.Add(labelControl3, 0, 2);
            tableLayoutPanel1.Controls.Add(labelControl2, 0, 1);
            tableLayoutPanel1.Controls.Add(labelControl1, 0, 0);
            tableLayoutPanel1.Controls.Add(textBox1, 1, 1);
            tableLayoutPanel1.Controls.Add(comboBox1, 1, 5);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 7;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.Size = new Size(421, 333);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // button1
            // 
            tableLayoutPanel1.SetColumnSpan(button1, 2);
            button1.Font = new Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.Location = new Point(3, 281);
            button1.Name = "button1";
            button1.Size = new Size(415, 49);
            button1.TabIndex = 16;
            button1.Text = "KAYDET";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // labelControl6
            // 
            labelControl6.Appearance.BackColor = SystemColors.ActiveCaption;
            labelControl6.Appearance.BorderColor = SystemColors.ActiveCaption;
            labelControl6.Appearance.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelControl6.Appearance.Options.UseBackColor = true;
            labelControl6.Appearance.Options.UseBorderColor = true;
            labelControl6.Appearance.Options.UseFont = true;
            labelControl6.Appearance.Options.UseTextOptions = true;
            labelControl6.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            labelControl6.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            labelControl6.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            labelControl6.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            labelControl6.Dock = DockStyle.Fill;
            labelControl6.Location = new Point(3, 232);
            labelControl6.Name = "labelControl6";
            labelControl6.Size = new Size(204, 43);
            labelControl6.TabIndex = 14;
            labelControl6.Text = "ROL :";
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            textBox4.Location = new Point(213, 183);
            textBox4.MaxLength = 11;
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(205, 43);
            textBox4.TabIndex = 13;
            textBox4.TextChanged += textBox4_TextChanged;
            textBox4.KeyPress += textBox4_KeyPress;
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            textBox3.Location = new Point(213, 134);
            textBox3.MaxLength = 11;
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(205, 43);
            textBox3.TabIndex = 12;
            textBox3.KeyPress += textBox3_KeyPress;
            // 
            // labelControl5
            // 
            labelControl5.Appearance.BackColor = SystemColors.ActiveCaption;
            labelControl5.Appearance.BorderColor = SystemColors.ActiveCaption;
            labelControl5.Appearance.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelControl5.Appearance.Options.UseBackColor = true;
            labelControl5.Appearance.Options.UseBorderColor = true;
            labelControl5.Appearance.Options.UseFont = true;
            labelControl5.Appearance.Options.UseTextOptions = true;
            labelControl5.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            labelControl5.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            labelControl5.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            labelControl5.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            labelControl5.Dock = DockStyle.Fill;
            labelControl5.Location = new Point(3, 183);
            labelControl5.Name = "labelControl5";
            labelControl5.Size = new Size(204, 43);
            labelControl5.TabIndex = 5;
            labelControl5.Text = "TELEFON :";
            // 
            // labelControl4
            // 
            labelControl4.Appearance.BackColor = SystemColors.ActiveCaption;
            labelControl4.Appearance.BorderColor = SystemColors.ActiveCaption;
            labelControl4.Appearance.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelControl4.Appearance.Options.UseBackColor = true;
            labelControl4.Appearance.Options.UseBorderColor = true;
            labelControl4.Appearance.Options.UseFont = true;
            labelControl4.Appearance.Options.UseTextOptions = true;
            labelControl4.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            labelControl4.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            labelControl4.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            labelControl4.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            labelControl4.Dock = DockStyle.Fill;
            labelControl4.Location = new Point(3, 134);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new Size(204, 43);
            labelControl4.TabIndex = 4;
            labelControl4.Text = "TC NO :";
            // 
            // labelControl3
            // 
            labelControl3.Appearance.BackColor = SystemColors.ActiveCaption;
            labelControl3.Appearance.BorderColor = SystemColors.ActiveCaption;
            labelControl3.Appearance.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelControl3.Appearance.Options.UseBackColor = true;
            labelControl3.Appearance.Options.UseBorderColor = true;
            labelControl3.Appearance.Options.UseFont = true;
            labelControl3.Appearance.Options.UseTextOptions = true;
            labelControl3.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            labelControl3.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            labelControl3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            labelControl3.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            labelControl3.Dock = DockStyle.Fill;
            labelControl3.Location = new Point(3, 85);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new Size(204, 43);
            labelControl3.TabIndex = 3;
            labelControl3.Text = "KİŞİ SOYAD :";
            // 
            // labelControl2
            // 
            labelControl2.Appearance.BackColor = SystemColors.ActiveCaption;
            labelControl2.Appearance.BorderColor = SystemColors.ActiveCaption;
            labelControl2.Appearance.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelControl2.Appearance.Options.UseBackColor = true;
            labelControl2.Appearance.Options.UseBorderColor = true;
            labelControl2.Appearance.Options.UseFont = true;
            labelControl2.Appearance.Options.UseTextOptions = true;
            labelControl2.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            labelControl2.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            labelControl2.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            labelControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            labelControl2.Dock = DockStyle.Fill;
            labelControl2.Location = new Point(3, 36);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new Size(204, 43);
            labelControl2.TabIndex = 2;
            labelControl2.Text = "KİŞİ AD :";
            // 
            // labelControl1
            // 
            labelControl1.Appearance.BackColor = SystemColors.ActiveCaption;
            labelControl1.Appearance.BorderColor = SystemColors.ActiveCaption;
            labelControl1.Appearance.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            labelControl1.Appearance.Options.UseBackColor = true;
            labelControl1.Appearance.Options.UseBorderColor = true;
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Appearance.Options.UseTextOptions = true;
            labelControl1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            labelControl1.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            labelControl1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            labelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            tableLayoutPanel1.SetColumnSpan(labelControl1, 2);
            labelControl1.Dock = DockStyle.Fill;
            labelControl1.Location = new Point(3, 3);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(415, 27);
            labelControl1.TabIndex = 1;
            labelControl1.Text = "KİŞİ KAYIT";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            textBox1.Location = new Point(213, 36);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(205, 43);
            textBox1.TabIndex = 6;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(213, 232);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(205, 21);
            comboBox1.TabIndex = 15;
            // 
            // XtraForm5
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(421, 333);
            Controls.Add(tableLayoutPanel1);
            Name = "XtraForm5";
            Text = "XtraForm5";
            Load += XtraForm5_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBox2;
        private TableLayoutPanel tableLayoutPanel1;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private TextBox textBox4;
        private TextBox textBox3;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private Button button1;
    }
}