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
using System.Xml.Linq;

namespace InternshipManagement
{
    public partial class EvaluationForm : Form
    {
        string interId;
        string authorRole;
        public EvaluationForm(string id, string role)
        {
            InitializeComponent();
            interId = id;
            authorRole = role;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal gradeValue = numGrade.Value;

            string query = "INSERT INTO evaluation (internship_id, author, grade, comment, submission_date) VALUES (@iid, @auth, @g, @c, GETDATE())";
            SqlParameter[] parameters = new SqlParameter[] {
        new SqlParameter("@iid", interId),
        new SqlParameter("@auth", authorRole),
        new SqlParameter("@g", gradeValue),
        new SqlParameter("@c", txtComment.Text.Trim())
    };

            DbHelper.ExecuteNonQuery(query, parameters);

            MessageBox.Show("ارزیابی با موفقیت در جدول ارزیابی‌ها ثبت شد.");
            this.Close();
        }
        private void EvaluationForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


