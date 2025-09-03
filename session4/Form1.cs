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
    public partial class Form1 : Form
    {
        string connectionstring = @"Data Source=DESKTOP-TSHIRE\SQLEXPRESS;Initial Catalog=Session4;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSearchProperties_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(connectionstring);
            SqlCommand cmd = new SqlCommand();


            string query = "SELECT * FROM View_1 WHERE Expr1 LIKE '%' + @search + '%'";
            //string query = "SELECT * FROM View_1 WHERE Expr1 LIKE '%search_string%'";

            using (SqlConnection connection = new SqlConnection(connectionstring))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(new SqlParameter("search", txtSearch.Text));

                    try
                    {
                        connection.Open();

                        SqlDataReader reader = command.ExecuteReader();

                        DataTable dataTable = new DataTable();
                        dataTable.Load(reader);

                        dataGridView1.DataSource = dataTable;

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }

            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
          
                SqlConnection con = new SqlConnection(connectionstring);

                try
                {
                   
                    con.Open();
                    AutoCompleteStringCollection col = new AutoCompleteStringCollection();
                    string query = "SELECT * FROM Areas";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader sdr = null;
                    sdr = cmd.ExecuteReader();
                    while (sdr.Read())
                    {
                        col.Add(sdr["Name"].ToString());
                    }
                    sdr.Close();
                    txtSearch.AutoCompleteCustomSource = col;
                    con.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void btnAdvancedSearch_Click(object sender, EventArgs e)
        {
            Form f = new Form2();
            this.Hide();
            f.Show();




        }
    }
}
