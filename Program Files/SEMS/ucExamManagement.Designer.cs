namespace SEMS
{
    partial class ucExamManagement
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControlExamManagement = new System.Windows.Forms.TabControl();
            this.tabPageSchedules = new System.Windows.Forms.TabPage();
            this.groupBoxSchedulesList = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.CbExamSchedules = new System.Windows.Forms.ComboBox();
            this.dgvSchedules = new System.Windows.Forms.DataGridView();
            this.panelScheduleButtons = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.btnDeleteSchedule = new System.Windows.Forms.Button();
            this.btnScheduleDetail = new System.Windows.Forms.Button();
            this.btnEditSchedule = new System.Windows.Forms.Button();
            this.btnSaveSchedule = new System.Windows.Forms.Button();
            this.btnAddSchedule = new System.Windows.Forms.Button();
            this.groupBoxScheduleInfo = new System.Windows.Forms.GroupBox();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.cbScheduleClass = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblScheduleID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtScheduleDescription = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tabPageExams = new System.Windows.Forms.TabPage();
            this.groupBoxExamsList = new System.Windows.Forms.GroupBox();
            this.dgvExams = new System.Windows.Forms.DataGridView();
            this.panelExamButtons = new System.Windows.Forms.Panel();
            this.btnDeleteExam = new System.Windows.Forms.Button();
            this.btnEditExam = new System.Windows.Forms.Button();
            this.btnSaveExam = new System.Windows.Forms.Button();
            this.btnAddExam = new System.Windows.Forms.Button();
            this.groupBoxExamInfo = new System.Windows.Forms.GroupBox();
            this.txtQuestionText = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.nudPassingMark = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.nudFullMark = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.cbExamSubject = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.lblExamID = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtExamTitle = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tabControlExamManagement.SuspendLayout();
            this.tabPageSchedules.SuspendLayout();
            this.groupBoxSchedulesList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).BeginInit();
            this.panelScheduleButtons.SuspendLayout();
            this.groupBoxScheduleInfo.SuspendLayout();
            this.tabPageExams.SuspendLayout();
            this.groupBoxExamsList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExams)).BeginInit();
            this.panelExamButtons.SuspendLayout();
            this.groupBoxExamInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPassingMark)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFullMark)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlExamManagement
            // 
            this.tabControlExamManagement.Controls.Add(this.tabPageSchedules);
            this.tabControlExamManagement.Controls.Add(this.tabPageExams);
            this.tabControlExamManagement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlExamManagement.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControlExamManagement.Location = new System.Drawing.Point(0, 0);
            this.tabControlExamManagement.Name = "tabControlExamManagement";
            this.tabControlExamManagement.Padding = new System.Drawing.Point(20, 10);
            this.tabControlExamManagement.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tabControlExamManagement.RightToLeftLayout = true;
            this.tabControlExamManagement.SelectedIndex = 0;
            this.tabControlExamManagement.Size = new System.Drawing.Size(1082, 600);
            this.tabControlExamManagement.TabIndex = 0;
            // 
            // tabPageSchedules
            // 
            this.tabPageSchedules.Controls.Add(this.groupBoxSchedulesList);
            this.tabPageSchedules.Controls.Add(this.panelScheduleButtons);
            this.tabPageSchedules.Controls.Add(this.groupBoxScheduleInfo);
            this.tabPageSchedules.Location = new System.Drawing.Point(4, 39);
            this.tabPageSchedules.Name = "tabPageSchedules";
            this.tabPageSchedules.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSchedules.Size = new System.Drawing.Size(1074, 557);
            this.tabPageSchedules.TabIndex = 0;
            this.tabPageSchedules.Text = "جداول الامتحانات";
            this.tabPageSchedules.UseVisualStyleBackColor = true;
            // 
            // groupBoxSchedulesList
            // 
            this.groupBoxSchedulesList.Controls.Add(this.label11);
            this.groupBoxSchedulesList.Controls.Add(this.CbExamSchedules);
            this.groupBoxSchedulesList.Controls.Add(this.dgvSchedules);
            this.groupBoxSchedulesList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxSchedulesList.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxSchedulesList.Location = new System.Drawing.Point(3, 223);
            this.groupBoxSchedulesList.Name = "groupBoxSchedulesList";
            this.groupBoxSchedulesList.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBoxSchedulesList.Size = new System.Drawing.Size(1068, 331);
            this.groupBoxSchedulesList.TabIndex = 2;
            this.groupBoxSchedulesList.TabStop = false;
            this.groupBoxSchedulesList.Text = "قائمة جداول الامتحانات";
            // 
            // label11
            // 
            this.label11.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(1009, 24);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(56, 17);
            this.label11.TabIndex = 8;
            this.label11.Text = "الجداول:";
            // 
            // CbExamSchedules
            // 
            this.CbExamSchedules.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CbExamSchedules.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CbExamSchedules.FormattingEnabled = true;
            this.CbExamSchedules.Location = new System.Drawing.Point(750, 21);
            this.CbExamSchedules.Name = "CbExamSchedules";
            this.CbExamSchedules.Size = new System.Drawing.Size(250, 24);
            this.CbExamSchedules.TabIndex = 1;
            this.CbExamSchedules.SelectedIndexChanged += new System.EventHandler(this.CbExam_SelectedIndexChanged);
            // 
            // dgvSchedules
            // 
            this.dgvSchedules.AllowUserToAddRows = false;
            this.dgvSchedules.AllowUserToDeleteRows = false;
            this.dgvSchedules.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSchedules.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSchedules.BackgroundColor = System.Drawing.Color.White;
            this.dgvSchedules.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSchedules.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvSchedules.Location = new System.Drawing.Point(3, 51);
            this.dgvSchedules.MultiSelect = false;
            this.dgvSchedules.Name = "dgvSchedules";
            this.dgvSchedules.ReadOnly = true;
            this.dgvSchedules.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvSchedules.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSchedules.Size = new System.Drawing.Size(1062, 277);
            this.dgvSchedules.TabIndex = 0;
            this.dgvSchedules.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSchedules_CellDoubleClick);
            // 
            // panelScheduleButtons
            // 
            this.panelScheduleButtons.Controls.Add(this.button1);
            this.panelScheduleButtons.Controls.Add(this.btnDeleteSchedule);
            this.panelScheduleButtons.Controls.Add(this.btnScheduleDetail);
            this.panelScheduleButtons.Controls.Add(this.btnEditSchedule);
            this.panelScheduleButtons.Controls.Add(this.btnSaveSchedule);
            this.panelScheduleButtons.Controls.Add(this.btnAddSchedule);
            this.panelScheduleButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelScheduleButtons.Location = new System.Drawing.Point(3, 163);
            this.panelScheduleButtons.Name = "panelScheduleButtons";
            this.panelScheduleButtons.Size = new System.Drawing.Size(1068, 60);
            this.panelScheduleButtons.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.SystemColors.Control;
            this.button1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.button1.Location = new System.Drawing.Point(209, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(175, 35);
            this.button1.TabIndex = 8;
            this.button1.Text = "عرض جدول الامتحانات";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnDeleteSchedule
            // 
            this.btnDeleteSchedule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteSchedule.BackColor = System.Drawing.SystemColors.Control;
            this.btnDeleteSchedule.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteSchedule.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnDeleteSchedule.Location = new System.Drawing.Point(640, 12);
            this.btnDeleteSchedule.Name = "btnDeleteSchedule";
            this.btnDeleteSchedule.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteSchedule.TabIndex = 3;
            this.btnDeleteSchedule.Text = "حذف";
            this.btnDeleteSchedule.UseVisualStyleBackColor = false;
            this.btnDeleteSchedule.Click += new System.EventHandler(this.btnDeleteSchedule_Click);
            // 
            // btnScheduleDetail
            // 
            this.btnScheduleDetail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnScheduleDetail.BackColor = System.Drawing.SystemColors.Control;
            this.btnScheduleDetail.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnScheduleDetail.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnScheduleDetail.Location = new System.Drawing.Point(390, 12);
            this.btnScheduleDetail.Name = "btnScheduleDetail";
            this.btnScheduleDetail.Size = new System.Drawing.Size(175, 35);
            this.btnScheduleDetail.TabIndex = 4;
            this.btnScheduleDetail.Text = "تعديل معلومات الجدول";
            this.btnScheduleDetail.UseVisualStyleBackColor = false;
            this.btnScheduleDetail.Click += new System.EventHandler(this.btnScheduleDetail_Click);
            // 
            // btnEditSchedule
            // 
            this.btnEditSchedule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditSchedule.BackColor = System.Drawing.SystemColors.Control;
            this.btnEditSchedule.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditSchedule.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnEditSchedule.Location = new System.Drawing.Point(746, 12);
            this.btnEditSchedule.Name = "btnEditSchedule";
            this.btnEditSchedule.Size = new System.Drawing.Size(100, 35);
            this.btnEditSchedule.TabIndex = 2;
            this.btnEditSchedule.Text = "تعديل";
            this.btnEditSchedule.UseVisualStyleBackColor = false;
            this.btnEditSchedule.Click += new System.EventHandler(this.btnEditSchedule_Click);
            // 
            // btnSaveSchedule
            // 
            this.btnSaveSchedule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveSchedule.BackColor = System.Drawing.SystemColors.Control;
            this.btnSaveSchedule.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveSchedule.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnSaveSchedule.Location = new System.Drawing.Point(852, 12);
            this.btnSaveSchedule.Name = "btnSaveSchedule";
            this.btnSaveSchedule.Size = new System.Drawing.Size(100, 35);
            this.btnSaveSchedule.TabIndex = 1;
            this.btnSaveSchedule.Text = "حفظ";
            this.btnSaveSchedule.UseVisualStyleBackColor = false;
            this.btnSaveSchedule.Click += new System.EventHandler(this.btnSaveSchedule_Click);
            // 
            // btnAddSchedule
            // 
            this.btnAddSchedule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddSchedule.BackColor = System.Drawing.SystemColors.Control;
            this.btnAddSchedule.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddSchedule.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnAddSchedule.Location = new System.Drawing.Point(958, 12);
            this.btnAddSchedule.Name = "btnAddSchedule";
            this.btnAddSchedule.Size = new System.Drawing.Size(100, 35);
            this.btnAddSchedule.TabIndex = 0;
            this.btnAddSchedule.Text = "جديد";
            this.btnAddSchedule.UseVisualStyleBackColor = false;
            this.btnAddSchedule.Click += new System.EventHandler(this.btnAddSchedule_Click);
            // 
            // groupBoxScheduleInfo
            // 
            this.groupBoxScheduleInfo.Controls.Add(this.dtpStartDate);
            this.groupBoxScheduleInfo.Controls.Add(this.label4);
            this.groupBoxScheduleInfo.Controls.Add(this.cbScheduleClass);
            this.groupBoxScheduleInfo.Controls.Add(this.label3);
            this.groupBoxScheduleInfo.Controls.Add(this.lblScheduleID);
            this.groupBoxScheduleInfo.Controls.Add(this.label1);
            this.groupBoxScheduleInfo.Controls.Add(this.txtScheduleDescription);
            this.groupBoxScheduleInfo.Controls.Add(this.label2);
            this.groupBoxScheduleInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxScheduleInfo.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxScheduleInfo.Location = new System.Drawing.Point(3, 3);
            this.groupBoxScheduleInfo.Name = "groupBoxScheduleInfo";
            this.groupBoxScheduleInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBoxScheduleInfo.Size = new System.Drawing.Size(1068, 160);
            this.groupBoxScheduleInfo.TabIndex = 0;
            this.groupBoxScheduleInfo.TabStop = false;
            this.groupBoxScheduleInfo.Text = "معلومات جدول الامتحان";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpStartDate.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(450, 120);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpStartDate.RightToLeftLayout = true;
            this.dtpStartDate.Size = new System.Drawing.Size(200, 24);
            this.dtpStartDate.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(670, 123);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 17);
            this.label4.TabIndex = 6;
            this.label4.Text = "تاريخ البداية:";
            // 
            // cbScheduleClass
            // 
            this.cbScheduleClass.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbScheduleClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbScheduleClass.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbScheduleClass.FormattingEnabled = true;
            this.cbScheduleClass.Location = new System.Drawing.Point(750, 120);
            this.cbScheduleClass.Name = "cbScheduleClass";
            this.cbScheduleClass.Size = new System.Drawing.Size(200, 24);
            this.cbScheduleClass.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1013, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "الصف:";
            // 
            // lblScheduleID
            // 
            this.lblScheduleID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblScheduleID.AutoSize = true;
            this.lblScheduleID.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScheduleID.Location = new System.Drawing.Point(916, 33);
            this.lblScheduleID.Name = "lblScheduleID";
            this.lblScheduleID.Size = new System.Drawing.Size(37, 17);
            this.lblScheduleID.TabIndex = 3;
            this.lblScheduleID.Text = "جديد";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1003, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "المعرف:";
            // 
            // txtScheduleDescription
            // 
            this.txtScheduleDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtScheduleDescription.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtScheduleDescription.Location = new System.Drawing.Point(450, 70);
            this.txtScheduleDescription.Multiline = true;
            this.txtScheduleDescription.Name = "txtScheduleDescription";
            this.txtScheduleDescription.Size = new System.Drawing.Size(500, 40);
            this.txtScheduleDescription.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(970, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 17);
            this.label2.TabIndex = 0;
            this.label2.Text = "وصف الجدول:";
            // 
            // tabPageExams
            // 
            this.tabPageExams.Controls.Add(this.groupBoxExamsList);
            this.tabPageExams.Controls.Add(this.panelExamButtons);
            this.tabPageExams.Controls.Add(this.groupBoxExamInfo);
            this.tabPageExams.Location = new System.Drawing.Point(4, 39);
            this.tabPageExams.Name = "tabPageExams";
            this.tabPageExams.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageExams.Size = new System.Drawing.Size(1074, 557);
            this.tabPageExams.TabIndex = 1;
            this.tabPageExams.Text = "الامتحانات";
            this.tabPageExams.UseVisualStyleBackColor = true;
            // 
            // groupBoxExamsList
            // 
            this.groupBoxExamsList.Controls.Add(this.dgvExams);
            this.groupBoxExamsList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxExamsList.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxExamsList.Location = new System.Drawing.Point(3, 283);
            this.groupBoxExamsList.Name = "groupBoxExamsList";
            this.groupBoxExamsList.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBoxExamsList.Size = new System.Drawing.Size(1068, 271);
            this.groupBoxExamsList.TabIndex = 2;
            this.groupBoxExamsList.TabStop = false;
            this.groupBoxExamsList.Text = "قائمة الامتحانات";
            // 
            // dgvExams
            // 
            this.dgvExams.AllowUserToAddRows = false;
            this.dgvExams.AllowUserToDeleteRows = false;
            this.dgvExams.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExams.BackgroundColor = System.Drawing.Color.White;
            this.dgvExams.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvExams.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvExams.Location = new System.Drawing.Point(3, 20);
            this.dgvExams.MultiSelect = false;
            this.dgvExams.Name = "dgvExams";
            this.dgvExams.ReadOnly = true;
            this.dgvExams.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvExams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExams.Size = new System.Drawing.Size(1062, 248);
            this.dgvExams.TabIndex = 0;
            this.dgvExams.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvExams_CellDoubleClick);
            // 
            // panelExamButtons
            // 
            this.panelExamButtons.Controls.Add(this.btnDeleteExam);
            this.panelExamButtons.Controls.Add(this.btnEditExam);
            this.panelExamButtons.Controls.Add(this.btnSaveExam);
            this.panelExamButtons.Controls.Add(this.btnAddExam);
            this.panelExamButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelExamButtons.Location = new System.Drawing.Point(3, 223);
            this.panelExamButtons.Name = "panelExamButtons";
            this.panelExamButtons.Size = new System.Drawing.Size(1068, 60);
            this.panelExamButtons.TabIndex = 1;
            // 
            // btnDeleteExam
            // 
            this.btnDeleteExam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteExam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnDeleteExam.FlatAppearance.BorderSize = 0;
            this.btnDeleteExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteExam.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteExam.ForeColor = System.Drawing.Color.White;
            this.btnDeleteExam.Location = new System.Drawing.Point(587, 12);
            this.btnDeleteExam.Name = "btnDeleteExam";
            this.btnDeleteExam.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteExam.TabIndex = 3;
            this.btnDeleteExam.Text = "حذف";
            this.btnDeleteExam.UseVisualStyleBackColor = false;
            this.btnDeleteExam.Click += new System.EventHandler(this.btnDeleteExam_Click);
            // 
            // btnEditExam
            // 
            this.btnEditExam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditExam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnEditExam.FlatAppearance.BorderSize = 0;
            this.btnEditExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditExam.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditExam.ForeColor = System.Drawing.Color.White;
            this.btnEditExam.Location = new System.Drawing.Point(707, 12);
            this.btnEditExam.Name = "btnEditExam";
            this.btnEditExam.Size = new System.Drawing.Size(100, 35);
            this.btnEditExam.TabIndex = 2;
            this.btnEditExam.Text = "تعديل";
            this.btnEditExam.UseVisualStyleBackColor = false;
            this.btnEditExam.Click += new System.EventHandler(this.btnEditExam_Click);
            // 
            // btnSaveExam
            // 
            this.btnSaveExam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveExam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnSaveExam.FlatAppearance.BorderSize = 0;
            this.btnSaveExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveExam.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveExam.ForeColor = System.Drawing.Color.White;
            this.btnSaveExam.Location = new System.Drawing.Point(827, 12);
            this.btnSaveExam.Name = "btnSaveExam";
            this.btnSaveExam.Size = new System.Drawing.Size(100, 35);
            this.btnSaveExam.TabIndex = 1;
            this.btnSaveExam.Text = "حفظ";
            this.btnSaveExam.UseVisualStyleBackColor = false;
            this.btnSaveExam.Click += new System.EventHandler(this.btnSaveExam_Click);
            // 
            // btnAddExam
            // 
            this.btnAddExam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddExam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnAddExam.FlatAppearance.BorderSize = 0;
            this.btnAddExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddExam.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddExam.ForeColor = System.Drawing.Color.White;
            this.btnAddExam.Location = new System.Drawing.Point(947, 12);
            this.btnAddExam.Name = "btnAddExam";
            this.btnAddExam.Size = new System.Drawing.Size(100, 35);
            this.btnAddExam.TabIndex = 0;
            this.btnAddExam.Text = "جديد";
            this.btnAddExam.UseVisualStyleBackColor = false;
            this.btnAddExam.Click += new System.EventHandler(this.btnAddExam_Click);
            // 
            // groupBoxExamInfo
            // 
            this.groupBoxExamInfo.Controls.Add(this.txtQuestionText);
            this.groupBoxExamInfo.Controls.Add(this.label10);
            this.groupBoxExamInfo.Controls.Add(this.nudPassingMark);
            this.groupBoxExamInfo.Controls.Add(this.label9);
            this.groupBoxExamInfo.Controls.Add(this.nudFullMark);
            this.groupBoxExamInfo.Controls.Add(this.label8);
            this.groupBoxExamInfo.Controls.Add(this.cbExamSubject);
            this.groupBoxExamInfo.Controls.Add(this.label7);
            this.groupBoxExamInfo.Controls.Add(this.lblExamID);
            this.groupBoxExamInfo.Controls.Add(this.label5);
            this.groupBoxExamInfo.Controls.Add(this.txtExamTitle);
            this.groupBoxExamInfo.Controls.Add(this.label6);
            this.groupBoxExamInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxExamInfo.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxExamInfo.Location = new System.Drawing.Point(3, 3);
            this.groupBoxExamInfo.Name = "groupBoxExamInfo";
            this.groupBoxExamInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBoxExamInfo.Size = new System.Drawing.Size(1068, 220);
            this.groupBoxExamInfo.TabIndex = 0;
            this.groupBoxExamInfo.TabStop = false;
            this.groupBoxExamInfo.Text = "معلومات الامتحان";
            // 
            // txtQuestionText
            // 
            this.txtQuestionText.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtQuestionText.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuestionText.Location = new System.Drawing.Point(124, 148);
            this.txtQuestionText.Multiline = true;
            this.txtQuestionText.Name = "txtQuestionText";
            this.txtQuestionText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtQuestionText.Size = new System.Drawing.Size(800, 60);
            this.txtQuestionText.TabIndex = 11;
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(969, 151);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(81, 17);
            this.label10.TabIndex = 10;
            this.label10.Text = "نص الأسئلة:";
            // 
            // nudPassingMark
            // 
            this.nudPassingMark.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.nudPassingMark.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudPassingMark.Location = new System.Drawing.Point(424, 110);
            this.nudPassingMark.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudPassingMark.Name = "nudPassingMark";
            this.nudPassingMark.Size = new System.Drawing.Size(120, 24);
            this.nudPassingMark.TabIndex = 9;
            this.nudPassingMark.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(590, 112);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 17);
            this.label9.TabIndex = 8;
            this.label9.Text = "درجة النجاح:";
            // 
            // nudFullMark
            // 
            this.nudFullMark.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.nudFullMark.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudFullMark.Location = new System.Drawing.Point(804, 105);
            this.nudFullMark.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudFullMark.Name = "nudFullMark";
            this.nudFullMark.Size = new System.Drawing.Size(120, 24);
            this.nudFullMark.TabIndex = 7;
            this.nudFullMark.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(958, 110);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(92, 17);
            this.label8.TabIndex = 6;
            this.label8.Text = "الدرجة الكاملة:";
            // 
            // cbExamSubject
            // 
            this.cbExamSubject.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbExamSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbExamSubject.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbExamSubject.FormattingEnabled = true;
            this.cbExamSubject.Location = new System.Drawing.Point(344, 73);
            this.cbExamSubject.Name = "cbExamSubject";
            this.cbExamSubject.Size = new System.Drawing.Size(200, 24);
            this.cbExamSubject.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(624, 73);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 17);
            this.label7.TabIndex = 4;
            this.label7.Text = "المادة:";
            // 
            // lblExamID
            // 
            this.lblExamID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblExamID.AutoSize = true;
            this.lblExamID.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExamID.Location = new System.Drawing.Point(890, 40);
            this.lblExamID.Name = "lblExamID";
            this.lblExamID.Size = new System.Drawing.Size(37, 17);
            this.lblExamID.TabIndex = 3;
            this.lblExamID.Text = "جديد";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(996, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 17);
            this.label5.TabIndex = 2;
            this.label5.Text = "المعرف:";
            // 
            // txtExamTitle
            // 
            this.txtExamTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtExamTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtExamTitle.Location = new System.Drawing.Point(724, 70);
            this.txtExamTitle.Name = "txtExamTitle";
            this.txtExamTitle.Size = new System.Drawing.Size(200, 24);
            this.txtExamTitle.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(955, 73);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(95, 17);
            this.label6.TabIndex = 0;
            this.label6.Text = "عنوان الامتحان:";
            // 
            // ucExamManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControlExamManagement);
            this.Name = "ucExamManagement";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(1082, 600);
            this.Load += new System.EventHandler(this.ucExamManagement_Load);
            this.tabControlExamManagement.ResumeLayout(false);
            this.tabPageSchedules.ResumeLayout(false);
            this.groupBoxSchedulesList.ResumeLayout(false);
            this.groupBoxSchedulesList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).EndInit();
            this.panelScheduleButtons.ResumeLayout(false);
            this.groupBoxScheduleInfo.ResumeLayout(false);
            this.groupBoxScheduleInfo.PerformLayout();
            this.tabPageExams.ResumeLayout(false);
            this.groupBoxExamsList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExams)).EndInit();
            this.panelExamButtons.ResumeLayout(false);
            this.groupBoxExamInfo.ResumeLayout(false);
            this.groupBoxExamInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPassingMark)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFullMark)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlExamManagement;
        private System.Windows.Forms.TabPage tabPageSchedules;
        private System.Windows.Forms.GroupBox groupBoxSchedulesList;
        private System.Windows.Forms.DataGridView dgvSchedules;
        private System.Windows.Forms.Panel panelScheduleButtons;
        private System.Windows.Forms.Button btnDeleteSchedule;
        private System.Windows.Forms.Button btnEditSchedule;
        private System.Windows.Forms.Button btnSaveSchedule;
        private System.Windows.Forms.Button btnAddSchedule;
        private System.Windows.Forms.GroupBox groupBoxScheduleInfo;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbScheduleClass;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblScheduleID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtScheduleDescription;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabPage tabPageExams;
        private System.Windows.Forms.GroupBox groupBoxExamsList;
        private System.Windows.Forms.DataGridView dgvExams;
        private System.Windows.Forms.Panel panelExamButtons;
        private System.Windows.Forms.Button btnDeleteExam;
        private System.Windows.Forms.Button btnEditExam;
        private System.Windows.Forms.Button btnSaveExam;
        private System.Windows.Forms.Button btnAddExam;
        private System.Windows.Forms.GroupBox groupBoxExamInfo;
        private System.Windows.Forms.TextBox txtQuestionText;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown nudPassingMark;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudFullMark;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbExamSubject;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblExamID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtExamTitle;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnScheduleDetail;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox CbExamSchedules;
    }
}

