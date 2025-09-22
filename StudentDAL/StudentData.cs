using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace StudentDAL
{
    public class StudentDAL
    {
        string connString = "data source=PRAKASHLAPTOP\\SQLEXPRESS;initial catalog=Student3tierDB;Integrated Security=True;Trusted_Connection=True";

        public int InsertStudentData(int rno, string name, string branch)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    //inserting record into table (sql server)
                    con.Open();
                    string query = "insert into student(rno,sname,branch)values" +
                        "(@rno,@sname,@branch)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@rno", rno);
                    cmd.Parameters.AddWithValue("@sname", name);
                    cmd.Parameters.AddWithValue("@branch", branch);
                    int count = cmd.ExecuteNonQuery();
                    return count;
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                catch (Exception ex2)
                {
                    throw ex2;
                }
            }
        }

        public DataTable ShowAllStudents()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    //returning all records from student table (sql server)
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("select * from student", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt; //returning student table
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
                catch(Exception ex2)
                {
                    throw ex2;
                }
            }
            }
    }


    
}
