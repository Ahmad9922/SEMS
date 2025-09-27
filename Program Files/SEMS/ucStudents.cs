using Dotools;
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
    public partial class ucStudents : UserControl
    {
        private clsStudent _currentStudent;
        private DataTable _studentsData;

        public ucStudents()
        {
            InitializeComponent();
        }

        private void ucStudents_Load(object sender, EventArgs e)
        {
            _LoadStudentsData();
            _LoadCommittees();
            _LoadClasses();
            _ResetForm();
        }

        private void _LoadStudentsData()
        {
            _studentsData = clsStudent.GetList();
            dgvStudents.DataSource = _studentsData;
            _FormatStudentsGrid();
        }

        private void _FormatStudentsGrid()
        {
            if (dgvStudents.Columns.Count > 0)
            {
                dgvStudents.Columns["StudentName"].HeaderText = "اسم الطالب";
                dgvStudents.Columns["SeatNumber"].HeaderText = "رقم الجلوس";
                dgvStudents.Columns["ClassName"].HeaderText = "الصف";
                dgvStudents.Columns["CommitteeName"].HeaderText = "اللجنة";
            }
        }

        private void _LoadCommittees()
        {
            DataTable committeesData = clsCommittee.GetList();
            cbCommittee.DataSource = committeesData;
            cbCommittee.DisplayMember = "CommitteeName";
            cbCommittee.ValueMember = "CommitteeID";
        }

        private void _LoadClasses()
        {
            DataTable classesData = clsClass.GetList();
            cbClass.DataSource = classesData;
            cbClass.DisplayMember = "ClassName";
            cbClass.ValueMember = "ClassID";
        }

        private void _ResetForm()
        {
            _currentStudent = null;
            txtFirstName.Clear();
            txtLastName.Clear();
            txtSeatNumber.Clear();
            cbCommittee.SelectedIndex = -1;
            cbClass.SelectedIndex = -1;
            cbIsActive.Checked = true; // Active
            btnSave.Text = "إضافة";
            lblStudentID.Text = "جديد";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _ResetForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_ValidateInput())
                return;

            if (_currentStudent == null)
            {
                _currentStudent = clsStudent.AddNewStudent();
            }

            _currentStudent.FirstName = txtFirstName.Text.Trim();
            _currentStudent.LastName = txtLastName.Text.Trim();
            _currentStudent.SeatNumber = txtSeatNumber.Text.Trim();
            _currentStudent.Class = clsClass.Find((int)cbClass.SelectedValue);
            _currentStudent.Committee = clsCommittee.Find((int)cbCommittee.SelectedValue);
            _currentStudent.IsActive = cbIsActive.Checked;

            if (_currentStudent.Save())
            {
                MessageBox.Show("تم حفظ بيانات الطالب بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _LoadStudentsData();
                _ResetForm();
            }
            else
            {
                MessageBox.Show("فشل في حفظ بيانات الطالب", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool _ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الطالب", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSeatNumber.Text))
            {
                MessageBox.Show("يرجى إدخال رقم الجلوس", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSeatNumber.Focus();
                return false;
            }

            if (cbClass.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار الصف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbClass.Focus();
                return false;
            }

            if (cbCommittee.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار اللجنة", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbCommittee.Focus();
                return false;
            }

            // التحقق من عدم تكرار رقم الجلوس
            if (_currentStudent == null || _currentStudent.SeatNumber != txtSeatNumber.Text.Trim())
            {
                if (clsStudent.IsExist(txtSeatNumber.Text.Trim()))
                {
                    MessageBox.Show("رقم الجلوس موجود مسبقاً", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSeatNumber.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار طالب للتعديل", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string SeatNumber = (string)dgvStudents.CurrentRow.Cells["SeatNumber"].Value;
            _currentStudent = clsStudent.Find(SeatNumber);

            if (_currentStudent != null)
            {
                lblStudentID.Text = _currentStudent.StudentID.ToString();
                txtFirstName.Text = _currentStudent.FirstName;
                txtLastName.Text = _currentStudent.LastName;
                txtSeatNumber.Text = _currentStudent.SeatNumber;
                cbClass.SelectedValue = _currentStudent.Class.ClassID;
                cbCommittee.SelectedValue = _currentStudent.Committee.CommitteeID;
                cbIsActive.Checked = _currentStudent.IsActive;
                btnSave.Text = "تحديث";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار طالب للحذف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف هذا الطالب؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string SeatNumber = (string)dgvStudents.CurrentRow.Cells["SeatNumber"].Value;
                
                if (clsStudent.DeleteBySeatNumber(SeatNumber))
                {
                    MessageBox.Show("تم حذف الطالب بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _LoadStudentsData();
                    _ResetForm();
                }
                else
                {
                    MessageBox.Show("فشل في حذف الطالب", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvStudents_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnEdit_Click(sender, e);
        }

        private void btnAddStudentsFromExel_Click(object sender, EventArgs e)
        {
            //using (OpenFileDialog dlg = new OpenFileDialog())
            //{
            //    if (dlg.ShowDialog() == DialogResult.OK)
            //    {
            //        frmAddStudents frmAddStudents = new frmAddStudents(clsFileExplorer.ImportExelToDataTable(dlg.FileName));
            //        frmAddStudents.ShowDialog();
            //    }
            //}

            frmImportStudent frmImportStudents = new frmImportStudent();
            frmImportStudents.ShowDialog();

            _LoadStudentsData();
        }

        private void groupBoxStudentInfo_Enter(object sender, EventArgs e)
        {

        }
    }
}

