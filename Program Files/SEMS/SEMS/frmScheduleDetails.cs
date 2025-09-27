using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SEMS
{
    public partial class frmScheduleDetails : Form
    {
        private clsExamSchedule _schedule;

        public frmScheduleDetails(int scheduleID)
        {
            _schedule = clsExamSchedule.Find(scheduleID);
            InitializeComponent();
            LoadSubjects();
            SetInitialDate();
            dgvDetails.DefaultValuesNeeded += DgvDetails_DefaultValuesNeeded;
            dgvDetails.CurrentCellDirtyStateChanged += DgvDetails_CurrentCellDirtyStateChanged;
            dgvDetails.CellValueChanged += DgvDetails_CellValueChanged;
            dgvDetails.EditingControlShowing += DgvDetails_EditingControlShowing;
            lblInfo.Text = "√÷›  ›«’Ì· «·ÃœÊ·. ·« Ì”„Õ » ﬂ—«— «·„«œ….";
        }

        private void LoadSubjects()
        {
            DataTable subjects = clsSubject.GetList();
            var cbCol = (DataGridViewComboBoxColumn)colSubject;
            cbCol.DataSource = subjects;
            cbCol.DisplayMember = "SubjectName";
            cbCol.ValueMember = "SubjectID";

            // prepare exams column empty initially
            var cbExamCol = (DataGridViewComboBoxColumn)colExam;
            cbExamCol.DataSource = null;
            cbExamCol.DisplayMember = "ExamTitle";
            cbExamCol.ValueMember = "ExamID";
        }

        private void SetInitialDate()
        {
            dgvDetails.Rows[0].Cells["colDayOfWeek"].Value = _schedule.StartDate.DayOfWeek;
            dgvDetails.Rows[0].Cells["colExamDate"].Value = _schedule.StartDate.ToShortDateString();
        }

        private void DgvDetails_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            if (dgvDetails.Rows.Count <= 1)
                return;

            // When user starts a new row, set DayOfWeek and ExamDate automatically

            if (DateTime.TryParse(Convert.ToString(dgvDetails.Rows[dgvDetails.Rows.Count - 2].Cells["colExamDate"].Value), out DateTime examDate))
            {
                DateTime newExamDate = examDate.AddDays(1);

                e.Row.Cells["colDayOfWeek"].Value = newExamDate.DayOfWeek;
                e.Row.Cells["colExamDate"].Value = newExamDate.ToShortDateString();
            }
        }

        private void DgvDetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvDetails.IsCurrentCellDirty)
                dgvDetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void DgvDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var colName = dgvDetails.Columns[e.ColumnIndex].Name;
            if (colName == "colSubject")
            {
                // When subject changed, load exams for that subject into exam combo column for that row
                var cell = (DataGridViewComboBoxCell)dgvDetails.Rows[e.RowIndex].Cells["colSubject"];
                if (cell.Value == null)
                    return;
                int subjectID = Convert.ToInt32(cell.Value);

                // prevent duplicate subject in other rows
                for (int r = 0; r < dgvDetails.Rows.Count; r++)
                {
                    if (r == e.RowIndex) continue;
                    var otherCell = dgvDetails.Rows[r].Cells["colSubject"].Value;
                    if (otherCell != null && Convert.ToInt32(otherCell) == subjectID)
                    {
                        MessageBox.Show("«·„«œ…  „ «Œ Ì«—Â« „”»ﬁ« ›Ì ’› ¬Œ—. ·« Ì”„Õ » ﬂ—«— «·„«œ….", " Õ–Ì—", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dgvDetails.Rows[e.RowIndex].Cells["colSubject"].Value = null;
                        return;
                    }
                }

                // load exams for subject
                List<clsExam> exams = clsExam.GetExams().Where(x => x.Subject != null && x.Subject.SubjectID == subjectID).ToList();
                var examCell = (DataGridViewComboBoxCell)dgvDetails.Rows[e.RowIndex].Cells["colExam"];
                examCell.DataSource = exams.Select(x => new { x.ExamID, x.ExamTitle }).ToList();
                examCell.DisplayMember = "ExamTitle";
                examCell.ValueMember = "ExamID";

                // set default exam if exists
                if (exams.Count == 1)
                {
                    examCell.Value = exams[0].ExamID;
                }
            }
        }

        private void DgvDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            // Allow typing times in start/end columns; validation can be added later
        }

        private void BtnAddRow_Click(object sender, EventArgs e)
        {
            dgvDetails.Rows.Add();
            int newIndex = dgvDetails.Rows.Count - 1;
            dgvDetails.CurrentCell = dgvDetails.Rows[newIndex].Cells[1]; // focus Subject cell
            dgvDetails.BeginEdit(true);
        }

        private void BtnRemoveRow_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow != null && !dgvDetails.CurrentRow.IsNewRow)
            {
                dgvDetails.Rows.Remove(dgvDetails.CurrentRow);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validate and persist rows
            List<clsScheduleDetail> details = new List<clsScheduleDetail>();

            foreach (DataGridViewRow row in dgvDetails.Rows)
            {
                if (row.IsNewRow) continue;

                object subjObj = row.Cells["colSubject"].Value;
                object examObj = row.Cells["colExam"].Value;
                object dateObj = row.Cells["colExamDate"].Value;
                object startObj = row.Cells["colStartTime"].Value;
                object endObj = row.Cells["colEndTime"].Value;
                
                if (subjObj == null) continue; // skip incomplete rows

                int subjectID = Convert.ToInt32(subjObj);
                int examID = Convert.ToInt32(examObj);
                DateTime examDate = DateTime.TryParse(Convert.ToString(dateObj), out DateTime dt) ? dt.Date : DateTime.Now.Date;
                TimeSpan start = TimeSpan.TryParse(Convert.ToString(startObj), out TimeSpan st) ? st : TimeSpan.Zero;
                TimeSpan end = TimeSpan.TryParse(Convert.ToString(endObj), out TimeSpan et) ? et : TimeSpan.Zero;

                clsScheduleDetail sd = clsScheduleDetail.AddNewScheduleDetail();
                sd.Schedule = _schedule;
                sd.Subject = clsSubject.Find(subjectID);
                sd.Exam = clsExam.Find(examID);
                sd.ExamDate = examDate;
                sd.StartTime = start;
                sd.EndTime = end;
                sd.DayOfWeek = examDate.DayOfWeek;

                if (!sd.Save())
                {
                    MessageBox.Show("›‘· ›Ì Õ›Ÿ ’› „‰  ›«’Ì· «·ÃœÊ·.", "Œÿ√", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                details.Add(sd);
            }

            MessageBox.Show(" „ Õ›Ÿ  ›«’Ì· «·ÃœÊ· »‰Ã«Õ.", "‰ÃÕ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            
        }

        private void dgvDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            
        }

        private void btnCancelDay_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow == null)
                return;

            if (dgvDetails.CurrentRow.Index == 0)
                return;

            for (int i = dgvDetails.CurrentRow.Index; i < dgvDetails.Rows.Count; i++)
            {
                if (DateTime.TryParse(Convert.ToString(dgvDetails.Rows[i].Cells["colExamDate"].Value), out DateTime examDate))
                {
                    DateTime newExamDate = examDate.AddDays(1);

                    dgvDetails.Rows[i].Cells["colDayOfWeek"].Value = newExamDate.DayOfWeek;
                    dgvDetails.Rows[i].Cells["colExamDate"].Value = newExamDate.ToShortDateString();
                }
            }
        }

        private void dgvDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
        }
    }
}
