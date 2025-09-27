namespace SEMS
{
    partial class ucCommitteesClasses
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBoxCommittees = new System.Windows.Forms.GroupBox();
            this.dgvCommittees = new System.Windows.Forms.DataGridView();
            this.panelCommitteeButtons = new System.Windows.Forms.Panel();
            this.btnDeleteCommittee = new System.Windows.Forms.Button();
            this.btnEditCommittee = new System.Windows.Forms.Button();
            this.btnSaveCommittee = new System.Windows.Forms.Button();
            this.btnAddCommittee = new System.Windows.Forms.Button();
            this.groupBoxCommitteeInfo = new System.Windows.Forms.GroupBox();
            this.nudCommitteeNumber = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.lblCommitteeID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCommitteeName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBoxClasses = new System.Windows.Forms.GroupBox();
            this.dgvClasses = new System.Windows.Forms.DataGridView();
            this.groupBoxClassInfo = new System.Windows.Forms.GroupBox();
            this.lblClassID = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panelClassButtons = new System.Windows.Forms.Panel();
            this.cbIsActive = new System.Windows.Forms.CheckBox();
            this.lblClassName = new System.Windows.Forms.Label();
            this.btnSaveClass = new System.Windows.Forms.Button();
            this.btnEditClass = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBoxCommittees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommittees)).BeginInit();
            this.panelCommitteeButtons.SuspendLayout();
            this.groupBoxCommitteeInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCommitteeNumber)).BeginInit();
            this.groupBoxClasses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClasses)).BeginInit();
            this.groupBoxClassInfo.SuspendLayout();
            this.panelClassButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupBoxCommittees);
            this.splitContainer1.Panel1.Controls.Add(this.panelCommitteeButtons);
            this.splitContainer1.Panel1.Controls.Add(this.groupBoxCommitteeInfo);
            this.splitContainer1.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBoxClasses);
            this.splitContainer1.Panel2.Controls.Add(this.panelClassButtons);
            this.splitContainer1.Panel2.Controls.Add(this.groupBoxClassInfo);
            this.splitContainer1.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.splitContainer1.Size = new System.Drawing.Size(1000, 600);
            this.splitContainer1.SplitterDistance = 500;
            this.splitContainer1.TabIndex = 0;
            // 
            // groupBoxCommittees
            // 
            this.groupBoxCommittees.Controls.Add(this.dgvCommittees);
            this.groupBoxCommittees.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxCommittees.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxCommittees.Location = new System.Drawing.Point(0, 200);
            this.groupBoxCommittees.Name = "groupBoxCommittees";
            this.groupBoxCommittees.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBoxCommittees.Size = new System.Drawing.Size(500, 400);
            this.groupBoxCommittees.TabIndex = 2;
            this.groupBoxCommittees.TabStop = false;
            this.groupBoxCommittees.Text = "قائمة اللجان";
            // 
            // dgvCommittees
            // 
            this.dgvCommittees.AllowUserToAddRows = false;
            this.dgvCommittees.AllowUserToDeleteRows = false;
            this.dgvCommittees.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCommittees.BackgroundColor = System.Drawing.Color.White;
            this.dgvCommittees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCommittees.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCommittees.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvCommittees.Location = new System.Drawing.Point(3, 20);
            this.dgvCommittees.MultiSelect = false;
            this.dgvCommittees.Name = "dgvCommittees";
            this.dgvCommittees.ReadOnly = true;
            this.dgvCommittees.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvCommittees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCommittees.Size = new System.Drawing.Size(494, 377);
            this.dgvCommittees.TabIndex = 0;
            this.dgvCommittees.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCommittees_CellDoubleClick);
            // 
            // panelCommitteeButtons
            // 
            this.panelCommitteeButtons.Controls.Add(this.btnDeleteCommittee);
            this.panelCommitteeButtons.Controls.Add(this.btnEditCommittee);
            this.panelCommitteeButtons.Controls.Add(this.btnSaveCommittee);
            this.panelCommitteeButtons.Controls.Add(this.btnAddCommittee);
            this.panelCommitteeButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCommitteeButtons.Location = new System.Drawing.Point(0, 140);
            this.panelCommitteeButtons.Name = "panelCommitteeButtons";
            this.panelCommitteeButtons.Size = new System.Drawing.Size(500, 60);
            this.panelCommitteeButtons.TabIndex = 1;
            // 
            // btnDeleteCommittee
            // 
            this.btnDeleteCommittee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteCommittee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnDeleteCommittee.FlatAppearance.BorderSize = 0;
            this.btnDeleteCommittee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCommittee.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteCommittee.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCommittee.Location = new System.Drawing.Point(91, 15);
            this.btnDeleteCommittee.Name = "btnDeleteCommittee";
            this.btnDeleteCommittee.Size = new System.Drawing.Size(80, 30);
            this.btnDeleteCommittee.TabIndex = 3;
            this.btnDeleteCommittee.Text = "حذف";
            this.btnDeleteCommittee.UseVisualStyleBackColor = false;
            this.btnDeleteCommittee.Click += new System.EventHandler(this.btnDeleteCommittee_Click);
            // 
            // btnEditCommittee
            // 
            this.btnEditCommittee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditCommittee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnEditCommittee.FlatAppearance.BorderSize = 0;
            this.btnEditCommittee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditCommittee.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditCommittee.ForeColor = System.Drawing.Color.White;
            this.btnEditCommittee.Location = new System.Drawing.Point(191, 15);
            this.btnEditCommittee.Name = "btnEditCommittee";
            this.btnEditCommittee.Size = new System.Drawing.Size(80, 30);
            this.btnEditCommittee.TabIndex = 2;
            this.btnEditCommittee.Text = "تعديل";
            this.btnEditCommittee.UseVisualStyleBackColor = false;
            this.btnEditCommittee.Click += new System.EventHandler(this.btnEditCommittee_Click);
            // 
            // btnSaveCommittee
            // 
            this.btnSaveCommittee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveCommittee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnSaveCommittee.FlatAppearance.BorderSize = 0;
            this.btnSaveCommittee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveCommittee.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveCommittee.ForeColor = System.Drawing.Color.White;
            this.btnSaveCommittee.Location = new System.Drawing.Point(291, 15);
            this.btnSaveCommittee.Name = "btnSaveCommittee";
            this.btnSaveCommittee.Size = new System.Drawing.Size(80, 30);
            this.btnSaveCommittee.TabIndex = 1;
            this.btnSaveCommittee.Text = "حفظ";
            this.btnSaveCommittee.UseVisualStyleBackColor = false;
            this.btnSaveCommittee.Click += new System.EventHandler(this.btnSaveCommittee_Click);
            // 
            // btnAddCommittee
            // 
            this.btnAddCommittee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddCommittee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnAddCommittee.FlatAppearance.BorderSize = 0;
            this.btnAddCommittee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCommittee.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddCommittee.ForeColor = System.Drawing.Color.White;
            this.btnAddCommittee.Location = new System.Drawing.Point(391, 15);
            this.btnAddCommittee.Name = "btnAddCommittee";
            this.btnAddCommittee.Size = new System.Drawing.Size(80, 30);
            this.btnAddCommittee.TabIndex = 0;
            this.btnAddCommittee.Text = "جديد";
            this.btnAddCommittee.UseVisualStyleBackColor = false;
            this.btnAddCommittee.Click += new System.EventHandler(this.btnAddCommittee_Click);
            // 
            // groupBoxCommitteeInfo
            // 
            this.groupBoxCommitteeInfo.Controls.Add(this.nudCommitteeNumber);
            this.groupBoxCommitteeInfo.Controls.Add(this.label4);
            this.groupBoxCommitteeInfo.Controls.Add(this.lblCommitteeID);
            this.groupBoxCommitteeInfo.Controls.Add(this.label1);
            this.groupBoxCommitteeInfo.Controls.Add(this.txtCommitteeName);
            this.groupBoxCommitteeInfo.Controls.Add(this.label2);
            this.groupBoxCommitteeInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxCommitteeInfo.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxCommitteeInfo.Location = new System.Drawing.Point(0, 0);
            this.groupBoxCommitteeInfo.Name = "groupBoxCommitteeInfo";
            this.groupBoxCommitteeInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBoxCommitteeInfo.Size = new System.Drawing.Size(500, 140);
            this.groupBoxCommitteeInfo.TabIndex = 0;
            this.groupBoxCommitteeInfo.TabStop = false;
            this.groupBoxCommitteeInfo.Text = "معلومات اللجنة";
            // 
            // nudCommitteeNumber
            // 
            this.nudCommitteeNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.nudCommitteeNumber.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudCommitteeNumber.Location = new System.Drawing.Point(240, 70);
            this.nudCommitteeNumber.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.nudCommitteeNumber.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCommitteeNumber.Name = "nudCommitteeNumber";
            this.nudCommitteeNumber.Size = new System.Drawing.Size(120, 24);
            this.nudCommitteeNumber.TabIndex = 5;
            this.nudCommitteeNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(401, 72);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 17);
            this.label4.TabIndex = 4;
            this.label4.Text = "رقم اللجنة:";
            // 
            // lblCommitteeID
            // 
            this.lblCommitteeID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCommitteeID.AutoSize = true;
            this.lblCommitteeID.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCommitteeID.Location = new System.Drawing.Point(326, 35);
            this.lblCommitteeID.Name = "lblCommitteeID";
            this.lblCommitteeID.Size = new System.Drawing.Size(37, 17);
            this.lblCommitteeID.TabIndex = 3;
            this.lblCommitteeID.Text = "جديد";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(420, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "المعرف:";
            // 
            // txtCommitteeName
            // 
            this.txtCommitteeName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCommitteeName.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCommitteeName.Location = new System.Drawing.Point(140, 105);
            this.txtCommitteeName.Name = "txtCommitteeName";
            this.txtCommitteeName.Size = new System.Drawing.Size(220, 24);
            this.txtCommitteeName.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(395, 108);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 17);
            this.label2.TabIndex = 0;
            this.label2.Text = "اسم اللجنة:";
            // 
            // groupBoxClasses
            // 
            this.groupBoxClasses.Controls.Add(this.dgvClasses);
            this.groupBoxClasses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxClasses.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxClasses.Location = new System.Drawing.Point(0, 200);
            this.groupBoxClasses.Name = "groupBoxClasses";
            this.groupBoxClasses.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBoxClasses.Size = new System.Drawing.Size(496, 400);
            this.groupBoxClasses.TabIndex = 2;
            this.groupBoxClasses.TabStop = false;
            this.groupBoxClasses.Text = "قائمة الصفوف";
            // 
            // dgvClasses
            // 
            this.dgvClasses.AllowUserToAddRows = false;
            this.dgvClasses.AllowUserToDeleteRows = false;
            this.dgvClasses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClasses.BackgroundColor = System.Drawing.Color.White;
            this.dgvClasses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClasses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClasses.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvClasses.Location = new System.Drawing.Point(3, 20);
            this.dgvClasses.MultiSelect = false;
            this.dgvClasses.Name = "dgvClasses";
            this.dgvClasses.ReadOnly = true;
            this.dgvClasses.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvClasses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClasses.Size = new System.Drawing.Size(490, 377);
            this.dgvClasses.TabIndex = 0;
            this.dgvClasses.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClasses_CellDoubleClick);
            // 
            // groupBoxClassInfo
            // 
            this.groupBoxClassInfo.Controls.Add(this.lblClassName);
            this.groupBoxClassInfo.Controls.Add(this.cbIsActive);
            this.groupBoxClassInfo.Controls.Add(this.lblClassID);
            this.groupBoxClassInfo.Controls.Add(this.label5);
            this.groupBoxClassInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxClassInfo.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxClassInfo.Location = new System.Drawing.Point(0, 0);
            this.groupBoxClassInfo.Name = "groupBoxClassInfo";
            this.groupBoxClassInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBoxClassInfo.Size = new System.Drawing.Size(496, 140);
            this.groupBoxClassInfo.TabIndex = 0;
            this.groupBoxClassInfo.TabStop = false;
            this.groupBoxClassInfo.Text = "معلومات الصف";
            // 
            // lblClassID
            // 
            this.lblClassID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblClassID.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClassID.Location = new System.Drawing.Point(166, 35);
            this.lblClassID.Name = "lblClassID";
            this.lblClassID.Size = new System.Drawing.Size(200, 32);
            this.lblClassID.TabIndex = 3;
            this.lblClassID.Text = "غير محدد";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(420, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 17);
            this.label5.TabIndex = 2;
            this.label5.Text = "المعرف:";
            // 
            // panelClassButtons
            // 
            this.panelClassButtons.Controls.Add(this.btnEditClass);
            this.panelClassButtons.Controls.Add(this.btnSaveClass);
            this.panelClassButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelClassButtons.Location = new System.Drawing.Point(0, 140);
            this.panelClassButtons.Name = "panelClassButtons";
            this.panelClassButtons.Size = new System.Drawing.Size(496, 60);
            this.panelClassButtons.TabIndex = 1;
            // 
            // cbIsActive
            // 
            this.cbIsActive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbIsActive.AutoSize = true;
            this.cbIsActive.Checked = true;
            this.cbIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbIsActive.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbIsActive.Location = new System.Drawing.Point(413, 66);
            this.cbIsActive.Name = "cbIsActive";
            this.cbIsActive.Size = new System.Drawing.Size(58, 21);
            this.cbIsActive.TabIndex = 4;
            this.cbIsActive.Text = "مفعل";
            this.cbIsActive.UseVisualStyleBackColor = true;
            this.cbIsActive.CheckedChanged += new System.EventHandler(this.cbIsActive_CheckedChanged);
            // 
            // lblClassName
            // 
            this.lblClassName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblClassName.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClassName.Location = new System.Drawing.Point(166, 67);
            this.lblClassName.Name = "lblClassName";
            this.lblClassName.Size = new System.Drawing.Size(200, 34);
            this.lblClassName.TabIndex = 5;
            this.lblClassName.Text = "المعرف:";
            // 
            // btnSaveClass
            // 
            this.btnSaveClass.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveClass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnSaveClass.FlatAppearance.BorderSize = 0;
            this.btnSaveClass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveClass.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveClass.ForeColor = System.Drawing.Color.White;
            this.btnSaveClass.Location = new System.Drawing.Point(391, 15);
            this.btnSaveClass.Name = "btnSaveClass";
            this.btnSaveClass.Size = new System.Drawing.Size(80, 30);
            this.btnSaveClass.TabIndex = 4;
            this.btnSaveClass.Text = "حفظ";
            this.btnSaveClass.UseVisualStyleBackColor = false;
            this.btnSaveClass.Click += new System.EventHandler(this.btnSaveClass_Click);
            // 
            // btnEditClass
            // 
            this.btnEditClass.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditClass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnEditClass.FlatAppearance.BorderSize = 0;
            this.btnEditClass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditClass.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditClass.ForeColor = System.Drawing.Color.White;
            this.btnEditClass.Location = new System.Drawing.Point(296, 15);
            this.btnEditClass.Name = "btnEditClass";
            this.btnEditClass.Size = new System.Drawing.Size(80, 30);
            this.btnEditClass.TabIndex = 5;
            this.btnEditClass.Text = "تعديل";
            this.btnEditClass.UseVisualStyleBackColor = false;
            this.btnEditClass.Click += new System.EventHandler(this.btnEditClass_Click);
            // 
            // ucCommitteesClasses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "ucCommitteesClasses";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(1000, 600);
            this.Load += new System.EventHandler(this.ucCommitteesClasses_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBoxCommittees.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommittees)).EndInit();
            this.panelCommitteeButtons.ResumeLayout(false);
            this.groupBoxCommitteeInfo.ResumeLayout(false);
            this.groupBoxCommitteeInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCommitteeNumber)).EndInit();
            this.groupBoxClasses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClasses)).EndInit();
            this.groupBoxClassInfo.ResumeLayout(false);
            this.groupBoxClassInfo.PerformLayout();
            this.panelClassButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBoxCommittees;
        private System.Windows.Forms.DataGridView dgvCommittees;
        private System.Windows.Forms.Panel panelCommitteeButtons;
        private System.Windows.Forms.Button btnDeleteCommittee;
        private System.Windows.Forms.Button btnEditCommittee;
        private System.Windows.Forms.Button btnSaveCommittee;
        private System.Windows.Forms.Button btnAddCommittee;
        private System.Windows.Forms.GroupBox groupBoxCommitteeInfo;
        private System.Windows.Forms.NumericUpDown nudCommitteeNumber;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblCommitteeID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCommitteeName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBoxClasses;
        private System.Windows.Forms.DataGridView dgvClasses;
        private System.Windows.Forms.GroupBox groupBoxClassInfo;
        private System.Windows.Forms.Label lblClassID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panelClassButtons;
        private System.Windows.Forms.CheckBox cbIsActive;
        private System.Windows.Forms.Label lblClassName;
        private System.Windows.Forms.Button btnSaveClass;
        private System.Windows.Forms.Button btnEditClass;
    }
}

