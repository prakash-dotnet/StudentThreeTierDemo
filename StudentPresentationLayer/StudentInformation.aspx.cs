using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentPresentationLayer
{
    public partial class StudentInformation : System.Web.UI.Page
    {
        //creating object of Business Logic layer

        StudentBLL.StudentBLL bll = new StudentBLL.StudentBLL();
        protected void Page_Load(object sender, EventArgs e)
        {
            ShowData();
            LoadBranches();
        }

        private void LoadBranches()
        {
            if (!IsPostBack)
            {
                ddlBranch.Items.Add("CSE");
                ddlBranch.Items.Add("ECE");
                ddlBranch.Items.Add("EEE");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int rno = Convert.ToInt32(txtRollNo.Text);
                string name = txtName.Text;
                string branch = ddlBranch.SelectedItem.ToString();

                //calling method from Business Logic Layer
                int result = bll.SaveData(rno, name, branch);
                ShowData();

                if (result == 1)
                {
                    lblMessage.Text = "Record Saved Successfully";
                }
                else
                    lblMessage.Text = "Record not saved!!!";
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
           
        }

        private void ShowData()
        {
            GridView1.DataSource =bll.GetAllStudents();
            GridView1.DataBind();
        }
    }
}