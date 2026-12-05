using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternshipManagement.DBRepository
{
    internal interface Istudent
    {
        bool Insert(string student_id, string supervisor_id, string full_name, string national_code,
                    string birth_date, string email, string major, string lev);
        bool Update(string student_id, string supervisor_id, string full_name, string national_code,
                    string birth_date, string email, string major, string lev);
        bool Delete(int student_id);
        DataTable SelectAll();
        DataTable GetByID(int student_id);
        DataTable Search(string text);
    }
}
