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
    public partial class StudentForm : Form
    {
        string currentStudentId;

        public StudentForm(string studentId)
        {
            InitializeComponent();
            currentStudentId = studentId;
        }


        private void StudentForm_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string query = "SELECT COUNT(*) FROM internship WHERE intern_id = @sid";
            SqlParameter[] parameters = new SqlParameter[] {
        new SqlParameter("@sid", currentStudentId)
    };
            DataTable dt = DbHelper.ExecuteQuery(query, parameters);

            if (Convert.ToInt32(dt.Rows[0][0]) > 0)
            {
                MessageBox.Show("خطا: شما قبلاً یک دوره کارآموزی ثبت کرده‌اید", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                RequestInternshipForm frm = new RequestInternshipForm(currentStudentId);
                frm.ShowDialog();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = "SELECT i.progress_status, c.company_name FROM internship i JOIN company c ON i.company_id = c.company_id WHERE i.intern_id = @sid";
            SqlParameter[] parameters = new SqlParameter[] {
        new SqlParameter("@sid", currentStudentId)
    };
            DataTable dt = DbHelper.ExecuteQuery(query, parameters);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("شما دوره کارآموزی ندارید", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show(" در شرکت " + dt.Rows[0]["company_name"].ToString()+ " " + dt.Rows[0]["progress_status"].ToString() + " :وضعیت کارآموزی شما");
            }
        }
    }
}


