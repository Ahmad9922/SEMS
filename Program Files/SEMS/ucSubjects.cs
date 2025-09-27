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
    public partial class ucSubjects : UserControl
    {
        private clsSubject _currentSubject;
        private DataTable _subjectsData;

        public ucSubjects()
        {
            InitializeComponent();
        }

        private void ucSubjects_Load(object sender, EventArgs e)
        {
            _LoadSubjectsData();
            _LoadClasses();
            _ResetForm();
        }

        private void _LoadSubjectsData()
        {
            _subjectsData = clsSubject.GetList();
            dgvSubjects.DataSource = _subjectsData;
            _FormatSubjectsGrid();
        }

        private void _FormatSubjectsGrid()
        {
            if (dgvSubjects.Columns.Count > 0)
            {
                dgvSubjects.Columns["SubjectID"].HeaderText = "المعرف";
                dgvSubjects.Columns["SubjectName"].HeaderText = "اسم المادة";
            }
        }

        private void _LoadClasses()
        {
            DataTable classesData = clsClass.GetList();
            clbClasses.DataSource = classesData;
            clbClasses.DisplayMember = "ClassName";
            clbClasses.ValueMember = "ClassID";
        }

        private void _ResetForm()
        {
            _currentSubject = null;
            txtSubjectName.Clear();
            btnSave.Text = "إضافة";
            lblSubjectID.Text = "جديد";
            
            // إلغاء تحديد جميع الصفوف
            for (int i = 0; i < clbClasses.Items.Count; i++)
            {
                clbClasses.SetItemChecked(i, false);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _ResetForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_ValidateInput())
                return;

            if (_currentSubject == null)
            {
                _currentSubject = clsSubject.AddNewSubject();
            }

            _currentSubject.SubjectName = txtSubjectName.Text.Trim();

            if (_currentSubject.Save())
            {
                // حفظ ربط المادة بالصفوف
                _SaveSubjectClasses();
                
                MessageBox.Show("تم حفظ بيانات المادة بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _LoadSubjectsData();
                _ResetForm();
            }
            else
            {
                MessageBox.Show("فشل في حفظ بيانات المادة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _SaveSubjectClasses()
        {
            if (_currentSubject == null || _currentSubject.SubjectID == null)
                return;

            // حذف الروابط القديمة أولاً
            _DeleteOldSubjectClasses();

            // إضافة الروابط الجديدة
            foreach (int index in clbClasses.CheckedIndices)
            {
                DataRowView item = (DataRowView)clbClasses.Items[index];
                int classID = (int)item["ClassID"];

                clsSubjectClass subjectClass = clsSubjectClass.AddNewSubjectClass();
                subjectClass.Subject = _currentSubject;
                subjectClass.Class = clsClass.Find(classID);
                subjectClass.Save();
            }
        }

        private void _DeleteOldSubjectClasses()
        {
            if (_currentSubject == null || _currentSubject.SubjectID == null)
                return;

            _currentSubject.DeleteSubjectClasses();
        }

        private bool _ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtSubjectName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المادة", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubjectName.Focus();
                return false;
            }

            if (clbClasses.CheckedItems.Count == 0)
            {
                MessageBox.Show("يرجى اختيار صف واحد على الأقل", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                clbClasses.Focus();
                return false;
            }

            // التحقق من عدم تكرار اسم المادة
            if (_currentSubject == null || _currentSubject.SubjectName != txtSubjectName.Text.Trim())
            {
                if (clsSubject.IsExist(txtSubjectName.Text.Trim()))
                {
                    MessageBox.Show("اسم المادة موجود مسبقاً", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSubjectName.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvSubjects.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار مادة للتعديل", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int subjectID = (int)dgvSubjects.CurrentRow.Cells["SubjectID"].Value;
            _currentSubject = clsSubject.Find(subjectID);

            if (_currentSubject != null)
            {
                lblSubjectID.Text = _currentSubject.SubjectID.ToString();
                txtSubjectName.Text = _currentSubject.SubjectName;
                btnSave.Text = "تحديث";
                
                // تحديد الصفوف المرتبطة بالمادة
                _LoadSubjectClasses();
            }
        }

        private void _LoadSubjectClasses()
        {
            if (_currentSubject == null || _currentSubject.SubjectID == null)
                return;

            // إلغاء تحديد جميع الصفوف أولاً
            for (int i = 0; i < clbClasses.Items.Count; i++)
            {
                clbClasses.SetItemChecked(i, false);
            }

            // تحديد الصفوف المرتبطة بالمادة
            List<clsSubjectClass> subjectClasses = clsSubjectClass.GetSubjectClasses()
                .Where(sc => sc.Subject.SubjectID == _currentSubject.SubjectID).ToList();

            foreach (var subjectClass in subjectClasses)
            {
                for (int i = 0; i < clbClasses.Items.Count; i++)
                {
                    DataRowView item = (DataRowView)clbClasses.Items[i];
                    if ((int)item["ClassID"] == subjectClass.Class.ClassID)
                    {
                        clbClasses.SetItemChecked(i, true);
                        break;
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSubjects.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار مادة للحذف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف هذه المادة؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int subjectID = (int)dgvSubjects.CurrentRow.Cells["SubjectID"].Value;
                
                if (clsSubject.Delete(subjectID))
                {
                    MessageBox.Show("تم حذف المادة بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _LoadSubjectsData();
                    _ResetForm();
                }
                else
                {
                    MessageBox.Show("فشل في حذف المادة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvSubjects_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnEdit_Click(sender, e);
        }
    }
}

