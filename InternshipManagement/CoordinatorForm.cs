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
using System.Xml.Linq;

namespace InternshipManagement
{
    public partial class CoordinatorForm : Form
    {
        public CoordinatorForm()
        {
            InitializeComponent();
        }

        private void CoordinatorForm_Load(object sender, EventArgs e)
        {
            dgvFinalList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvFinalList.DefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular);

            dgvFinalList.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);

            RefreshGrid();

        }

        private void RefreshGrid()
        {
            string query = "SELECT i.internship_id, s.full_name AS StudentName, c.company_name " +
                           "FROM internship i " +
                           "JOIN student s ON i.intern_id = s.student_id " +
                           "JOIN company c ON i.company_id = c.company_id " +
                           "WHERE i.internship_id IN (SELECT internship_id FROM evaluation WHERE author = 'company') " +
                           "AND i.internship_id IN (SELECT internship_id FROM evaluation WHERE author = 'supervisor') " +
                           "AND i.internship_id NOT IN (SELECT internship_id FROM evaluation WHERE author = 'coordinator')";
            dgvFinalList.DataSource = DbHelper.ExecuteQuery(query);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RegisterCompanyForm frm = new RegisterCompanyForm();
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvFinalList.CurrentRow == null) return;
            string internshipId = dgvFinalList.CurrentRow.Cells["internship_id"].Value.ToString();

            FinalEvaluationForm frm = new FinalEvaluationForm(internshipId);
            frm.ShowDialog();
            RefreshGrid();
        }

    }
}


