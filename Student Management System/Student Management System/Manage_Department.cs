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
    public partial class Manage_Department : Form
    {
        public Manage_Department()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;

        string department_id;
        string department_name;

        private void button5_Click(object sender, EventArgs e)
        {
            Manage_student obj = new Manage_student();
            obj.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Manage_Department obj = new Manage_Department();
            obj.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard obj = new Dashboard();
            obj.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
           
        }

        private void Manage_Department_Load(object sender, EventArgs e)
        {
            con = new SqlConnection("Data Source=DESKTOP-NR8K43H;Initial Catalog=Student_Management;Integrated Security=True");
            ManageDepartment();
        }public void ManageDepartment()
        {

            con.Open();
            da = new SqlDataAdapter("select * from ManageDepartment", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();
            dataGridView1.DataSource = dt;





        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (txt_number.Text.Length == 10)
            {
                MessageBox.Show("Number can't be null");
            }
            else if (string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("value can't be null");
            }
            else if (comboBox1.Text.Length == 0)
            {
                MessageBox.Show("value can't be null");
            }


            try
            {
                con.Close();
                con.Open();
                cmd = new SqlCommand("Insert into ManageDepartment values('"+txt_number.Text+"','"+comboBox1.Text+"')", con);
                cmd.ExecuteNonQuery();
                con.Close();
                ManageDepartment();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please check again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               // MessageBox.Show(ex.Message.ToString());
            }














        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_number.Text))
            {
                MessageBox.Show("value can't be null");
            }
            else if (txt_number.Text.Length == 10)
            {
                MessageBox.Show("value can't be null");
            }
            else if (string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("value can't be null");
            }
            else if (comboBox1.Text.Length == 0)
            {
                MessageBox.Show("value can't be null");
            }
            try
            {

                
                cmd = new SqlCommand("update ManageDepartment set department_name= '"+comboBox1.Text+"' where department_id='"+txt_number.Text+"'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                ManageDepartment();






            }
             catch (Exception ex)
            {

                MessageBox.Show("Pleaase check again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }






        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_number.Text))
            {
                MessageBox.Show("value can't be null");
            }
            else if (txt_number.Text.Length == 10)
            {
                //MessageBox.Show("value can't be null");
            }
            else if (string.IsNullOrEmpty(comboBox1.Text))
            {
               // MessageBox.Show("value can't be null");
            }
            else if (comboBox1.Text.Length == 0)
            {
               // MessageBox.Show("value can't be null");
            }
            try
            {
                con.Open();
                cmd = new SqlCommand("delete from ManageDepartment where department_id= '" + txt_number.Text + "'", con);
                cmd.ExecuteNonQuery();
                con.Close();
                ManageDepartment();







            }
            catch (Exception ex)
            {


                MessageBox.Show("Pleaase check again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }








        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Lecturer1 obj = new Lecturer1();
            obj.ShowDialog();
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            txt_number.Clear();
            comboBox1.Text = string.Empty;
            MessageBox.Show("clear!");
        }
    }
}
