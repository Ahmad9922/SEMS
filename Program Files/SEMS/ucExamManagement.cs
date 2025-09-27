using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SEMS
{
    public partial class ucExamManagement : UserControl
    {
        private clsExamSchedule _currentSchedule;
        private clsExam _currentExam;
        private DataTable _schedulesData;
        private DataTable _examsData;

        public ucExamManagement()
        {
            InitializeComponent();
        }

        private void ucExamManagement_Load(object sender, EventArgs e)
        {
            _LoadSchedulesData();
            _LoadExamsData();
            _LoadClasses();
            _LoadSubjects();
            _ResetScheduleForm();
            _ResetExamForm();
        }

        #region Exam Schedules Management

        private void _LoadSchedulesData()
        {
            _schedulesData = clsExamSchedule.GetList();
            dgvSchedules.DataSource = _schedulesData;
            _FormatSchedulesGrid();
        }

        private void _FormatSchedulesGrid()
        {
            if (dgvSchedules.Columns.Count > 0)
            {
                dgvSchedules.Columns["ScheduleID"].HeaderText = "المعرف";
                dgvSchedules.Columns["ClassID"].HeaderText = "الصف";
                dgvSchedules.Columns["ScheduleDescription"].HeaderText = "وصف الجدول";
                dgvSchedules.Columns["StartDate"].HeaderText = "تاريخ البداية";
            }
        }

        private void _LoadClasses()
        {
            DataTable classesData = clsClass.GetList();
            cbScheduleClass.DataSource = classesData;
            cbScheduleClass.DisplayMember = "ClassName";
            cbScheduleClass.ValueMember = "ClassID";
        }

        private void _ResetScheduleForm()
        {
            _currentSchedule = null;
            txtScheduleDescription.Clear();
            dtpStartDate.Value = DateTime.Now;
            cbScheduleClass.SelectedIndex = -1;
            btnSaveSchedule.Text = "إضافة";
            lblScheduleID.Text = "جديد";
        }

        private void btnAddSchedule_Click(object sender, EventArgs e)
        {
            _ResetScheduleForm();
        }

        private void btnSaveSchedule_Click(object sender, EventArgs e)
        {
            if (!_ValidateScheduleInput())
                return;

            if (_currentSchedule == null)
            {
                _currentSchedule = clsExamSchedule.AddNewExamSchedule();
            }

            _currentSchedule.ScheduleDescription = txtScheduleDescription.Text.Trim();
            _currentSchedule.StartDate = dtpStartDate.Value;
            _currentSchedule.Class = clsClass.Find((int)cbScheduleClass.SelectedValue);

            if (_currentSchedule.Save())
            {
                MessageBox.Show("تم حفظ جدول الامتحان بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _LoadSchedulesData();
                _ResetScheduleForm();
            }
            else
            {
                MessageBox.Show("فشل في حفظ جدول الامتحان", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool _ValidateScheduleInput()
        {
            if (string.IsNullOrWhiteSpace(txtScheduleDescription.Text))
            {
                MessageBox.Show("يرجى إدخال وصف الجدول", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtScheduleDescription.Focus();
                return false;
            }

            if (cbScheduleClass.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار الصف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbScheduleClass.Focus();
                return false;
            }

            return true;
        }

        private void btnEditSchedule_Click(object sender, EventArgs e)
        {
            if (dgvSchedules.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار جدول للتعديل", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int scheduleID = (int)dgvSchedules.CurrentRow.Cells["ScheduleID"].Value;
            _currentSchedule = clsExamSchedule.Find(scheduleID);

            if (_currentSchedule != null)
            {
                lblScheduleID.Text = _currentSchedule.ScheduleID.ToString();
                txtScheduleDescription.Text = _currentSchedule.ScheduleDescription;
                dtpStartDate.Value = _currentSchedule.StartDate;
                cbScheduleClass.SelectedValue = _currentSchedule.Class.ClassID;
                btnSaveSchedule.Text = "تحديث";
            }
        }

        private void btnDeleteSchedule_Click(object sender, EventArgs e)
        {
            if (dgvSchedules.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار جدول للحذف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف هذا الجدول؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int scheduleID = (int)dgvSchedules.CurrentRow.Cells["ScheduleID"].Value;
                
                if (clsExamSchedule.Delete(scheduleID))
                {
                    MessageBox.Show("تم حذف الجدول بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _LoadSchedulesData();
                    _ResetScheduleForm();
                }
                else
                {
                    MessageBox.Show("فشل في حذف الجدول", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvSchedules_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnEditSchedule_Click(sender, e);
        }

        private void btnScheduleDetail_Click(object sender, EventArgs e)
        {
            if (_currentSchedule != null)
            {
                frmScheduleDetails frmScheduleDetails = new frmScheduleDetails(_currentSchedule.ScheduleID.Value);
                frmScheduleDetails.ShowDialog();
            }
            else
            {
                MessageBox.Show("يجب اختيار جدول", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        #endregion

        #region Exams Management

        private void _LoadExamsData()
        {
            _examsData = clsExam.GetList();
            dgvExams.DataSource = _examsData;
            _FormatExamsGrid();
        }

        private void _FormatExamsGrid()
        {
            if (dgvExams.Columns.Count > 0)
            {
                dgvExams.Columns["ExamID"].HeaderText = "المعرف";
                dgvExams.Columns["SubjectID"].HeaderText = "المادة";
                dgvExams.Columns["ExamTitle"].HeaderText = "عنوان الامتحان";
                dgvExams.Columns["FullMark"].HeaderText = "الدرجة الكاملة";
                dgvExams.Columns["PassingMark"].HeaderText = "درجة النجاح";
            }
        }

        private void _LoadSubjects()
        {
            DataTable subjectsData = clsSubject.GetList();
            cbExamSubject.DataSource = subjectsData;
            cbExamSubject.DisplayMember = "SubjectName";
            cbExamSubject.ValueMember = "SubjectID";
        }

        private void _ResetExamForm()
        {
            _currentExam = null;
            txtExamTitle.Clear();
            txtQuestionText.Clear();
            nudFullMark.Value = 100;
            nudPassingMark.Value = 50;
            cbExamSubject.SelectedIndex = -1;
            btnSaveExam.Text = "إضافة";
            lblExamID.Text = "جديد";
        }

        private void btnAddExam_Click(object sender, EventArgs e)
        {
            _ResetExamForm();
        }

        private void btnSaveExam_Click(object sender, EventArgs e)
        {
            if (!_ValidateExamInput())
                return;

            if (_currentExam == null)
            {
                _currentExam = clsExam.AddNewExam();
            }

            _currentExam.ExamTitle = txtExamTitle.Text.Trim();
            _currentExam.QuestionText = txtQuestionText.Text.Trim();
            _currentExam.FullMark = nudFullMark.Value;
            _currentExam.PassingMark = nudPassingMark.Value;
            _currentExam.Subject = clsSubject.Find((int)cbExamSubject.SelectedValue);

            if (_currentExam.Save())
            {
                MessageBox.Show("تم حفظ الامتحان بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _LoadExamsData();
                _ResetExamForm();
            }
            else
            {
                MessageBox.Show("فشل في حفظ الامتحان", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool _ValidateExamInput()
        {
            if (string.IsNullOrWhiteSpace(txtExamTitle.Text))
            {
                MessageBox.Show("يرجى إدخال عنوان الامتحان", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtExamTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtQuestionText.Text))
            {
                MessageBox.Show("يرجى إدخال نص الأسئلة", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuestionText.Focus();
                return false;
            }

            if (cbExamSubject.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار المادة", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbExamSubject.Focus();
                return false;
            }

            if (nudPassingMark.Value > nudFullMark.Value)
            {
                MessageBox.Show("درجة النجاح لا يمكن أن تكون أكبر من الدرجة الكاملة", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudPassingMark.Focus();
                return false;
            }

            return true;
        }

        private void btnEditExam_Click(object sender, EventArgs e)
        {
            if (dgvExams.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار امتحان للتعديل", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int examID = (int)dgvExams.CurrentRow.Cells["ExamID"].Value;
            _currentExam = clsExam.Find(examID);

            if (_currentExam != null)
            {
                lblExamID.Text = _currentExam.ExamID.ToString();
                txtExamTitle.Text = _currentExam.ExamTitle;
                txtQuestionText.Text = _currentExam.QuestionText;
                nudFullMark.Value = _currentExam.FullMark;
                nudPassingMark.Value = _currentExam.PassingMark;
                cbExamSubject.SelectedValue = _currentExam.Subject.SubjectID;
                btnSaveExam.Text = "تحديث";
            }
        }

        private void btnDeleteExam_Click(object sender, EventArgs e)
        {
            if (dgvExams.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار امتحان للحذف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف هذا الامتحان؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int examID = (int)dgvExams.CurrentRow.Cells["ExamID"].Value;
                
                if (clsExam.Delete(examID))
                {
                    MessageBox.Show("تم حذف الامتحان بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _LoadExamsData();
                    _ResetExamForm();
                }
                else
                {
                    MessageBox.Show("فشل في حذف الامتحان", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvExams_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnEditExam_Click(sender, e);
        }

        #endregion

        private void CbExam_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

