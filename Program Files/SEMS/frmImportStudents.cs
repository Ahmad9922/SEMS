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
using System.Xml.Linq;

namespace SEMS
{
    public partial class frmImportStudent : Form
    {
        private DataTable _data;

        public frmImportStudent()
        {
            InitializeComponent();
        }

        private void BtnChooseFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Excel Files|*.xlsx;*.xls;*.csv|All Files|*.*";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Attempt to use helper that existing code calls
                        _data = clsFileExplorer.ImportExelToDataTable(dlg.FileName);
                        LoadDataTable(_data);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("فشل في قراءة ملف الاكسل: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadDataTable(DataTable dt)
        {
            if (dt == null)
                return;

            string[] requiredArabic = new[] { "رقم الجلوس", "الاسم الأول", "اسم العائلة", "معرف الفصل", "معرف اللجنة", "نشط" };
            string[] requiredEnglish = new[] { "SeatNumber", "FirstName", "LastName", "ClassID", "CommitteeID", "IsActive" };

            List<string> missing = new List<string>();

            // check if columns match either Arabic set or English set
            bool hasArabic = requiredArabic.All(c => dt.Columns.Contains(c));
            bool hasEnglish = requiredEnglish.All(c => dt.Columns.Contains(c));

            if (!hasArabic && !hasEnglish)
            {
                // build list of missing columns (prefer Arabic names in message)
                foreach (var c in requiredArabic)
                {
                    if (!dt.Columns.Contains(c))
                        missing.Add(c);
                }

                // if none of Arabic present, try English names for message
                if (missing.Count == requiredArabic.Length)
                {
                    missing.Clear();
                    foreach (var c in requiredEnglish)
                        if (!dt.Columns.Contains(c))
                            missing.Add(c);
                }

                MessageBox.Show("ملف الاكسل لا يحتوي على الحقول المطلوبة: " + string.Join(", ", missing), "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dgvPreview.DataSource = null;
                btnImport.Enabled = false;
                lblStatus.Text = "الملف غير صالح";
                return;
            }

            // Keep the table and enable import
            dgvPreview.DataSource = dt;
            btnImport.Enabled = true;
            lblStatus.Text = "جاهز للاستيراد";
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            if (_data == null)
            {
                MessageBox.Show("لا توجد بيانات للاستيراد", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int success = 0, fail = 0;
            List<string> errors = new List<string>();

            foreach (DataRow r in _data.Rows)
            {
                try
                {
                    clsStudent student = clsStudent.AddNewStudent();

                    // support both Arabic and English column names
                    object seatObj = GetColumnValue(r, "رقم الجلوس", "SeatNumber");
                    object firstObj = GetColumnValue(r, "الاسم الأول", "FirstName");
                    object lastObj = GetColumnValue(r, "اسم العائلة", "LastName");
                    object classObj = GetColumnValue(r, "معرف الفصل", "ClassID");
                    object committeeObj = GetColumnValue(r, "معرف اللجنة", "CommitteeID");
                    object activeObj = GetColumnValue(r, "نشط", "IsActive");

                    student.SeatNumber = Convert.ToString(seatObj);
                    student.FirstName = Convert.ToString(firstObj);
                    student.LastName = Convert.ToString(lastObj);

                    int classID = Convert.ToInt32(classObj);
                    student.Class = clsClass.Find(classID);
                    if (student.Class == null)
                        throw new Exception($"معرف الفصل غير موجود: {classID}");

                    int committeeID = Convert.ToInt32(committeeObj);
                    student.Committee = clsCommittee.Find(committeeID);
                    if (student.Committee == null)
                        throw new Exception($"معرف اللجنة غير موجود: {committeeID}");

                    student.IsActive = Convert.ToBoolean(activeObj);

                    if (student.Save())
                        success++;
                    else
                        fail++;
                }
                catch (Exception ex)
                {
                    fail++;
                    errors.Add(ex.Message);
                }
            }

            string msg = $"تم الاستيراد: {success} ناجح / {fail} فاشل";
            if (errors.Count > 0)
                msg += "\n\nأمثلة لأخطاء: " + string.Join("; ", errors.Take(10));

            MessageBox.Show(msg, "نتيجة الاستيراد", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }

        private object GetColumnValue(DataRow r, string arabicName, string englishName)
        {
            if (r.Table.Columns.Contains(arabicName))
                return r[arabicName];
            if (r.Table.Columns.Contains(englishName))
                return r[englishName];
            return null;
        }
    }
}
