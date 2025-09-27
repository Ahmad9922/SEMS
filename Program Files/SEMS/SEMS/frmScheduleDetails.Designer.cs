using System;
using System.Windows.Forms;

namespace SEMS
{
    partial class frmScheduleDetails
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.colDayOfWeek = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colExamDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStartTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEndTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colExam = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnCancelDay = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDetails
            // 
            this.dgvDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDetails.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dgvDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDayOfWeek,
            this.colSubject,
            this.colExamDate,
            this.colStartTime,
            this.colEndTime,
            this.colExam});
            this.dgvDetails.Location = new System.Drawing.Point(12, 36);
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.Size = new System.Drawing.Size(760, 380);
            this.dgvDetails.TabIndex = 0;
            this.dgvDetails.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvDetails_CellValidating);
            this.dgvDetails.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvDetails_RowsAdded);
            this.dgvDetails.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgvDetails_RowsRemoved);
            // 
            // colDayOfWeek
            // 
            this.colDayOfWeek.HeaderText = "ÌÊ„ «·√”»Ê⁄";
            this.colDayOfWeek.Name = "colDayOfWeek";
            this.colDayOfWeek.ReadOnly = true;
            this.colDayOfWeek.Width = 120;
            // 
            // colSubject
            // 
            this.colSubject.HeaderText = "«·„«œ…";
            this.colSubject.Name = "colSubject";
            this.colSubject.Width = 180;
            // 
            // colExamDate
            // 
            this.colExamDate.HeaderText = "«· «—ÌŒ";
            this.colExamDate.Name = "colExamDate";
            this.colExamDate.ReadOnly = true;
            this.colExamDate.Width = 120;
            // 
            // colStartTime
            // 
            this.colStartTime.HeaderText = "Êﬁ  «·»œ«Ì…";
            this.colStartTime.Name = "colStartTime";
            // 
            // colEndTime
            // 
            this.colEndTime.HeaderText = "Êﬁ  «·‰Â«Ì…";
            this.colEndTime.Name = "colEndTime";
            // 
            // colExam
            // 
            this.colExam.HeaderText = "«·«„ Õ«‰";
            this.colExam.Name = "colExam";
            this.colExam.Width = 180;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(584, 430);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Õ›Ÿ";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(680, 430);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(92, 30);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "«€·«ﬁ";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // lblInfo
            // 
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInfo.Location = new System.Drawing.Point(0, 0);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblInfo.Size = new System.Drawing.Size(784, 33);
            this.lblInfo.TabIndex = 5;
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCancelDay
            // 
            this.btnCancelDay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelDay.Location = new System.Drawing.Point(12, 430);
            this.btnCancelDay.Name = "btnCancelDay";
            this.btnCancelDay.Size = new System.Drawing.Size(90, 30);
            this.btnCancelDay.TabIndex = 6;
            this.btnCancelDay.Text = "≈·€«¡ «·ÌÊ„";
            this.btnCancelDay.UseVisualStyleBackColor = true;
            this.btnCancelDay.Click += new System.EventHandler(this.btnCancelDay_Click);
            // 
            // frmScheduleDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 472);
            this.Controls.Add(this.btnCancelDay);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dgvDetails);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.Name = "frmScheduleDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = " ›«’Ì· ÃœÊ· «·«„ Õ«‰";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDetails;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblInfo;
        private DataGridViewTextBoxColumn colDayOfWeek;
        private DataGridViewComboBoxColumn colSubject;
        private DataGridViewTextBoxColumn colExamDate;
        private DataGridViewTextBoxColumn colStartTime;
        private DataGridViewTextBoxColumn colEndTime;
        private DataGridViewComboBoxColumn colExam;
        private Button btnCancelDay;
    }
}
