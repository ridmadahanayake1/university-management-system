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
using System.Linq.Expressions;

namespace Student_Management_System
{
    public partial class Lecturer1 : Form
    {
        public Lecturer1()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;

        string Lecturer_id;
        string Lecturer_name;
        int Lecturer_phone;
        string Lecturer_department;

        private void btn_exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Lecturer1 obj = new Lecturer1();
            obj.ShowDialog();
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (txt_id.Text.Length == 10)
            {
                MessageBox.Show("value can't be null");
            }
            else if (string.IsNullOrEmpty(txt_name.Text))
            {
                MessageBox.Show("value can't be null");
            }
            else if (txt_name.Text.Length == 0)
            {
                MessageBox.Show("value can't be null");
            }
            else if (string.IsNullOrEmpty(txt_phone.Text))
            {
                MessageBox.Show("value can't be null");
            }
            /*   else if (txt_phone.Text.Length == 10)
               {
                   MessageBox.Show("value can't be null");
               }*/
            else if (string.IsNullOrEmpty(comboBox2.Text))
            {
                MessageBox.Show("value can't be null");
            }
            else if (comboBox2.Text.Length == 0)
            {
                MessageBox.Show("value can't be null");
            }
            try
            {
                
              con.Close();
              con.Open();
              cmd = new SqlCommand("insert into Lecturer values('"+txt_id.Text+"', '"+txt_name.Text+"', '"+Convert.ToInt32(txt_phone.Text)+"','"+comboBox2.Text+"')", con);
              cmd.ExecuteNonQuery();
              con.Close();
              Lecturer();

















                
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message.ToString());
                MessageBox.Show("Please check again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


        }

        private void Lecturer1_Load(object sender, EventArgs e)
        {
            con = new SqlConnection("Data Source=DESKTOP-NR8K43H;Initial Catalog=Student_Management;Integrated Security=True");
            Lecturer();
           
        }
        public void Lecturer()
        {
            con.Open();
            da = new SqlDataAdapter("select * from Lecturer", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();
            dataGridView1.DataSource = dt;
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_id.Text))
            {
                MessageBox.Show("value can't be null");
            }
            else if (txt_id.Text.Length == 10)
            {
                MessageBox.Show("value can't be null");
            }
            else if (string.IsNullOrEmpty(txt_name.Text))
            {
                MessageBox.Show("value can't be null");
            }
            else if (txt_name.Text.Length == 0)
            {
                MessageBox.Show("value can't be null");
            }
            else if (string.IsNullOrEmpty(txt_phone.Text))
            {
                MessageBox.Show("value can't be null");
            }
         /*   else if (txt_phone.Text.Length == 10)
            {
                MessageBox.Show("value can't be null");
            }*/
            else if (string.IsNullOrEmpty(comboBox2.Text))
            {
                MessageBox.Show("value can't be null");
            }
            else if (comboBox2.Text.Length == 0)
            {
                MessageBox.Show("value can't be null");
            }
            try
            {
                cmd = new SqlCommand("update Lecturer set Lecturer_department='"+comboBox2.Text+"', Lecturer_phone='"+txt_phone.Text+"', Lecturer_name='"+txt_name.Text+"' where Lecturer_id='"+txt_id.Text+"'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                Lecturer();





            }catch(Exception ex)
            {
                MessageBox.Show("please check again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (txt_id.Text.Length == 10)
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
            else if (string.IsNullOrEmpty(txt_phone.Text))
            {
               // MessageBox.Show("value can't be null");
            }
            else if (txt_phone.Text.Length == 10)
            {
                //MessageBox.Show("value can't be null");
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
                cmd = new SqlCommand("delete from Lecturer where Lecturer_id= '"+ txt_id.Text + "'", con);
                cmd.ExecuteNonQuery();
                con.Close();
                Lecturer();



            }catch(Exception ex)
            {
                MessageBox.Show("please check again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btn_dashboard_Click(object sender, EventArgs e)
        {
            Dashboard obj = new Dashboard();
            obj.ShowDialog();
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            txt_id.Clear();
            txt_name.Clear();
            txt_phone.Clear();
            comboBox2.Text = string.Empty;
            MessageBox.Show("Clear!");


        }
    }

   
    }

