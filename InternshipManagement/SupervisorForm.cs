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
    public partial class SupervisorForm : Form
    {
        string supervisorId;
        public SupervisorForm(string suid)
        {
            InitializeComponent();
            supervisorId = suid;
        }

        private void SupervisorForm_Load(object sender, EventArgs e)
        {
            dgvInternships.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvInternships.DefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular);

            dgvInternships.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);

            RefreshGrid();
        }

        private void RefreshGrid()
        {
            string query = "SELECT i.internship_id, s.full_name, i.progress_status, e.grade " +
                           "FROM internship i " +
                           "JOIN student s ON i.intern_id = s.student_id " +
                           "LEFT JOIN evaluation e ON i.internship_id = e.internship_id AND e.author = 'supervisor' " +
                           "WHERE s.supervisor_id = @suid";
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@suid", supervisorId) };
            dgvInternships.DataSource = DbHelper.ExecuteQuery(query, parameters);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvInternships.CurrentRow == null) return;

            DataGridViewRow selectedRow = dgvInternships.CurrentRow;
            if (selectedRow.Cells["grade"].Value != DBNull.Value && !string.IsNullOrEmpty(selectedRow.Cells["grade"].Value.ToString()))
            {
                MessageBox.Show("خطا: ارزیابی این کارآموزی قبلاً توسط شما ثبت شده است", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string internshipId = selectedRow.Cells["internship_id"].Value.ToString();
            EvaluationForm frm = new EvaluationForm(internshipId, "supervisor");
            frm.ShowDialog();
            RefreshGrid();
        }
    }
}


