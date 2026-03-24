using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Student_Management_System
{
    public partial class Manage_student : Form
    {
        public Manage_student()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;

        string student_id;
        string student_name;
        string student_gender;
        int Student_phone;
        string Student_address;
        string student_department;

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Manage_Department obj = new Manage_Department();
            obj.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Manage_student_Load(object sender, EventArgs e)
        {
            con = new SqlConnection("Data Source=DESKTOP-NR8K43H;Initial Catalog=Student_Management;Integrated Security=True");
            manageStudent();





        }

        private void btn_Department_Click(object sender, EventArgs e)
        {
            //////
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Dashboard obj = new Dashboard();
            obj.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
          
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (txt_id.Text.Length == 0)
            {
                MessageBox.Show("Value can't be null  ");
            }
            else  if (string.IsNullOrEmpty(txt_name.Text))
            {
                MessageBox.Show("Value can't be null ");
            }
            else if (txt_name.Text.Length == 0)
            {
                MessageBox.Show("Value can't be null ");
            }
            else if (string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("value can't be null");
            }
            else if (comboBox1.Text.Length == 0)
            {
                MessageBox.Show("value can't be null ");

            }
            else if (string.IsNullOrEmpty(txt_phone.Text))
            {
                MessageBox.Show("value can't be null");
            }
         /*   else if (txt_phone.Text.Length == 10)
            {
                MessageBox.Show("value can't be null g ");

            }*/
            else if (string.IsNullOrEmpty(txt_address.Text))
            {
                MessageBox.Show("value can't be null ");
            }
            else if (txt_address.Text.Length == 0)
            {
                MessageBox.Show("value can't be null ");

            }
            else if (string.IsNullOrEmpty(comboBox2.Text))
            {
                MessageBox.Show("value can't be null");
            }
            else if (comboBox2.Text.Length == 0)
            {

                MessageBox.Show("value can't be null");
            }
            {
                try
                {
                    con.Close();
                    con.Open();
                    cmd = new SqlCommand("insert into ManageStudent values('"+ txt_id.Text+"', '"+txt_name.Text+"','"+comboBox1.Text+"','"+Convert.ToInt32(txt_phone.Text)+"', '"+txt_address.Text+"','"+comboBox2.Text+"')", con);
                    cmd.ExecuteNonQuery();
                    con.Close();
                    /*  con.Open();
                      da = new SqlDataAdapter("select * from ManageStudent", con);
                      DataTable dt = new DataTable();
                      da.Fill(dt);
                      con.Close();
                      dataGridView1.DataSource = dt;*/
                    manageStudent();






                }
                catch (Exception ex)
                {

                    MessageBox.Show("Pleaase check again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                  //  MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_id.Text))
            {
                MessageBox.Show("value can't be null ");
            }
            else if (txt_id.Text.Length == 0)
            {
                MessageBox.Show("value can't be null ");
            }
            else if (string.IsNullOrEmpty(txt_name.Text))
            {
                MessageBox.Show("value can't be null ");
            }
            else if (txt_name.Text.Length == 0)
            {
                MessageBox.Show("value can't be null ");
            }
            else if (string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("value can't be null ");
            }
            else if (comboBox1.Text.Length == 0)
            {
                MessageBox.Show("value can't be null ");
            }
            else if (string.IsNullOrEmpty(txt_phone.Text))
            {
                MessageBox.Show("value can't be null ");
            }
         /*     else if (txt_phone.Text.Length == 10)
            {
                MessageBox.Show("Successfully Updated");
            }*/
            else if (string.IsNullOrEmpty(txt_address.Text))
            {
                MessageBox.Show("value can't be null");
            }
            else if (txt_address.Text.Length == 0)
            {
                MessageBox.Show("value can't be null ");
            }
            else if (string.IsNullOrEmpty(comboBox2.Text))
            {
                MessageBox.Show("value can't be null ");
            }
            else if (comboBox2.Text.Length == 0)
            {
                MessageBox.Show("value can't be null");
            }
            try
            {
                cmd = new SqlCommand("update ManageStudent set student_department= '"+comboBox2.Text+"', student_name='"+txt_name.Text+"', student_gender='"+comboBox1.Text+"', Student_phone='"+txt_phone.Text+"', Student_address='"+txt_address.Text+"' where student_id='"+txt_id.Text+"'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                manageStudent();

            }  catch(Exception ex)
            {
                MessageBox.Show("Pleaase check again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_id.Text))
            {
                MessageBox.Show("value can't be null");
            }
            else if (txt_id.Text.Length == 0)
            {
                MessageBox.Show("value can't be null");
            }
            else if (string.IsNullOrEmpty(txt_name.Text))
            {
               // MessageBox.Show("value can't be null");
            }
            else if (txt_name.Text.Length == 0)
            {
               // MessageBox.Show("value can't be null");
            }
            else if (string.IsNullOrEmpty(comboBox1.Text))
            {
               // MessageBox.Show("value can't be null");
            }
            else if (comboBox1.Text.Length == 0)
            {
               // MessageBox.Show("value can't be null");
            }
            else if (string.IsNullOrEmpty(txt_phone.Text))
            {
               // MessageBox.Show("value can't be null");
            }
         /*     else if (txt_phone.Text.Length == 10)
            {
                MessageBox.Show("value can't be null");
            }*/
            else if (string.IsNullOrEmpty(txt_address.Text))
            {
               // MessageBox.Show("value can't be null");
            }
            else if (txt_address.Text.Length == 0)
            {
               // MessageBox.Show("value can't be null");
            }
            else if (string.IsNullOrEmpty(comboBox2.Text))
            {
               // MessageBox.Show("value can't be null");
            }
            else if (comboBox2.Text.Length == 0)
            {
               // MessageBox.Show("value can't be null");
            }
            try
            {
                con.Open();
                cmd = new SqlCommand("delete from ManageStudent where student_id= '" + txt_id.Text + "'", con);
                cmd.ExecuteNonQuery();
                con.Close();
                manageStudent();



            }   catch(Exception ex)
            {
                MessageBox.Show("Pleaase check again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }






        }
        public void manageStudent()
        {
            con.Open();
            da = new SqlDataAdapter("select * from ManageStudent", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Lecturer1 obj = new Lecturer1();
            obj.ShowDialog();
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            
            txt_id.Clear();
            txt_name.Clear();
            comboBox1.Text = string.Empty;
            txt_phone.Clear();
            txt_address.Clear();
            comboBox2.Text = string.Empty;
            MessageBox.Show("Clear!");
        }
    }
}
