using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace app10
{
    public partial class Form1 : Form
    {
        MySqlConnection connection = new MySqlConnection();
        DataSet myDS = new DataSet();
        MySqlDataAdapter myDA;

        int recCount;
        int recPOS;

        public Form1()
        {
            InitializeComponent();
        }

        private void getAllRecords()
        {
            string getALLSQL = "SELECT * FROM information";
            myDA = new MySqlDataAdapter(getALLSQL, connection);
            myDS.Tables.Clear();
            myDA.Fill(myDS, "myTBL");
            recCount = myDS.Tables["myTBL"].Rows.Count;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            

            string connectionString = @"server=localhost;user id=root;password=;database=studentdb";
            connection = new MySqlConnection(connectionString);
            connection.Open();
            //MessageBox.Show(connection.State.ToString());
            this.getAllRecords();

            
            txtid.Text = myDS.Tables["myTBL"].Rows[0][0].ToString();
            txtname.Text = myDS.Tables["myTBL"].Rows[0][1].ToString();
            txtbatch.Text = myDS.Tables["myTBL"].Rows[0][2].ToString();
            txtcourse.Text = myDS.Tables["myTBL"].Rows[0][3].ToString();
            txtaddress.Text = myDS.Tables["myTBL"].Rows[0][4].ToString();
            connection.Close();
        }

        private void btnconnect_Click(object sender, EventArgs e)
        {
            
            
        }

        private void clear()
        {
            txtid.Text = "";
            txtname.Text = "";
            txtbatch.Text = "";
            txtcourse.Text = "";
            txtaddress.Text = "";
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if(connection.State == ConnectionState.Closed)
            {
                connection.Open();
                string insertSQL = "INSERT INTO information VALUES('" + txtid.Text + "','" + txtname.Text + "','" + txtbatch.Text + "','" + txtcourse.Text + "','" + txtaddress.Text + "')";

                MySqlCommand sqlcmd = new MySqlCommand(insertSQL, connection);
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show("New Record Added successfully");

                this.getAllRecords();
                this.calltoDGV();


            }
            else
            {

            }
        }

        private void recordcallfromDB()
        {
            txtid.Text = myDS.Tables["myTBL"].Rows[recPOS][0].ToString();
            txtname.Text = myDS.Tables["myTBL"].Rows[recPOS][1].ToString();
            txtbatch.Text = myDS.Tables["myTBL"].Rows[recPOS][2].ToString();
            txtcourse.Text = myDS.Tables["myTBL"].Rows[recPOS][3].ToString();
            txtaddress.Text = myDS.Tables["myTBL"].Rows[recPOS][4].ToString();
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
            recPOS++;
            if(recPOS <= recCount-1)
            {
                this.recordcallfromDB();
            }
            else
            {
                DialogResult respond = MessageBox.Show("You are the last record.\nDo you want to move to first record chamathka", "Next", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if(respond == DialogResult.Yes)
                {
                    recPOS = 0;
                    this.recordcallfromDB();
                }
                else
                {

                }
            }
        }

        private void btnprevious_Click(object sender, EventArgs e)
        {
            recPOS--;
            if (recPOS >= 0)
            {
                this.recordcallfromDB();
                
            }
            else
            {
                DialogResult respond = MessageBox.Show("You are the first record.\nDo you want to move to last record", "Previous", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (respond == DialogResult.Yes)
                {
                    recPOS = recCount-1;
                    this.recordcallfromDB();
                }
                else
                {

                }
            }
        }

        private void btnfirst_Click(object sender, EventArgs e)
        {
            txtid.Text = myDS.Tables["myTBL"].Rows[0][0].ToString();
            txtname.Text = myDS.Tables["myTBL"].Rows[0][1].ToString();
            txtbatch.Text = myDS.Tables["myTBL"].Rows[0][2].ToString();
            txtcourse.Text = myDS.Tables["myTBL"].Rows[0][3].ToString();
            txtaddress.Text = myDS.Tables["myTBL"].Rows[0][4].ToString();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("do you really want to update this selected record", "update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if(DialogResult == DialogResult.Yes)
            {
                if(connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                string updateSQL = "UPDATE information SET s_name= '" + txtname.Text.Trim() + "',s_batch='" + txtbatch.Text.Trim() + "',s_course='" + txtcourse.Text.Trim() + "',s_address='" + txtaddress.Text.Trim() + "'WHERE s_id='" + int.Parse(txtid.Text.Trim()) + "'";

                MessageBox.Show(updateSQL);

                MySqlCommand sqlcmd = new MySqlCommand(updateSQL, connection);

                sqlcmd.ExecuteNonQuery();

                MessageBox.Show("record updated");
                this.clear();
                this.getAllRecords();
                this.calltoDGV();

                if (connection.State != ConnectionState.Closed)
                {
                    connection.Close();
                }
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("do you really want to delete this selected record", "delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if(DialogResult == DialogResult.Yes)
            {
                if(connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                string deleteSQL = "DELETE FROM information WHERE s_id='" + int.Parse(txtid.Text.Trim()) + "'";

                MySqlCommand sqlcmd = new MySqlCommand(deleteSQL, connection);

                sqlcmd.ExecuteNonQuery();

                MessageBox.Show("record deleted");
                this.clear();
                this.getAllRecords();
                this.calltoDGV();

                if(connection.State != ConnectionState.Closed)
                {
                    connection.Close();
                }
            }
        }

        private void calltoDGV()
        {
            dgv.DataSource = myDS.Tables["myTBL"];

            dgv.Columns[1].HeaderText = "Student Id";
            dgv.Columns[2].HeaderText = "Full Name";
            dgv.Columns[3].HeaderText = "Batch";
            dgv.Columns[4].HeaderText = "Course";
            dgv.Columns[5].HeaderText = "Address";

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btngrid_Click(object sender, EventArgs e)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }

            dgv.Refresh();
            this.calltoDGV();
            
            connection.Close();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowid = e.RowIndex;
            txtid.Text = dgv.Rows[rowid].Cells[1].Value.ToString();
            txtname.Text = dgv.Rows[rowid].Cells[2].Value.ToString();
            txtbatch.Text = dgv.Rows[rowid].Cells[3].Value.ToString();
            txtcourse.Text = dgv.Rows[rowid].Cells[4].Value.ToString();
            txtaddress.Text = dgv.Rows[rowid].Cells[5].Value.ToString();
        }

        private void btnsrows_Click(object sender, EventArgs e)
        {
            for (int x = 0; x <= dgv.Rows.Count-1; x++)
            {
                bool val = Convert.ToBoolean(dgv.Rows[x].Cells[0].Value);
                if(val)
                {
                    MessageBox.Show(dgv.Rows[x].Cells[1].Value.ToString());
                }
            } 
        }
    }
}
