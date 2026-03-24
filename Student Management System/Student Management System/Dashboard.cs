using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Student_Management_System
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlCommand cmd;
        private void Dashboard_Load(object sender, EventArgs e)
        {
            display1();
            display2();
            display3();
            display4Male();
            display4Female();


        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_students_Click(object sender, EventArgs e)
        {
            Manage_student obj = new Manage_student();
            obj.ShowDialog();
        }

        private void btn_department_Click(object sender, EventArgs e)
        {
            Manage_Department obj = new Manage_Department();
            obj.ShowDialog();   
        }

        private void btn_dashboard_Click(object sender, EventArgs e)
        {
            Dashboard obj = new Dashboard();
            obj.ShowDialog();
        }

        private void btn_lectureres_Click(object sender, EventArgs e)
        {
          
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Lecturer1 obj = new Lecturer1();
            obj.ShowDialog();
        }

        public void display1()
        {
            try
            {
                con = new SqlConnection("Data Source=DESKTOP-NR8K43H;Initial Catalog=Student_Management;Integrated Security=True");
                con.Open();
                cmd = new SqlCommand("select count(student_id) as StudentCount from ManageStudent;", con);
               // cmd.Parameters.AddWithValue("StudentCount", label14.Text);
                SqlDataReader reader1 = cmd.ExecuteReader(); 
                     if (reader1.Read())
                {
                    label14.Text= reader1["StudentCount"].ToString();

                }
                reader1.Close();
                con.Close();
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }

        }
         public void display2()
        {
            try
            {
                con = new SqlConnection("Data Source=DESKTOP-NR8K43H;Initial Catalog=Student_Management;Integrated Security=True");
                con.Open();
                cmd = new SqlCommand("select count(department_id) as DID from ManageDepartment;;", con);
                SqlDataReader reader2 = cmd.ExecuteReader();
                if (reader2.Read())
                {
                    label15.Text= reader2["DID"].ToString();

                }
                reader2.Close();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }

        }
        public void display3()
        {
            try
            {
                con = new SqlConnection("Data Source=DESKTOP-NR8K43H;Initial Catalog=Student_Management;Integrated Security=True");
                con.Open();
                cmd = new SqlCommand("select count(Lecturer_id)as LID from Lecturer;;",con);
                SqlDataReader reader2 = cmd.ExecuteReader();
                if (reader2.Read())
                {
                    label20.Text= reader2["LID"].ToString();

                }
                reader2.Close();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }

        }
        public void display4Male()
        {
            try
            {
                con = new SqlConnection("Data Source=DESKTOP-NR8K43H;Initial Catalog=Student_Management;Integrated Security=True");
                con.Open();
                cmd = new SqlCommand("select count(student_gender)as Male from ManageStudent where student_gender='male';;", con);
                SqlDataReader reader2 = cmd.ExecuteReader();
                if (reader2.Read())
                {
                    label16.Text= reader2["Male"].ToString();

                }
                reader2.Close();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }

        }
        public void display4Female()
        {
            try
            {
                con = new SqlConnection("Data Source=DESKTOP-NR8K43H;Initial Catalog=Student_Management;Integrated Security=True");
                con.Open();
                cmd = new SqlCommand("select count(student_gender)as FeMale from ManageStudent where student_gender='female';;", con);
                SqlDataReader reader2 = cmd.ExecuteReader();
                if (reader2.Read())
                {
                    label17.Text= reader2["FeMale"].ToString();

                }
                reader2.Close();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }
    }
}
