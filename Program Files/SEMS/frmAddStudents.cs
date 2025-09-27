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
    public partial class frmAddStudents : Form
    {
        DataTable StudentsTable = new DataTable();

        public frmAddStudents()
        {
            InitializeComponent();
        }

        public frmAddStudents(DataTable Students)
        {
            InitializeComponent();
            this.StudentsTable = Students;
        }

        private void _LoadStudentsData()
        {
            dgvStudents.DataSource = StudentsTable;
        }

        private void frmAddStudents_Load(object sender, EventArgs e)
        {
            _LoadStudentsData();
        }

        private List<clsStudent> _ConvertDataTableToObjects()
        {
            List<clsStudent> Students = new List<clsStudent>();

            foreach (DataRow R in StudentsTable.Rows)
            {
                try
                {
                    clsStudent student = clsStudent.AddNewStudent();

                    student.FirstName = Convert.ToString(R["الاسم الأول"]);
                    student.LastName = Convert.ToString(R["اسم العائلة"]);
                    student.SeatNumber = Convert.ToString(R["رقم الجلوس"]);

                    string classname = Convert.ToString(R["الصف"]);
                    student.Class = clsClass.Find(classname);
                    if (student.Class == null)
                        throw new Exception($"اسم الصف {classname} غير موجود.");

                    int committeenumber = Convert.ToInt32(R["رقم اللجنة"]);
                    student.Committee = clsCommittee.FindByCommitteeNumber(committeenumber);
                    if (student.Committee == null)
                        throw new Exception($"رقم اللجنة غير موجود {committeenumber} غير موجود.");

                    student.IsActive = Convert.ToBoolean(R["نشط"]);

                    Students.Add(student);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في تحويل الطالب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return Students;
        }


        private void _SaveStudents(List<clsStudent> Students)
        {
            int successCount = 0, failCount = 0;

            foreach (var student in Students)
            {
                try
                {
                    if (student.Save())
                        successCount++;
                    else
                        failCount++;
                }
                catch (Exception ex)
                {
                    failCount++;
                    MessageBox.Show($"فشل حفظ الطالب {student.FirstName} {student.LastName}: {ex.Message}");
                }
            }

            MessageBox.Show($"تم الحفظ: {successCount} ناجح / {failCount} فاشل",
                            "نتيجة العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void btnAddStudents_Click(object sender, EventArgs e)
        {
            _SaveStudents(_ConvertDataTableToObjects());

            this.Close();
        }
    }
}
