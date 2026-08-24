
namespace Project_Student
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.listView1 = new System.Windows.Forms.ListView();
            this.clmnID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmnName1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmnSkills = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmnGender = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmnDateRegister1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.imageList2 = new System.Windows.Forms.ImageList(this.components);
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.cbView = new System.Windows.Forms.ComboBox();
            this.gbCard = new System.Windows.Forms.GroupBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lbRegisterDate = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbGender = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbSkills = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbName = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.picStudent = new System.Windows.Forms.PictureBox();
            this.lbID = new System.Windows.Forms.Label();
            this.lblClock = new System.Windows.Forms.Label();
            this.lbDate = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lbNumberOfStudent = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.cbSkills = new System.Windows.Forms.ComboBox();
            this.tbName = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.rbMale = new System.Windows.Forms.RadioButton();
            this.btnEdit = new System.Windows.Forms.Button();
            this.rbFemal = new System.Windows.Forms.RadioButton();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.dtpRegister = new System.Windows.Forms.DateTimePicker();
            this.gbInput = new System.Windows.Forms.GroupBox();
            this.pnlSetting = new System.Windows.Forms.Panel();
            this.btnAboutDev = new System.Windows.Forms.Button();
            this.btnAboutDr = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.picFemalIcon = new System.Windows.Forms.PictureBox();
            this.picSubmit = new System.Windows.Forms.PictureBox();
            this.picEdit = new System.Windows.Forms.PictureBox();
            this.picMaleIcon = new System.Windows.Forms.PictureBox();
            this.picDelete = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.tbSearch = new System.Windows.Forms.TextBox();
            this.picFlag = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.gbCard.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picStudent)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.gbInput.SuspendLayout();
            this.pnlSetting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFemalIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSubmit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMaleIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDelete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFlag)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(361, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "جامعة تعز";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // listView1
            // 
            this.listView1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(237)))), ((int)(((byte)(246)))));
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmnID,
            this.clmnName1,
            this.clmnSkills,
            this.clmnGender,
            this.clmnDateRegister1});
            this.listView1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.LargeImageList = this.imageList2;
            this.listView1.Location = new System.Drawing.Point(-4, 315);
            this.listView1.Name = "listView1";
            this.listView1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.listView1.RightToLeftLayout = true;
            this.listView1.Size = new System.Drawing.Size(1027, 400);
            this.listView1.SmallImageList = this.imageList1;
            this.listView1.TabIndex = 1;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // clmnID
            // 
            this.clmnID.Text = "الرقم";
            this.clmnID.Width = 50;
            // 
            // clmnName1
            // 
            this.clmnName1.Text = "الاسم";
            this.clmnName1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.clmnName1.Width = 330;
            // 
            // clmnSkills
            // 
            this.clmnSkills.Text = "المهارة";
            this.clmnSkills.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.clmnSkills.Width = 310;
            // 
            // clmnGender
            // 
            this.clmnGender.Text = "الحالة";
            this.clmnGender.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.clmnGender.Width = 150;
            // 
            // clmnDateRegister1
            // 
            this.clmnDateRegister1.Text = "تاريخ التسجيل";
            this.clmnDateRegister1.Width = 162;
            // 
            // imageList2
            // 
            this.imageList2.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList2.ImageStream")));
            this.imageList2.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList2.Images.SetKeyName(0, "femal.png");
            this.imageList2.Images.SetKeyName(1, "male.png");
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "femal.png");
            this.imageList1.Images.SetKeyName(1, "male.png");
            // 
            // cbView
            // 
            this.cbView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbView.FormattingEnabled = true;
            this.cbView.Items.AddRange(new object[] {
            "التفاصيل",
            "قائمة",
            "لوحات",
            "ايقونات صغيره",
            "ايقونات كبيرة"});
            this.cbView.Location = new System.Drawing.Point(3, 290);
            this.cbView.Name = "cbView";
            this.cbView.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbView.Size = new System.Drawing.Size(468, 21);
            this.cbView.TabIndex = 2;
            this.cbView.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // gbCard
            // 
            this.gbCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(237)))), ((int)(((byte)(246)))));
            this.gbCard.Controls.Add(this.panel4);
            this.gbCard.Controls.Add(this.panel3);
            this.gbCard.Controls.Add(this.panel2);
            this.gbCard.Controls.Add(this.panel1);
            this.gbCard.Controls.Add(this.label11);
            this.gbCard.Controls.Add(this.label8);
            this.gbCard.Controls.Add(this.label6);
            this.gbCard.Controls.Add(this.label5);
            this.gbCard.Controls.Add(this.label3);
            this.gbCard.Controls.Add(this.label2);
            this.gbCard.Controls.Add(this.picStudent);
            this.gbCard.Controls.Add(this.lbID);
            this.gbCard.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.gbCard.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCard.Location = new System.Drawing.Point(1029, 315);
            this.gbCard.Name = "gbCard";
            this.gbCard.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gbCard.Size = new System.Drawing.Size(349, 407);
            this.gbCard.TabIndex = 3;
            this.gbCard.TabStop = false;
            this.gbCard.Text = "البطاقة التعريفية";
            this.gbCard.Enter += new System.EventHandler(this.gbCard_Enter);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lbRegisterDate);
            this.panel4.Location = new System.Drawing.Point(22, 363);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(146, 21);
            this.panel4.TabIndex = 33;
            this.panel4.Paint += new System.Windows.Forms.PaintEventHandler(this.panel4_Paint);
            // 
            // lbRegisterDate
            // 
            this.lbRegisterDate.AutoSize = true;
            this.lbRegisterDate.Dock = System.Windows.Forms.DockStyle.Right;
            this.lbRegisterDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRegisterDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbRegisterDate.Location = new System.Drawing.Point(132, 0);
            this.lbRegisterDate.Name = "lbRegisterDate";
            this.lbRegisterDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbRegisterDate.Size = new System.Drawing.Size(14, 21);
            this.lbRegisterDate.TabIndex = 13;
            this.lbRegisterDate.Text = ".";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lbGender);
            this.panel3.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel3.Location = new System.Drawing.Point(100, 212);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(106, 21);
            this.panel3.TabIndex = 30;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // lbGender
            // 
            this.lbGender.AutoSize = true;
            this.lbGender.Dock = System.Windows.Forms.DockStyle.Right;
            this.lbGender.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbGender.Location = new System.Drawing.Point(92, 0);
            this.lbGender.Name = "lbGender";
            this.lbGender.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbGender.Size = new System.Drawing.Size(14, 21);
            this.lbGender.TabIndex = 32;
            this.lbGender.Text = ".";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lbSkills);
            this.panel2.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.Location = new System.Drawing.Point(9, 259);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(195, 59);
            this.panel2.TabIndex = 31;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // lbSkills
            // 
            this.lbSkills.AutoSize = true;
            this.lbSkills.Dock = System.Windows.Forms.DockStyle.Right;
            this.lbSkills.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSkills.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbSkills.Location = new System.Drawing.Point(181, 0);
            this.lbSkills.MaximumSize = new System.Drawing.Size(112, 0);
            this.lbSkills.Name = "lbSkills";
            this.lbSkills.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbSkills.Size = new System.Drawing.Size(14, 21);
            this.lbSkills.TabIndex = 10;
            this.lbSkills.Text = ".";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lbName);
            this.panel1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(4, 324);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 28);
            this.panel1.TabIndex = 30;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lbName
            // 
            this.lbName.AutoSize = true;
            this.lbName.Dock = System.Windows.Forms.DockStyle.Right;
            this.lbName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbName.Location = new System.Drawing.Point(186, 0);
            this.lbName.Name = "lbName";
            this.lbName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbName.Size = new System.Drawing.Size(14, 21);
            this.lbName.TabIndex = 15;
            this.lbName.Text = ".";
            this.lbName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(215, 212);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(98, 23);
            this.label11.TabIndex = 14;
            this.label11.Text = "  الحالة   :";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(209, 324);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(113, 23);
            this.label8.TabIndex = 7;
            this.label8.Text = "   الاسم   : ";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(215, 259);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 23);
            this.label6.TabIndex = 5;
            this.label6.Text = "   المهارة   :";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(147, 79);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 16);
            this.label5.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(168, 361);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(161, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "تاريخ التسجيل   :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(215, 170);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "   الرقم   :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // picStudent
            // 
            this.picStudent.Location = new System.Drawing.Point(-30, 11);
            this.picStudent.Name = "picStudent";
            this.picStudent.Size = new System.Drawing.Size(232, 156);
            this.picStudent.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picStudent.TabIndex = 0;
            this.picStudent.TabStop = false;
            // 
            // lbID
            // 
            this.lbID.AutoSize = true;
            this.lbID.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbID.Location = new System.Drawing.Point(182, 170);
            this.lbID.Name = "lbID";
            this.lbID.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbID.Size = new System.Drawing.Size(16, 23);
            this.lbID.TabIndex = 8;
            this.lbID.Text = ".";
            this.lbID.Click += new System.EventHandler(this.lbID_Click);
            // 
            // lblClock
            // 
            this.lblClock.AutoSize = true;
            this.lblClock.BackColor = System.Drawing.Color.Transparent;
            this.lblClock.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblClock.ForeColor = System.Drawing.Color.LightSlateGray;
            this.lblClock.Location = new System.Drawing.Point(3, 87);
            this.lblClock.Name = "lblClock";
            this.lblClock.Size = new System.Drawing.Size(78, 19);
            this.lblClock.TabIndex = 5;
            this.lblClock.Text = "00:00 am";
            this.lblClock.Click += new System.EventHandler(this.lblClock_Click);
            // 
            // lbDate
            // 
            this.lbDate.AutoSize = true;
            this.lbDate.BackColor = System.Drawing.Color.Transparent;
            this.lbDate.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lbDate.ForeColor = System.Drawing.Color.LightSlateGray;
            this.lbDate.Location = new System.Drawing.Point(4, 119);
            this.lbDate.Name = "lbDate";
            this.lbDate.Size = new System.Drawing.Size(71, 19);
            this.lbDate.TabIndex = 6;
            this.lbDate.Text = "2/3/2026";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(477, 287);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(55, 21);
            this.label10.TabIndex = 7;
            this.label10.Text = "الترتيب";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Transparent;
            this.groupBox3.Controls.Add(this.lbNumberOfStudent);
            this.groupBox3.ForeColor = System.Drawing.Color.DarkCyan;
            this.groupBox3.Location = new System.Drawing.Point(399, 158);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(132, 48);
            this.groupBox3.TabIndex = 29;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "عدد الطلاب";
            // 
            // lbNumberOfStudent
            // 
            this.lbNumberOfStudent.AutoSize = true;
            this.lbNumberOfStudent.BackColor = System.Drawing.Color.Transparent;
            this.lbNumberOfStudent.Font = new System.Drawing.Font("Akhbar MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lbNumberOfStudent.Location = new System.Drawing.Point(48, 17);
            this.lbNumberOfStudent.Name = "lbNumberOfStudent";
            this.lbNumberOfStudent.Size = new System.Drawing.Size(19, 24);
            this.lbNumberOfStudent.TabIndex = 0;
            this.lbNumberOfStudent.Text = "0";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(214, 165);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(97, 21);
            this.label13.TabIndex = 17;
            this.label13.Text = "تاريخ التسجيل";
            // 
            // cbSkills
            // 
            this.cbSkills.BackColor = System.Drawing.Color.White;
            this.cbSkills.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.cbSkills.FormattingEnabled = true;
            this.cbSkills.Items.AddRange(new object[] {
            "               رسم",
            "               خط",
            "               كتابة               ",
            "               تأليف",
            "               مسرح",
            "               تصميم",
            "               برمجيات",
            "               رياضيات               ",
            "               طبخ",
            "               حوارات               "});
            this.cbSkills.Location = new System.Drawing.Point(50, 117);
            this.cbSkills.Name = "cbSkills";
            this.cbSkills.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbSkills.Size = new System.Drawing.Size(202, 29);
            this.cbSkills.TabIndex = 15;
            // 
            // tbName
            // 
            this.tbName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.tbName.Location = new System.Drawing.Point(47, 45);
            this.tbName.Multiline = true;
            this.tbName.Name = "tbName";
            this.tbName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tbName.Size = new System.Drawing.Size(202, 21);
            this.tbName.TabIndex = 8;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this.btnDelete.Location = new System.Drawing.Point(233, 284);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnDelete.Size = new System.Drawing.Size(58, 23);
            this.btnDelete.TabIndex = 23;
            this.btnDelete.Text = "حذف";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnDelete.MouseEnter += new System.EventHandler(this.btnDelete_MouseEnter);
            this.btnDelete.MouseLeave += new System.EventHandler(this.btnDelete_MouseLeave);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(258, 45);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(45, 21);
            this.label14.TabIndex = 12;
            this.label14.Text = "الاسم";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Location = new System.Drawing.Point(250, 117);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(54, 21);
            this.label15.TabIndex = 19;
            this.label15.Text = "المهارة";
            // 
            // rbMale
            // 
            this.rbMale.AutoSize = true;
            this.rbMale.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.rbMale.Location = new System.Drawing.Point(233, 223);
            this.rbMale.Name = "rbMale";
            this.rbMale.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rbMale.Size = new System.Drawing.Size(51, 25);
            this.rbMale.TabIndex = 22;
            this.rbMale.TabStop = true;
            this.rbMale.Text = "ذكر";
            this.rbMale.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(158)))), ((int)(((byte)(245)))));
            this.btnEdit.Location = new System.Drawing.Point(126, 284);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnEdit.Size = new System.Drawing.Size(58, 23);
            this.btnEdit.TabIndex = 24;
            this.btnEdit.Text = "تعديل";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            this.btnEdit.MouseEnter += new System.EventHandler(this.btnEdit_MouseEnter);
            this.btnEdit.MouseLeave += new System.EventHandler(this.btnEdit_MouseLeave);
            // 
            // rbFemal
            // 
            this.rbFemal.AutoSize = true;
            this.rbFemal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.rbFemal.Location = new System.Drawing.Point(114, 224);
            this.rbFemal.Name = "rbFemal";
            this.rbFemal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rbFemal.Size = new System.Drawing.Size(55, 25);
            this.rbFemal.TabIndex = 23;
            this.rbFemal.TabStop = true;
            this.rbFemal.Text = "انثى";
            this.rbFemal.UseVisualStyleBackColor = true;
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(175)))), ((int)(((byte)(176)))));
            this.btnSubmit.Location = new System.Drawing.Point(38, 283);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnSubmit.Size = new System.Drawing.Size(58, 23);
            this.btnSubmit.TabIndex = 22;
            this.btnSubmit.Text = "حفظ";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            this.btnSubmit.MouseEnter += new System.EventHandler(this.btnSubmit_MouseEnter);
            this.btnSubmit.MouseLeave += new System.EventHandler(this.btnSubmit_MouseLeave);
            // 
            // dtpRegister
            // 
            this.dtpRegister.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.dtpRegister.Location = new System.Drawing.Point(44, 165);
            this.dtpRegister.MaxDate = new System.DateTime(2027, 1, 1, 0, 0, 0, 0);
            this.dtpRegister.MinDate = new System.DateTime(2006, 12, 31, 0, 0, 0, 0);
            this.dtpRegister.Name = "dtpRegister";
            this.dtpRegister.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpRegister.Size = new System.Drawing.Size(140, 29);
            this.dtpRegister.TabIndex = 31;
            this.dtpRegister.Value = new System.DateTime(2025, 1, 1, 0, 0, 0, 0);
            // 
            // gbInput
            // 
            this.gbInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.gbInput.Controls.Add(this.pnlSetting);
            this.gbInput.Controls.Add(this.pictureBox1);
            this.gbInput.Controls.Add(this.panel5);
            this.gbInput.Controls.Add(this.dtpRegister);
            this.gbInput.Controls.Add(this.picFemalIcon);
            this.gbInput.Controls.Add(this.picSubmit);
            this.gbInput.Controls.Add(this.picEdit);
            this.gbInput.Controls.Add(this.btnSubmit);
            this.gbInput.Controls.Add(this.picMaleIcon);
            this.gbInput.Controls.Add(this.rbFemal);
            this.gbInput.Controls.Add(this.btnEdit);
            this.gbInput.Controls.Add(this.picDelete);
            this.gbInput.Controls.Add(this.rbMale);
            this.gbInput.Controls.Add(this.label15);
            this.gbInput.Controls.Add(this.label14);
            this.gbInput.Controls.Add(this.btnDelete);
            this.gbInput.Controls.Add(this.tbName);
            this.gbInput.Controls.Add(this.cbSkills);
            this.gbInput.Controls.Add(this.label13);
            this.gbInput.Location = new System.Drawing.Point(1029, -26);
            this.gbInput.Name = "gbInput";
            this.gbInput.Size = new System.Drawing.Size(348, 327);
            this.gbInput.TabIndex = 28;
            this.gbInput.TabStop = false;
            // 
            // pnlSetting
            // 
            this.pnlSetting.BackColor = System.Drawing.Color.Silver;
            this.pnlSetting.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlSetting.Controls.Add(this.btnAboutDev);
            this.pnlSetting.Controls.Add(this.btnAboutDr);
            this.pnlSetting.Location = new System.Drawing.Point(225, 51);
            this.pnlSetting.Name = "pnlSetting";
            this.pnlSetting.Size = new System.Drawing.Size(95, 67);
            this.pnlSetting.TabIndex = 31;
            this.pnlSetting.Visible = false;
            // 
            // btnAboutDev
            // 
            this.btnAboutDev.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnAboutDev.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnAboutDev.Location = new System.Drawing.Point(8, 36);
            this.btnAboutDev.Name = "btnAboutDev";
            this.btnAboutDev.Size = new System.Drawing.Size(75, 23);
            this.btnAboutDev.TabIndex = 31;
            this.btnAboutDev.Text = "عن المطور";
            this.btnAboutDev.UseVisualStyleBackColor = false;
            this.btnAboutDev.Click += new System.EventHandler(this.btnAboutDev_Click);
            this.btnAboutDev.MouseEnter += new System.EventHandler(this.btnAboutDev_MouseEnter);
            this.btnAboutDev.MouseLeave += new System.EventHandler(this.btnAboutDev_MouseLeave);
            // 
            // btnAboutDr
            // 
            this.btnAboutDr.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnAboutDr.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnAboutDr.Location = new System.Drawing.Point(8, 9);
            this.btnAboutDr.Name = "btnAboutDr";
            this.btnAboutDr.Size = new System.Drawing.Size(75, 23);
            this.btnAboutDr.TabIndex = 32;
            this.btnAboutDr.Text = "عن الدكتور";
            this.btnAboutDr.UseVisualStyleBackColor = false;
            this.btnAboutDr.Click += new System.EventHandler(this.btnAboutDr_Click);
            this.btnAboutDr.MouseEnter += new System.EventHandler(this.btnAboutDr_MouseEnter);
            this.btnAboutDr.MouseLeave += new System.EventHandler(this.btnAboutDr_MouseLeave);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Project_Student.Properties.Resources.settingWhite;
            this.pictureBox1.Location = new System.Drawing.Point(302, 30);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(32, 25);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Black;
            this.panel5.Location = new System.Drawing.Point(49, 65);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(200, 1);
            this.panel5.TabIndex = 31;
            // 
            // picFemalIcon
            // 
            this.picFemalIcon.BackColor = System.Drawing.Color.Transparent;
            this.picFemalIcon.Location = new System.Drawing.Point(77, 226);
            this.picFemalIcon.Name = "picFemalIcon";
            this.picFemalIcon.Size = new System.Drawing.Size(31, 22);
            this.picFemalIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFemalIcon.TabIndex = 29;
            this.picFemalIcon.TabStop = false;
            // 
            // picSubmit
            // 
            this.picSubmit.BackColor = System.Drawing.Color.Transparent;
            this.picSubmit.Location = new System.Drawing.Point(93, 283);
            this.picSubmit.Name = "picSubmit";
            this.picSubmit.Size = new System.Drawing.Size(31, 22);
            this.picSubmit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSubmit.TabIndex = 26;
            this.picSubmit.TabStop = false;
            // 
            // picEdit
            // 
            this.picEdit.BackColor = System.Drawing.Color.Transparent;
            this.picEdit.Location = new System.Drawing.Point(181, 284);
            this.picEdit.Name = "picEdit";
            this.picEdit.Size = new System.Drawing.Size(31, 22);
            this.picEdit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picEdit.TabIndex = 27;
            this.picEdit.TabStop = false;
            // 
            // picMaleIcon
            // 
            this.picMaleIcon.BackColor = System.Drawing.Color.Transparent;
            this.picMaleIcon.Location = new System.Drawing.Point(203, 226);
            this.picMaleIcon.Name = "picMaleIcon";
            this.picMaleIcon.Size = new System.Drawing.Size(31, 22);
            this.picMaleIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMaleIcon.TabIndex = 30;
            this.picMaleIcon.TabStop = false;
            // 
            // picDelete
            // 
            this.picDelete.BackColor = System.Drawing.Color.Transparent;
            this.picDelete.Location = new System.Drawing.Point(288, 285);
            this.picDelete.Name = "picDelete";
            this.picDelete.Size = new System.Drawing.Size(31, 22);
            this.picDelete.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDelete.TabIndex = 25;
            this.picDelete.TabStop = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(172)))), ((int)(((byte)(13)))));
            this.button1.Location = new System.Drawing.Point(971, 1);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(58, 23);
            this.button1.TabIndex = 30;
            this.button1.Text = "تحديث";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            this.button1.MouseEnter += new System.EventHandler(this.button1_MouseEnter);
            this.button1.MouseLeave += new System.EventHandler(this.button1_MouseLeave);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.Lime;
            this.btnSearch.Location = new System.Drawing.Point(576, 286);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnSearch.Size = new System.Drawing.Size(58, 23);
            this.btnSearch.TabIndex = 32;
            this.btnSearch.Text = "بحث";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            this.btnSearch.MouseEnter += new System.EventHandler(this.btnSearch_MouseEnter);
            this.btnSearch.MouseLeave += new System.EventHandler(this.btnSearch_MouseLeave);
            // 
            // tbSearch
            // 
            this.tbSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.tbSearch.Location = new System.Drawing.Point(640, 286);
            this.tbSearch.Multiline = true;
            this.tbSearch.Name = "tbSearch";
            this.tbSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tbSearch.Size = new System.Drawing.Size(383, 21);
            this.tbSearch.TabIndex = 32;
            // 
            // picFlag
            // 
            this.picFlag.BackColor = System.Drawing.Color.Transparent;
            this.picFlag.Image = global::Project_Student.Properties.Resources.Taiz_University_white;
            this.picFlag.Location = new System.Drawing.Point(-17, 1);
            this.picFlag.Name = "picFlag";
            this.picFlag.Size = new System.Drawing.Size(117, 83);
            this.picFlag.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFlag.TabIndex = 4;
            this.picFlag.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Location = new System.Drawing.Point(492, 1);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(282, 40);
            this.label4.TabIndex = 33;
            this.label4.Text = "بوابة تسجيل المهارات-";
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.Black;
            this.panel6.Location = new System.Drawing.Point(350, 44);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(430, 1);
            this.panel6.TabIndex = 34;
            // 
            // Form1
            // 
            this.AcceptButton = this.btnSubmit;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1301, 551);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.gbInput);
            this.Controls.Add(this.lbDate);
            this.Controls.Add(this.lblClock);
            this.Controls.Add(this.picFlag);
            this.Controls.Add(this.gbCard);
            this.Controls.Add(this.cbView);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Form1";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbCard.ResumeLayout(false);
            this.gbCard.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picStudent)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.gbInput.ResumeLayout(false);
            this.gbInput.PerformLayout();
            this.pnlSetting.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFemalIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSubmit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMaleIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDelete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFlag)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ComboBox cbView;
        private System.Windows.Forms.GroupBox gbCard;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox picStudent;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox picFlag;
        private System.Windows.Forms.Label lblClock;
        private System.Windows.Forms.Label lbDate;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label lbNumberOfStudent;
        private System.Windows.Forms.Label lbID;
        private System.Windows.Forms.Label lbRegisterDate;
        private System.Windows.Forms.Label lbSkills;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lbName;
        private System.Windows.Forms.ImageList imageList2;
        private System.Windows.Forms.ColumnHeader clmnID;
        private System.Windows.Forms.ColumnHeader clmnName1;
        private System.Windows.Forms.ColumnHeader clmnSkills;
        private System.Windows.Forms.ColumnHeader clmnGender;
        private System.Windows.Forms.ColumnHeader clmnDateRegister1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cbSkills;
        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.RadioButton rbMale;
        private System.Windows.Forms.PictureBox picDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.RadioButton rbFemal;
        private System.Windows.Forms.PictureBox picMaleIcon;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.PictureBox picEdit;
        private System.Windows.Forms.PictureBox picSubmit;
        private System.Windows.Forms.PictureBox picFemalIcon;
        private System.Windows.Forms.DateTimePicker dtpRegister;
        private System.Windows.Forms.GroupBox gbInput;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lbGender;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel pnlSetting;
        private System.Windows.Forms.Button btnAboutDev;
        private System.Windows.Forms.Button btnAboutDr;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox tbSearch;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel6;
    }
}

