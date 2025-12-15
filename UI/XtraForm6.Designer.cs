namespace UI
{
    partial class XtraForm6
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
            tableLayoutPanel1 = new TableLayoutPanel();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            textBox1 = new TextBox();
            simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            dataGridView1 = new DataGridView();
            simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65.7534256F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34.24658F));
            tableLayoutPanel1.Controls.Add(labelControl1, 0, 0);
            tableLayoutPanel1.Controls.Add(textBox1, 0, 1);
            tableLayoutPanel1.Controls.Add(simpleButton1, 1, 1);
            tableLayoutPanel1.Controls.Add(dataGridView1, 0, 2);
            tableLayoutPanel1.Controls.Add(simpleButton2, 0, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 13.9762478F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.14256F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 34.9405975F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 34.9405975F));
            tableLayoutPanel1.Size = new Size(511, 365);
            tableLayoutPanel1.TabIndex = 0;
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
            labelControl1.Size = new Size(505, 45);
            labelControl1.TabIndex = 2;
            labelControl1.Text = "KİŞİ KAYIT";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(3, 54);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(330, 52);
            textBox1.TabIndex = 3;
            // 
            // simpleButton1
            // 
            simpleButton1.Appearance.Font = new Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            simpleButton1.Appearance.Options.UseFont = true;
            simpleButton1.Location = new Point(339, 54);
            simpleButton1.Name = "simpleButton1";
            simpleButton1.Size = new Size(169, 52);
            simpleButton1.TabIndex = 4;
            simpleButton1.Text = "ARA";
            simpleButton1.Click += simpleButton1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableLayoutPanel1.SetColumnSpan(dataGridView1, 2);
            dataGridView1.Location = new Point(3, 112);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(505, 121);
            dataGridView1.TabIndex = 5;
            // 
            // simpleButton2
            // 
            simpleButton2.Appearance.Font = new Font("Tahoma", 36F, FontStyle.Bold, GraphicsUnit.Point, 162);
            simpleButton2.Appearance.ForeColor = Color.Red;
            simpleButton2.Appearance.Options.UseFont = true;
            simpleButton2.Appearance.Options.UseForeColor = true;
            tableLayoutPanel1.SetColumnSpan(simpleButton2, 2);
            simpleButton2.Location = new Point(3, 239);
            simpleButton2.Name = "simpleButton2";
            simpleButton2.Size = new Size(505, 123);
            simpleButton2.TabIndex = 6;
            simpleButton2.Text = "SİL";
            simpleButton2.Click += simpleButton2_Click;
            // 
            // XtraForm6
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(511, 365);
            Controls.Add(tableLayoutPanel1);
            Name = "XtraForm6";
            Text = "XtraForm6";
            Load += XtraForm6_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private TextBox textBox1;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DataGridView dataGridView1;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
    }
}