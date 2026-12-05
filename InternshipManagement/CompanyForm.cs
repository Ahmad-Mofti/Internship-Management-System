using InternshipManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InternshipManagement
{
    public partial class CompanyForm : Form
    {
        string companyId;

        public CompanyForm(string cid)
        {
            InitializeComponent();
            companyId = cid;
        }

        private void CompanyForm_Load(object sender, EventArgs e)
        {
            dgvInternships.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvInternships.DefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular);

            dgvInternships.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);

        RefreshData();
        }

        private void RefreshData()
        {
            SqlParameter[] p1 = new SqlParameter[] { new SqlParameter("@cid", companyId) };
            DataTable dtComp = DbHelper.ExecuteQuery("SELECT admission_status FROM company WHERE company_id = @cid", p1);
            lblStatus.Text = dtComp.Rows[0]["admission_status"].ToString();

            string query = "SELECT i.internship_id, s.full_name, i.progress_status, e.grade " +
                           "FROM internship i " +
                           "JOIN student s ON i.intern_id = s.student_id " +
                           "LEFT JOIN evaluation e ON i.internship_id = e.internship_id AND e.author = 'company' " +
                           "WHERE i.company_id = @cid";
            SqlParameter[] p2 = new SqlParameter[] { new SqlParameter("@cid", companyId) };
            dgvInternships.DataSource = DbHelper.ExecuteQuery(query, p2);
        }

        


        //button evaluation
        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvInternships.CurrentRow == null) return;

            DataGridViewRow selectedRow = dgvInternships.CurrentRow;
            if (selectedRow.Cells["grade"].Value != DBNull.Value && !string.IsNullOrEmpty(selectedRow.Cells["grade"].Value.ToString()))
            {
                MessageBox.Show("خطا: ارزیابی این کارآموزی قبلاً توسط شما ثبت شده است", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string internshipId = selectedRow.Cells["internship_id"].Value.ToString();
            EvaluationForm frm = new EvaluationForm(internshipId, "company");
            frm.ShowDialog();
            RefreshData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string currentStatus = lblStatus.Text.Trim().ToLower();

            string newStatus = "active";
            if (currentStatus == "active")
            {
                newStatus = "inactive";
            }

            string query = "UPDATE company SET admission_status = @ns WHERE company_id = @cid";
            SqlParameter[] parameters = new SqlParameter[] {
        new SqlParameter("@ns", newStatus),
        new SqlParameter("@cid", companyId)
    };

            DbHelper.ExecuteNonQuery(query, parameters);

            RefreshData();
        }
    }
}



