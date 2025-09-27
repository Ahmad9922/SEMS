namespace SEMS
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
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPageExamManagement = new System.Windows.Forms.TabPage();
            this.ucExamManagement = new SEMS.ucExamManagement();
            this.tabPageStudents = new System.Windows.Forms.TabPage();
            this.ucStudents = new SEMS.ucStudents();
            this.tabPageSupervisors = new System.Windows.Forms.TabPage();
            this.ucSupervisors = new SEMS.ucSupervisors();
            this.tabPageSubjects = new System.Windows.Forms.TabPage();
            this.ucSubjects = new SEMS.ucSubjects();
            this.tabPageCommitteesClasses = new System.Windows.Forms.TabPage();
            this.ucCommitteesClasses = new SEMS.ucCommitteesClasses();
            this.tabControlMain.SuspendLayout();
            this.tabPageExamManagement.SuspendLayout();
            this.tabPageStudents.SuspendLayout();
            this.tabPageSupervisors.SuspendLayout();
            this.tabPageSubjects.SuspendLayout();
            this.tabPageCommitteesClasses.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabPageExamManagement);
            this.tabControlMain.Controls.Add(this.tabPageStudents);
            this.tabControlMain.Controls.Add(this.tabPageSupervisors);
            this.tabControlMain.Controls.Add(this.tabPageSubjects);
            this.tabControlMain.Controls.Add(this.tabPageCommitteesClasses);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControlMain.Location = new System.Drawing.Point(0, 0);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.Padding = new System.Drawing.Point(20, 10);
            this.tabControlMain.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tabControlMain.RightToLeftLayout = true;
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1200, 700);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabPageExamManagement
            // 
            this.tabPageExamManagement.Controls.Add(this.ucExamManagement);
            this.tabPageExamManagement.Location = new System.Drawing.Point(4, 42);
            this.tabPageExamManagement.Name = "tabPageExamManagement";
            this.tabPageExamManagement.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageExamManagement.Size = new System.Drawing.Size(1192, 654);
            this.tabPageExamManagement.TabIndex = 0;
            this.tabPageExamManagement.Text = "إدارة الامتحانات";
            this.tabPageExamManagement.UseVisualStyleBackColor = true;
            // 
            // ucExamManagement
            // 
            this.ucExamManagement.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucExamManagement.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucExamManagement.Location = new System.Drawing.Point(3, 3);
            this.ucExamManagement.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucExamManagement.Name = "ucExamManagement";
            this.ucExamManagement.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ucExamManagement.Size = new System.Drawing.Size(1186, 648);
            this.ucExamManagement.TabIndex = 0;
            // 
            // tabPageStudents
            // 
            this.tabPageStudents.Controls.Add(this.ucStudents);
            this.tabPageStudents.Location = new System.Drawing.Point(4, 42);
            this.tabPageStudents.Name = "tabPageStudents";
            this.tabPageStudents.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageStudents.Size = new System.Drawing.Size(1192, 654);
            this.tabPageStudents.TabIndex = 1;
            this.tabPageStudents.Text = "الطلاب";
            this.tabPageStudents.UseVisualStyleBackColor = true;
            // 
            // ucStudents
            // 
            this.ucStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucStudents.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucStudents.Location = new System.Drawing.Point(3, 3);
            this.ucStudents.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucStudents.Name = "ucStudents";
            this.ucStudents.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ucStudents.Size = new System.Drawing.Size(1186, 648);
            this.ucStudents.TabIndex = 0;
            // 
            // tabPageSupervisors
            // 
            this.tabPageSupervisors.Controls.Add(this.ucSupervisors);
            this.tabPageSupervisors.Location = new System.Drawing.Point(4, 42);
            this.tabPageSupervisors.Name = "tabPageSupervisors";
            this.tabPageSupervisors.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSupervisors.Size = new System.Drawing.Size(1192, 654);
            this.tabPageSupervisors.TabIndex = 2;
            this.tabPageSupervisors.Text = "المراقبين";
            this.tabPageSupervisors.UseVisualStyleBackColor = true;
            // 
            // ucSupervisors
            // 
            this.ucSupervisors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucSupervisors.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucSupervisors.Location = new System.Drawing.Point(3, 3);
            this.ucSupervisors.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucSupervisors.Name = "ucSupervisors";
            this.ucSupervisors.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ucSupervisors.Size = new System.Drawing.Size(1186, 648);
            this.ucSupervisors.TabIndex = 0;
            // 
            // tabPageSubjects
            // 
            this.tabPageSubjects.Controls.Add(this.ucSubjects);
            this.tabPageSubjects.Location = new System.Drawing.Point(4, 42);
            this.tabPageSubjects.Name = "tabPageSubjects";
            this.tabPageSubjects.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageSubjects.Size = new System.Drawing.Size(1192, 654);
            this.tabPageSubjects.TabIndex = 3;
            this.tabPageSubjects.Text = "المواد";
            this.tabPageSubjects.UseVisualStyleBackColor = true;
            // 
            // ucSubjects
            // 
            this.ucSubjects.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucSubjects.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucSubjects.Location = new System.Drawing.Point(3, 3);
            this.ucSubjects.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucSubjects.Name = "ucSubjects";
            this.ucSubjects.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ucSubjects.Size = new System.Drawing.Size(1186, 648);
            this.ucSubjects.TabIndex = 0;
            // 
            // tabPageCommitteesClasses
            // 
            this.tabPageCommitteesClasses.Controls.Add(this.ucCommitteesClasses);
            this.tabPageCommitteesClasses.Location = new System.Drawing.Point(4, 42);
            this.tabPageCommitteesClasses.Name = "tabPageCommitteesClasses";
            this.tabPageCommitteesClasses.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageCommitteesClasses.Size = new System.Drawing.Size(1192, 654);
            this.tabPageCommitteesClasses.TabIndex = 4;
            this.tabPageCommitteesClasses.Text = "اللجان والصفوف";
            this.tabPageCommitteesClasses.UseVisualStyleBackColor = true;
            // 
            // ucCommitteesClasses
            // 
            this.ucCommitteesClasses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucCommitteesClasses.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ucCommitteesClasses.Location = new System.Drawing.Point(3, 3);
            this.ucCommitteesClasses.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ucCommitteesClasses.Name = "ucCommitteesClasses";
            this.ucCommitteesClasses.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ucCommitteesClasses.Size = new System.Drawing.Size(1186, 648);
            this.ucCommitteesClasses.TabIndex = 0;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.tabControlMain);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frmMain";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نظام إدارة الامتحانات";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.tabControlMain.ResumeLayout(false);
            this.tabPageExamManagement.ResumeLayout(false);
            this.tabPageStudents.ResumeLayout(false);
            this.tabPageSupervisors.ResumeLayout(false);
            this.tabPageSubjects.ResumeLayout(false);
            this.tabPageCommitteesClasses.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPageExamManagement;
        private System.Windows.Forms.TabPage tabPageStudents;
        private System.Windows.Forms.TabPage tabPageSupervisors;
        private System.Windows.Forms.TabPage tabPageSubjects;
        private System.Windows.Forms.TabPage tabPageCommitteesClasses;
        private ucExamManagement ucExamManagement;
        private ucStudents ucStudents;
        private ucSupervisors ucSupervisors;
        private ucSubjects ucSubjects;
        private ucCommitteesClasses ucCommitteesClasses;
    }
}

