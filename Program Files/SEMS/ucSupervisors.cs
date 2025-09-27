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
    public partial class ucSupervisors : UserControl
    {
        private clsSupervisor _currentSupervisor;
        private DataTable _supervisorsData;

        public ucSupervisors()
        {
            InitializeComponent();
        }

        private void ucSupervisors_Load(object sender, EventArgs e)
        {
            _LoadSupervisorsData();
            _ResetForm();
        }

        private void _LoadSupervisorsData()
        {
            _supervisorsData = clsSupervisor.GetList();
            dgvSupervisors.DataSource = _supervisorsData;
            _FormatSupervisorsGrid();
        }

        private void _FormatSupervisorsGrid()
        {
            if (dgvSupervisors.Columns.Count > 0)
            {
                dgvSupervisors.Columns["SupervisorID"].HeaderText = "المعرف";
                dgvSupervisors.Columns["SupervisorName"].HeaderText = "اسم المراقب";
            }
        }

        private void _ResetForm()
        {
            _currentSupervisor = null;
            txtFirstName.Clear();
            btnSave.Text = "إضافة";
            lblSupervisorID.Text = "جديد";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _ResetForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_ValidateInput())
                return;

            if (_currentSupervisor == null)
            {
                _currentSupervisor = clsSupervisor.AddNewSupervisor();
            }

            _currentSupervisor.FirstName = txtFirstName.Text.Trim();
            _currentSupervisor.LastName = txtLastName.Text.Trim();

            if (_currentSupervisor.Save())
            {
                MessageBox.Show("تم حفظ بيانات المراقب بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _LoadSupervisorsData();
                _ResetForm();
            }
            else
            {
                MessageBox.Show("فشل في حفظ بيانات المراقب", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool _ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المراقب", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return false;
            }

            return true;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvSupervisors.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار مراقب للتعديل", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int supervisorID = (int)dgvSupervisors.CurrentRow.Cells["SupervisorID"].Value;
            _currentSupervisor = clsSupervisor.Find(supervisorID);

            if (_currentSupervisor != null)
            {
                lblSupervisorID.Text = _currentSupervisor.SupervisorID.ToString();
                txtFirstName.Text = _currentSupervisor.FirstName;
                txtLastName.Text = _currentSupervisor.LastName;
                btnSave.Text = "تحديث";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSupervisors.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار مراقب للحذف", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف هذا المراقب؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int supervisorID = (int)dgvSupervisors.CurrentRow.Cells["SupervisorID"].Value;
                
                if (clsSupervisor.Delete(supervisorID))
                {
                    MessageBox.Show("تم حذف المراقب بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _LoadSupervisorsData();
                    _ResetForm();
                }
                else
                {
                    MessageBox.Show("فشل في حذف المراقب", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvSupervisors_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnEdit_Click(sender, e);
        }
    }
}

