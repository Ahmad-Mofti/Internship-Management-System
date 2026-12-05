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
    public partial class FinalEvaluationForm : Form
    {
        string interId;
        public FinalEvaluationForm(string id)
        {
            InitializeComponent();
            interId = id;
        }

        private void FinalEvaluationForm_Load(object sender, EventArgs e)
        {
            SqlParameter[] p1 = new SqlParameter[] { new SqlParameter("@id", interId) };
            DataTable dtComp = DbHelper.ExecuteQuery("SELECT grade, comment FROM evaluation WHERE internship_id = @id AND author = 'company'", p1);

            SqlParameter[] p2 = new SqlParameter[] { new SqlParameter("@id", interId) };
            DataTable dtSup = DbHelper.ExecuteQuery("SELECT grade, comment FROM evaluation WHERE internship_id = @id AND author = 'supervisor'", p2);

            if (dtComp.Rows.Count > 0)
            {
                lblCompGrade.Text = dtComp.Rows[0]["grade"].ToString();
                lblCompComm.Text = dtComp.Rows[0]["comment"].ToString();
            }
            if (dtSup.Rows.Count > 0)
            {
                lblSupGrade.Text = dtSup.Rows[0]["grade"].ToString();
                lblSupComm.Text = dtSup.Rows[0]["comment"].ToString();
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string qEval = "INSERT INTO evaluation (internship_id, author, grade, comment, submission_date) VALUES (@iid, 'coordinator', @g, @c, GETDATE())";
            SqlParameter[] pEval = new SqlParameter[] {
        new SqlParameter("@iid", interId),
        new SqlParameter("@g", Convert.ToDecimal(txtFinalGrade.Value)),
        new SqlParameter("@c", txtFinalComment.Text.Trim())
    };
            DbHelper.ExecuteNonQuery(qEval, pEval);

            string qInter = "UPDATE internship SET progress_status = 'completed', end_date = GETDATE() WHERE internship_id = @iid";
            SqlParameter[] pInter = new SqlParameter[] {
        new SqlParameter("@iid", interId)
    };
            DbHelper.ExecuteNonQuery(qInter, pInter);

            MessageBox.Show("ارزیابی نهایی ثبت و دوره با موفقیت خاتمه یافت");
            this.Close();
        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void txtComment_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

