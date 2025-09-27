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
    public partial class ucCommitteesClasses : UserControl
    {
        private clsCommittee _currentCommittee;
        private clsClass _currentClass;
        private DataTable _committeesData;
        private DataTable _classesData;

        public ucCommitteesClasses()
        {
            InitializeComponent();
        }

        private void ucCommitteesClasses_Load(object sender, EventArgs e)
        {
            _LoadCommitteesData();
            _LoadClassesData();
            _ResetCommitteeForm();
        }

        #region Committees Management

        private void _LoadCommitteesData()
        {
            _committeesData = clsCommittee.GetList();
            dgvCommittees.DataSource = _committeesData;
            _FormatCommitteesGrid();
        }

        private void _FormatCommitteesGrid()
        {
            if (dgvCommittees.Columns.Count > 0)
            {
                dgvCommittees.Columns["CommitteeID"].HeaderText = "المعرف";
                dgvCommittees.Columns["CommitteeNumber"].HeaderText = "رقم اللجنة";
                dgvCommittees.Columns["CommitteeName"].HeaderText = "اسم اللجنة";
            }
        }

        private void _ResetCommitteeForm()
        {
            _currentCommittee = null;
            txtCommitteeName.Clear();
            nudCommitteeNumber.Value = 1;
            btnSaveCommittee.Text = "إضافة";
            lblCommitteeID.Text = "جديد";
        }

        private void btnAddCommittee_Click(object sender, EventArgs e)
        {
            _ResetCommitteeForm();
        }

        private void btnSaveCommittee_Click(object sender, EventArgs e)
        {
            if (!_ValidateCommitteeInput())
                return;

            if (_currentCommittee == null)
            {
                _currentCommittee = clsCommittee.AddNewCommittee();
            }

            _currentCommittee.CommitteeNumber = (int)nudCommitteeNumber.Value;
            _currentCommittee.CommitteeName = txtCommitteeName.Text.Trim();

            if (_currentCommittee.Save())
            {
                MessageBox.Show("تم حفظ بيانات اللجنة بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _LoadCommitteesData();
                _ResetCommitteeForm();
            }
            else
            {
                MessageBox.Show("فشل في حفظ بيانات اللجنة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool _ValidateCommitteeInput()
        {
            if (string.IsNullOrWhiteSpace(txtCommitteeName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم اللجنة", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCommitteeName.Focus();
                return false;
            }

            // التحقق من عدم تكرار رقم اللجنة
            if (_currentCommittee == null || _currentCommittee.CommitteeNumber != (int)nudCommitteeNumber.Value)
            {
                if (clsCommittee.IsExistByCommitteeNumber((int)nudCommitteeNumber.Value))
                {
                    MessageBox.Show("رقم اللجنة موجود مسبقاً", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudCommitteeNumber.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnEditCommittee_Click(object sender, EventArgs e)
        {
            if (dgvCommittees.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار لجنة للتعديل", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int committeeID = (int)dgvCommittees.CurrentRow.Cells["CommitteeID"].Value;
            _currentCommittee = clsCommittee.Find(committeeID);

            if (_currentCommittee != null)
            {
                lblCommitteeID.Text = _currentCommittee.CommitteeID.ToString();
                nudCommitteeNumber.Value = _currentCommittee.CommitteeNumber;
                txtCommitteeName.Text = _currentCommittee.CommitteeName;
                btnSaveCommittee.Text = "تحديث";
            }
        }

        private void btnDeleteCommittee_Click(object sender, EventArgs e)
        {
            if (dgvCommittees.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار لجنة للحذف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف هذه اللجنة؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int committeeID = (int)dgvCommittees.CurrentRow.Cells["CommitteeID"].Value;
                
                if (clsCommittee.Delete(committeeID))
                {
                    MessageBox.Show("تم حذف اللجنة بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _LoadCommitteesData();
                    _ResetCommitteeForm();
                }
                else
                {
                    MessageBox.Show("فشل في حذف اللجنة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvCommittees_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnEditCommittee_Click(sender, e);
        }

        #endregion

        #region Classes Management

        private void _LoadClassesData()
        {
            _classesData = clsClass.GetList();
            dgvClasses.DataSource = _classesData;
            _FormatClassesGrid();

            _SetClassData();
        }

        private void _SetClassData()
        {
            if (dgvClasses.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار صف للتعديل", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int classID = (int)dgvClasses.CurrentRow.Cells["ClassID"].Value;
            _currentClass = clsClass.Find(classID);

            if (_currentClass != null)
            {
                lblClassID.Text = _currentClass.ClassID.ToString();
                lblClassName.Text = _currentClass.ClassName;
                cbIsActive.Checked = _currentClass.IsActive;

                cbIsActive.Text = _currentClass.IsActive ? "تعطيل" : "تفعيل";
            }
        }

        private void _FormatClassesGrid()
        {
            if (dgvClasses.Columns.Count > 0)
            {
                dgvClasses.Columns["ClassID"].HeaderText = "المعرف";
                dgvClasses.Columns["ClassName"].HeaderText = "اسم الصف";
                dgvClasses.Columns["IsActive"].HeaderText = "مفعل";
            }
        }

        private void dgvClasses_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            _SetClassData();
        }

        #endregion

        private void cbIsActive_CheckedChanged(object sender, EventArgs e)
        {
            cbIsActive.Text = cbIsActive.Checked ? "تعطيل" : "تفعيل";
        }

        private void btnSaveClass_Click(object sender, EventArgs e)
        {
            _currentClass.IsActive = cbIsActive.Checked;

            if (_currentClass.Save())
            {
                MessageBox.Show("تم حفظ بيانات الصف بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _LoadClassesData();
            }
            else
            {
                MessageBox.Show("فشل في حفظ بيانات الصف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditClass_Click(object sender, EventArgs e)
        {
            _SetClassData();
        }
    }
}

