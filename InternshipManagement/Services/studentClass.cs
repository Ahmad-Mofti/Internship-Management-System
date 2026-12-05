using InternshipManagement.DBRepository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace InternshipManagement.Services
{
    internal class studentClass : Istudent
    {
        private string connection = "Data Source = . ; Initial Catalog = internshipDB ; Integrated Security = true";
        public bool Delete(int student_id)
        {
            string query = "delete from student where student_id = " + student_id;
            SqlConnection gate = new SqlConnection(connection);

            try
            {
                SqlCommand cmd = new SqlCommand(query, gate);
                gate.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                gate.Close();
            }
        }

        public DataTable GetByID(int student_id)
        {
            string query = "select * from student where student_id = " + student_id;
            SqlConnection gate = new SqlConnection(connection);
            SqlDataAdapter adapter = new SqlDataAdapter(query, gate);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public bool Insert(string student_id, string supervisor_id, string full_name, string national_code,
                           string birth_date, string email, string major, string lev)
        {
            string query = "insert into student" +
                           "values(@student_id, @supervisor_id, @full_name, @national_code, @birth_date, @email , @major , @lev)";


            SqlConnection gate = new SqlConnection(connection);

            try
            {
                SqlCommand cmd = new SqlCommand(query, gate);
                cmd.Parameters.AddWithValue("@student_id", student_id);
                cmd.Parameters.AddWithValue("@supervisor_id", supervisor_id);
                cmd.Parameters.AddWithValue("@full_name", full_name);
                cmd.Parameters.AddWithValue("@national_code", national_code);
                cmd.Parameters.AddWithValue("@birth_date", birth_date);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@major", major);
                cmd.Parameters.AddWithValue("@lev", lev);
                gate.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                gate.Close();
            }
        }

        public DataTable Search(string text)
        {
            string query = "select * from student " +
                           "where full_name like @text";
            SqlConnection gate = new SqlConnection(connection);
            SqlDataAdapter adapter = new SqlDataAdapter(query, gate);
            adapter.SelectCommand.Parameters.AddWithValue("@text", "%" + text + "%");
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public DataTable SelectAll()
        {
            string query = "select * from student";
            SqlConnection gate = new SqlConnection(connection);
            SqlDataAdapter adapter = new SqlDataAdapter(query, gate);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public bool Update(string student_id, string supervisor_id, string full_name, string national_code,
                           string birth_date, string email, string major, string lev)
        {
            string query = "update student " +
                           "set student_id = @student_id, supervisor_id = @supervisor_id, full_name = @full_name," +
                           "national_code = @national_code, birth_date = @birth_date, email = @email," +
                           "major = @major, lev = @lev" +
                           "where student_id = " + student_id;
            SqlConnection gate = new SqlConnection(connection);
            try
            {
                SqlCommand cmd = new SqlCommand(query, gate);
                cmd.Parameters.AddWithValue("@student_id", student_id);
                cmd.Parameters.AddWithValue("@supervisor_id", supervisor_id);
                cmd.Parameters.AddWithValue("@full_name", full_name);
                cmd.Parameters.AddWithValue("@national_code", national_code);
                cmd.Parameters.AddWithValue("@birth_date", birth_date);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@major", major);
                cmd.Parameters.AddWithValue("@lev", lev);

                gate.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                gate.Close();
            }
        }
    }
}
