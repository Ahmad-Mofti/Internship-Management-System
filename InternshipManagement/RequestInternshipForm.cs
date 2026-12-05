using InternshipManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InternshipManagement
{
    public partial class RequestInternshipForm : Form
    {
        string studentId;
        public RequestInternshipForm(string sid)
        {
            InitializeComponent();
            studentId = sid;
        }

        private void RequestInternshipForm_Load(object sender, EventArgs e)
        {
            dgvCompanies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvCompanies.DefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular);

            dgvCompanies.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);

            dgvCompanies.DataSource = DbHelper.ExecuteQuery("SELECT company_id, company_name, field_of_activity FROM company WHERE admission_status = 'active'");
        }


        private void btnSubmitRequest_Click(object sender, EventArgs e)
        {
            if (dgvCompanies.CurrentRow == null)
            {
                MessageBox.Show("لطفاً ابتدا یک شرکت را از جدول انتخاب کنید");
                return;
            }

            string selectedCompanyId = dgvCompanies.CurrentRow.Cells["company_id"].Value.ToString();

            string newInternshipId = "INT_" + studentId.Substring(0, Math.Min(15, studentId.Length));

            string insQuery = "INSERT INTO internship (internship_id, intern_id, company_id, join_date, progress_status) VALUES (@iid, @sid, @cid, GETDATE(), 'active')";
            SqlParameter[] parameters = new SqlParameter[] {
        new SqlParameter("@iid", newInternshipId),
        new SqlParameter("@sid", studentId),
        new SqlParameter("@cid", selectedCompanyId)
    };

            DbHelper.ExecuteNonQuery(insQuery, parameters);

            MessageBox.Show("درخواست شما با موفقیت ثبت شد");
            this.Close();
        }
    }
}


