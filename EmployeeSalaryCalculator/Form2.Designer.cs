namespace _1404_07_10
{
    partial class frmMain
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
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.lblKhaleseDaryafti = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.lblJameKosorat = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel4 = new System.Windows.Forms.ToolStripLabel();
            this.lblJameHoghogh = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel6 = new System.Windows.Forms.ToolStripLabel();
            this.cmbTypeOfEmploye = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbStatusOfMariege = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.updownTax = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtHoghoghePaye = new System.Windows.Forms.TextBox();
            this.txtHagheMaskan = new System.Windows.Forms.TextBox();
            this.txtAyabZahab = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbJensiat = new System.Windows.Forms.ComboBox();
            this.cmbMilitaryStatus = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.menuitem_login = new System.Windows.Forms.ToolStripMenuItem();
            this.menuitem_EmployeeSalaryCalculator = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTop = new System.Windows.Forms.MenuStrip();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.updownTax)).BeginInit();
            this.menuTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.lblKhaleseDaryafti,
            this.toolStripLabel2,
            this.lblJameKosorat,
            this.toolStripLabel4,
            this.lblJameHoghogh,
            this.toolStripLabel6});
            this.toolStrip1.Location = new System.Drawing.Point(0, 341);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(0);
            this.toolStrip1.Size = new System.Drawing.Size(865, 25);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(29, 22);
            this.toolStripButton1.Text = "toolStripButton1";
            // 
            // lblKhaleseDaryafti
            // 
            this.lblKhaleseDaryafti.Margin = new System.Windows.Forms.Padding(30, 1, 0, 2);
            this.lblKhaleseDaryafti.Name = "lblKhaleseDaryafti";
            this.lblKhaleseDaryafti.Size = new System.Drawing.Size(17, 22);
            this.lblKhaleseDaryafti.Text = "0";
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(152, 22);
            this.toolStripLabel2.Text = " : حقوق خالص دریافتی";
            // 
            // lblJameKosorat
            // 
            this.lblJameKosorat.Margin = new System.Windows.Forms.Padding(30, 1, 0, 2);
            this.lblJameKosorat.Name = "lblJameKosorat";
            this.lblJameKosorat.Size = new System.Drawing.Size(17, 22);
            this.lblJameKosorat.Text = "0";
            // 
            // toolStripLabel4
            // 
            this.toolStripLabel4.Name = "toolStripLabel4";
            this.toolStripLabel4.Size = new System.Drawing.Size(103, 22);
            this.toolStripLabel4.Text = " : جمع کسورات";
            // 
            // lblJameHoghogh
            // 
            this.lblJameHoghogh.Margin = new System.Windows.Forms.Padding(30, 1, 0, 2);
            this.lblJameHoghogh.Name = "lblJameHoghogh";
            this.lblJameHoghogh.Size = new System.Drawing.Size(17, 22);
            this.lblJameHoghogh.Text = "0";
            // 
            // toolStripLabel6
            // 
            this.toolStripLabel6.Name = "toolStripLabel6";
            this.toolStripLabel6.Size = new System.Drawing.Size(87, 22);
            this.toolStripLabel6.Text = " : جمع حقوق";
            // 
            // cmbTypeOfEmploye
            // 
            this.cmbTypeOfEmploye.FormattingEnabled = true;
            this.cmbTypeOfEmploye.Items.AddRange(new object[] {
            "رسمی",
            "قراردادی",
            "پیمانی"});
            this.cmbTypeOfEmploye.Location = new System.Drawing.Point(470, 144);
            this.cmbTypeOfEmploye.Name = "cmbTypeOfEmploye";
            this.cmbTypeOfEmploye.Size = new System.Drawing.Size(216, 24);
            this.cmbTypeOfEmploye.TabIndex = 3;
            this.cmbTypeOfEmploye.SelectedValueChanged += new System.EventHandler(this.cmbTypeOfEmploye_SelectedValueChanged);
            this.cmbTypeOfEmploye.Leave += new System.EventHandler(this.cmbTypeOfEmploye_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(692, 147);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "نوع کارمند";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(692, 198);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "وضعیت تاهل";
            // 
            // cmbStatusOfMariege
            // 
            this.cmbStatusOfMariege.FormattingEnabled = true;
            this.cmbStatusOfMariege.Items.AddRange(new object[] {
            "مجرد",
            "متاهل"});
            this.cmbStatusOfMariege.Location = new System.Drawing.Point(470, 195);
            this.cmbStatusOfMariege.Name = "cmbStatusOfMariege";
            this.cmbStatusOfMariege.Size = new System.Drawing.Size(216, 24);
            this.cmbStatusOfMariege.TabIndex = 5;
            this.cmbStatusOfMariege.SelectedValueChanged += new System.EventHandler(this.cmbStatusOfMariege_SelectedValueChanged);
            this.cmbStatusOfMariege.Leave += new System.EventHandler(this.cmbStatusOfMariege_Leave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(312, 247);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "درصد مالیات";
            // 
            // updownTax
            // 
            this.updownTax.Location = new System.Drawing.Point(226, 244);
            this.updownTax.Name = "updownTax";
            this.updownTax.Size = new System.Drawing.Size(80, 22);
            this.updownTax.TabIndex = 8;
            this.updownTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.updownTax.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
            this.updownTax.ValueChanged += new System.EventHandler(this.updownTax_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(312, 145);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "حقوق پایه";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(312, 193);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "حق مسکن";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(692, 248);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(58, 16);
            this.label6.TabIndex = 11;
            this.label6.Text = "ایاب ذهاب";
            // 
            // txtHoghoghePaye
            // 
            this.txtHoghoghePaye.Location = new System.Drawing.Point(117, 141);
            this.txtHoghoghePaye.Name = "txtHoghoghePaye";
            this.txtHoghoghePaye.Size = new System.Drawing.Size(189, 22);
            this.txtHoghoghePaye.TabIndex = 4;
            this.txtHoghoghePaye.TextChanged += new System.EventHandler(this.textboxes_TextChanged);
            this.txtHoghoghePaye.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtboxes_KeyPress);
            this.txtHoghoghePaye.Leave += new System.EventHandler(this.textboxes_Leave);
            // 
            // txtHagheMaskan
            // 
            this.txtHagheMaskan.Location = new System.Drawing.Point(117, 189);
            this.txtHagheMaskan.Name = "txtHagheMaskan";
            this.txtHagheMaskan.Size = new System.Drawing.Size(189, 22);
            this.txtHagheMaskan.TabIndex = 6;
            this.txtHagheMaskan.TextChanged += new System.EventHandler(this.textboxes_TextChanged);
            this.txtHagheMaskan.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtboxes_KeyPress);
            this.txtHagheMaskan.Leave += new System.EventHandler(this.textboxes_Leave);
            // 
            // txtAyabZahab
            // 
            this.txtAyabZahab.Location = new System.Drawing.Point(470, 244);
            this.txtAyabZahab.Name = "txtAyabZahab";
            this.txtAyabZahab.Size = new System.Drawing.Size(216, 22);
            this.txtAyabZahab.TabIndex = 7;
            this.txtAyabZahab.TextChanged += new System.EventHandler(this.textboxes_TextChanged);
            this.txtAyabZahab.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtboxes_KeyPress);
            this.txtAyabZahab.Leave += new System.EventHandler(this.textboxes_Leave);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(692, 100);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(50, 16);
            this.label10.TabIndex = 21;
            this.label10.Text = " : جنسیت";
            // 
            // cmbJensiat
            // 
            this.cmbJensiat.FormattingEnabled = true;
            this.cmbJensiat.Items.AddRange(new object[] {
            "زن",
            "مرد"});
            this.cmbJensiat.Location = new System.Drawing.Point(470, 92);
            this.cmbJensiat.Name = "cmbJensiat";
            this.cmbJensiat.Size = new System.Drawing.Size(216, 24);
            this.cmbJensiat.TabIndex = 1;
            this.cmbJensiat.SelectedIndexChanged += new System.EventHandler(this.cmbJensiat_SelectedIndexChanged);
            this.cmbJensiat.Leave += new System.EventHandler(this.cmbJensiat_Leave);
            // 
            // cmbMilitaryStatus
            // 
            this.cmbMilitaryStatus.FormattingEnabled = true;
            this.cmbMilitaryStatus.Items.AddRange(new object[] {
            "پایان خدمت",
            "معاف از خدمت",
            "مشمول خدمت"});
            this.cmbMilitaryStatus.Location = new System.Drawing.Point(117, 92);
            this.cmbMilitaryStatus.Name = "cmbMilitaryStatus";
            this.cmbMilitaryStatus.Size = new System.Drawing.Size(189, 24);
            this.cmbMilitaryStatus.TabIndex = 2;
            this.cmbMilitaryStatus.SelectedValueChanged += new System.EventHandler(this.cmbMilitaryStatus_SelectedValueChanged);
            this.cmbMilitaryStatus.Leave += new System.EventHandler(this.cmbMilitaryStatus_Leave);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(311, 98);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(105, 16);
            this.label11.TabIndex = 23;
            this.label11.Text = " : وضعیت نظام وظیفه";
            // 
            // menuitem_login
            // 
            this.menuitem_login.Name = "menuitem_login";
            this.menuitem_login.Size = new System.Drawing.Size(96, 24);
            this.menuitem_login.Text = "صفحه ورود";
            this.menuitem_login.Click += new System.EventHandler(this.menuitem_login_Click);
            // 
            // menuitem_EmployeeSalaryCalculator
            // 
            this.menuitem_EmployeeSalaryCalculator.Name = "menuitem_EmployeeSalaryCalculator";
            this.menuitem_EmployeeSalaryCalculator.Size = new System.Drawing.Size(154, 24);
            this.menuitem_EmployeeSalaryCalculator.Text = "محاسبه حقوق کارمند";
            // 
            // menuTop
            // 
            this.menuTop.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuTop.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuitem_login,
            this.menuitem_EmployeeSalaryCalculator});
            this.menuTop.Location = new System.Drawing.Point(0, 0);
            this.menuTop.Name = "menuTop";
            this.menuTop.Size = new System.Drawing.Size(865, 28);
            this.menuTop.TabIndex = 1;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(865, 366);
            this.Controls.Add(this.cmbMilitaryStatus);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.cmbJensiat);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtAyabZahab);
            this.Controls.Add(this.txtHagheMaskan);
            this.Controls.Add(this.txtHoghoghePaye);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.updownTax);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbStatusOfMariege);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbTypeOfEmploye);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuTop;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMain";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "فرم اصلی";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.updownTax)).EndInit();
            this.menuTop.ResumeLayout(false);
            this.menuTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ComboBox cmbTypeOfEmploye;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbStatusOfMariege;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown updownTax;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtHoghoghePaye;
        private System.Windows.Forms.TextBox txtHagheMaskan;
        private System.Windows.Forms.TextBox txtAyabZahab;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbJensiat;
        private System.Windows.Forms.ComboBox cmbMilitaryStatus;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ToolStripMenuItem menuitem_login;
        private System.Windows.Forms.ToolStripMenuItem menuitem_EmployeeSalaryCalculator;
        private System.Windows.Forms.MenuStrip menuTop;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.ToolStripLabel lblJameKosorat;
        private System.Windows.Forms.ToolStripLabel toolStripLabel4;
        private System.Windows.Forms.ToolStripLabel lblJameHoghogh;
        private System.Windows.Forms.ToolStripLabel toolStripLabel6;
        private System.Windows.Forms.ToolStripLabel lblKhaleseDaryafti;
    }
}