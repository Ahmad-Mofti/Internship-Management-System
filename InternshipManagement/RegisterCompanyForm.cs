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
    public partial class RegisterCompanyForm : Form
    {
        public RegisterCompanyForm()
        {
            InitializeComponent();
        }

        private void RegisterCompanyForm_Load(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("لطفاً فیلدهای ستاره‌دار (شناسه و نام) را خالی نگذارید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string companyId = txtId.Text.Trim();

            string checkQuery = "SELECT COUNT(*) FROM company WHERE company_id = @id";
            SqlParameter[] checkParams = new SqlParameter[] { new SqlParameter("@id", companyId) };

            int count = Convert.ToInt32(DbHelper.ExecuteQuery(checkQuery, checkParams).Rows[0][0]);

            if (count > 0)
            {
                MessageBox.Show("این شناسه شرکت قبلاً در سیستم ثبت شده است! لطفاً شناسه دیگری وارد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string query = "INSERT INTO company (company_id, company_name, company_address, field_of_activity, email, admission_status) " +
                           "VALUES (@id, @n, @a, @f, @e, 'active')";

            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@id", companyId),
                new SqlParameter("@n", txtName.Text.Trim()),
                new SqlParameter("@a", txtAddress.Text.Trim()),
                new SqlParameter("@f", txtField.Text.Trim()),
                new SqlParameter("@e", txtEmail.Text.Trim())
            };

            DbHelper.ExecuteNonQuery(query, parameters);

            MessageBox.Show("شرکت جدید با موفقیت ثبت شد.", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}


