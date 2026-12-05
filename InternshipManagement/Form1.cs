using InternshipManagement;
using InternshipManagement.DBRepository;
using InternshipManagement.Services;
using System;
using System.Collections;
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
    public partial class Form1 : Form
    {
        Istudent repository;
        public Form1()
        {
            InitializeComponent();
            repository = new studentClass();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        bool validation()
        {
            if (usernameBox.Text == "")
            {
                MessageBox.Show("لطفا نام کاربری را وارد کنید", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (passwordBox.Text == "")
            {
                MessageBox.Show("لطفا رمز عبور را وارد کنید", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!radioStudent.Checked && !radioSupervisor.Checked && !radioCompany.Checked && !radioCoordinator.Checked)
            {
                MessageBox.Show("لطفا نقش خود را وارد کنید", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (validation())
            {
                if (radioCoordinator.Checked)
                {
                    if (usernameBox.Text.Trim() == "admin" && passwordBox.Text.Trim() == "1234")
                    {
                        CoordinatorForm cForm = new CoordinatorForm();
                        this.Hide();
                        cForm.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("نام کاربری یا رمز عبور مدیر اشتباه است", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                string q = "SELECT user_role FROM users WHERE username = @u AND pass = @p";
                var dt = DbHelper.ExecuteQuery(q, new[] {
            new SqlParameter("@u", usernameBox.Text.Trim()),
            new SqlParameter("@p", passwordBox.Text.Trim())
        });

                if (dt.Rows.Count > 0)
                {
                    string role = dt.Rows[0]["user_role"].ToString().ToLower();
                    string userId = usernameBox.Text.Trim();

                    if (role == "student" && radioStudent.Checked)
                    { StudentForm stForm = new StudentForm(userId);
                      this.Hide();
                      stForm.ShowDialog();
                      this.Close();
                    }

                    else if (role == "company" && radioCompany.Checked)
                    { CompanyForm coForm = new CompanyForm(userId);
                      this.Hide();
                      coForm.ShowDialog();
                      this.Close();
                    }

                    else if (role == "supervisor" && radioSupervisor.Checked)
                    { SupervisorForm supForm = new SupervisorForm(userId);
                      this.Hide();
                      supForm.ShowDialog();
                      this.Close();
                    }

                    else { MessageBox.Show("نقش انتخاب شده با نقش شما در سیستم مطابقت ندارد", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
                else
                {
                    MessageBox.Show("نام کاربری یا رمز عبور اشتباه است", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }


        }
        }
    }


