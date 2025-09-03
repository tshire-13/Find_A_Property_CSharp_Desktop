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

namespace session4
{
    public partial class Form2 : Form
    {
        string connectionstring = @"Data Source=DESKTOP-TSHIRE\SQLEXPRESS;Initial Catalog=Session4;Integrated Security=True";
        public Form2()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            this.Hide();
            f.Show();
        }
        private void btnclear_Click(object sender, EventArgs e)
        {
            cmbarea.Text = "";
            cmbamenity.Text = "";
            cmbamenity1.Text = "";
            cmbamenity2.Text = "";
            cmbattraction.Text = "";
            cmbpropertytitle.Text = "";
            cmbpropertytype.Text = "";
            dupmaximumprice.Text = "";
            dupnights.Text = "";
            duppeople.Text = "";
            dupstartingprice.Text = "";
        }
        private void btnsearchproperties_Click(object sender, EventArgs e)
        {
            if (cmbarea.Items.Count > 1)
            {
                displaydatagrid();
            }
            if (cmbamenity.Items.Count > 1)
            {
                fillthedata();
            }
            if (cmbattraction.Items.Count > 1)
            {
                filldataincmb();
            }
            if (cmbamenity1.Items.Count > 1)
            {
                fillthedata();
            }
            if (cmbamenity2.Items.Count > 1)
            {
                fillthedata();
            }
            //filldudown();
            filldudownmaxprice();
            //filldataincmb()
            // fillthedata();
            //  fillthedata1();
            //  fillthedata2();
        }
        private void cmbarea_SelectedIndexChanged(object sender, EventArgs e)
        {
            //displaydatagrid();
        }
        private void fillcombobox()
        {
            cmbarea.Items.Clear();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select Name from Areas";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                cmbarea.Items.Add(dr["Name"].ToString());
            }
        }
        private void fillcombobox1()
        {
            cmbattraction.Items.Clear();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select Name from Attractions";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                cmbattraction.Items.Add(dr["Name"].ToString());
            }
        }
        private void fillcombobox2()
        {
            cmbpropertytitle.Items.Clear();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select Title from Items";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                cmbpropertytitle.Items.Add(dr["Title"].ToString());
            }
        }
        private void fillcombobox3()
        {
            cmbamenity.Items.Clear();
            cmbamenity1.Items.Clear();
            cmbamenity2.Items.Clear();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select Name from Amenities";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                cmbamenity.Items.Add(dr["Name"].ToString());
                cmbamenity1.Items.Add(dr["Name"].ToString());
                cmbamenity2.Items.Add(dr["Name"].ToString());
            }
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            fillcombobox();
            fillcombobox1();
            fillcombobox2();
            fillcombobox3();
            fillcombobox();
       
        }
        private void displaydatagrid()
        {
            SqlConnection con1 = new SqlConnection(connectionstring);
            SqlCommand query2 = new SqlCommand("select * from View_2 where Name Like '%" + cmbarea.Text + "%'", con1);
            SqlDataAdapter sda1 = new SqlDataAdapter();
            DataTable dt1 = new DataTable();
            sda1.SelectCommand = query2;
            dt1.Clear();
            sda1.Fill(dt1);
            dataGridView1.DataSource = dt1;
        }
        private void fillthedata()
        {
            SqlConnection con2 = new SqlConnection(connectionstring);
            SqlCommand query3 = new SqlCommand("select * from View_2 where Amenities Like '%" + cmbamenity.Text + "%'", con2);
            SqlDataAdapter sda2 = new SqlDataAdapter();
            DataTable dt2 = new DataTable();
            sda2.SelectCommand = query3;
            dt2.Clear();
            sda2.Fill(dt2);
            dataGridView1.DataSource = dt2;
        }
        private void fillthedata1()
        {
            SqlConnection con3 = new SqlConnection(connectionstring);
            SqlCommand query4 = new SqlCommand("select * from View_2 where Amenities Like '%" + cmbamenity1.Text + "%'", con3);
            SqlDataAdapter sda3 = new SqlDataAdapter();
            DataTable dt3 = new DataTable();
            sda3.SelectCommand = query4;
            dt3.Clear();
            sda3.Fill(dt3);
            dataGridView1.DataSource = dt3;
        }
        private void fillthedata2()
        {
            SqlConnection con4 = new SqlConnection(connectionstring);
            SqlCommand query5 = new SqlCommand("select * from View_2 where Amenities Like '%" + cmbamenity2.Text + "%'", con4);
            SqlDataAdapter sda4 = new SqlDataAdapter();
            DataTable dt4 = new DataTable();
            sda4.SelectCommand = query5;
            dt4.Clear();
            sda4.Fill(dt4);
            dataGridView1.DataSource = dt4;
        }
        private void filldudown()
        {
            SqlConnection con5 = new SqlConnection(connectionstring);
            SqlCommand query6 = new SqlCommand("select * from View_2 where AmountPaid Like '%" + dupstartingprice.Text + "%'", con5);
            SqlDataAdapter sda5 = new SqlDataAdapter();
            DataTable dt5 = new DataTable();
            sda5.SelectCommand = query6;
            dt5.Clear();
            sda5.Fill(dt5);
            dataGridView1.DataSource = dt5;
        }
        private void filldudownmaxprice()
        {
            SqlConnection con6 = new SqlConnection(connectionstring);
            SqlCommand query7 = new SqlCommand("select * from View_2 where AmountPaid Like '%" + dupmaximumprice.Text + "%'", con6);
            SqlDataAdapter sda6 = new SqlDataAdapter();
            DataTable dt6 = new DataTable();
            sda6.SelectCommand = query7;
            dt6.Clear();
            sda6.Fill(dt6);
            dataGridView1.DataSource = dt6;
        }
        private void filldataincmb()
        {
            SqlConnection con7 = new SqlConnection(connectionstring);
            SqlCommand query8 = new SqlCommand("select * from View_2 where Attractions Like '%" + cmbattraction.Text + "%'", con7);
            SqlDataAdapter sda7 = new SqlDataAdapter();
            DataTable dt7 = new DataTable();
            sda7.SelectCommand = query8;
            dt7.Clear();
            sda7.Fill(dt7);
            dataGridView1.DataSource = dt7;
        }
        private void filldupdowndata()
        {
            cmbpropertytitle.Items.Clear();
            SqlConnection con = new SqlConnection(connectionstring);
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select Name from Bookings";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                dupstartingprice.Items.Add(dr["Name"].ToString());
            }
        }
    }
}
