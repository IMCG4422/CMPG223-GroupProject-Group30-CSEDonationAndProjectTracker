using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace CSEDonationAndProjectTracker
{
    public partial class frmMaintainVolunteers : Form
    { // Connection string to the database.
        //private readonly string constr  = @"Data Source=KENPACHI;Initial Catalog=CSEDatabase;Integrated Security=True;";
        private readonly string conStr = @"Data Source=DANIEL-LAPTOP;Initial Catalog=CSEDatabase;Integrated Security=True";


        SqlConnection conn;
       SqlDataAdapter Adapter;
       DataSet ds;
  
        public frmMaintainVolunteers()
        {
            
            InitializeComponent();
            
            LoadTable(); // Load the initial data into the DataGridView.
            PopulateComboBox("");// Populate the ComboBox with volunteer names.
            cbxSearchVolunteers.SelectedIndexChanged += cbxSearchVolunteers_SelectedIndexChanged;
            cbxSearchVolunteers.TextChanged += cbxSearchVolunteers_TextChanged;
            cbxVName.SelectedIndexChanged += cbxVName_SelectedIndexChanged;
            cbxVName.TextChanged += cbxVName_TextChanged;
            cbxVDelete.SelectedIndexChanged += cbxVDelete_SelectedIndexChanged;
            cbxVDelete.TextChanged += cbxVDelete_TextChanged;

            //Code for the loading of the design
            this.AutoScaleMode = AutoScaleMode.Font;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;

        }

        private void frmMaintainVolunteers_Load(object sender, EventArgs e)
        {
            this.AutoScaleMode = AutoScaleMode.Font;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }

        // Load data into the DataGridViews.

        private void LoadTable()
        {
            
            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = @"SELECT * FROM dbo.VOLUNTEER";

                SqlCommand cmd = new SqlCommand(query, conn);
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
         

                dgvShowCurrentV.DataSource = dt;
                dgvAddV.DataSource = dt;
                dgvDeleteV.DataSource = dt;
                dgvUpdateV.DataSource = dt;
               
            }
            
        }
        private void PopulateComboBox(string filterText)
        {

                     
            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query = "SELECT Volunteer_FirstName FROM dbo.VOLUNTEER WHERE Volunteer_FirstName LIKE @Search";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Search", "%" + filterText + "%");

                SqlDataReader reader = cmd.ExecuteReader();
                cbxSearchVolunteers.Items.Clear(); // Clear existing items
                cbxVName.Items.Clear(); // Clear existing items
                 cbxVDelete.Items.Clear(); // Clear existing items
              

                while (reader.Read())
                {
                    cbxSearchVolunteers.Items.Add(reader["Volunteer_FirstName"].ToString()); // Add new item
                    cbxVName.Items.Add(reader["Volunteer_FirstName"].ToString()); // Add new item                  
                    cbxVDelete.Items.Add(reader["Volunteer_FirstName"].ToString()); // Add new item


                }

                

                reader.Close();

            }
            
        }
        private void FilterGrid()// Filter the DataGridView based on the selected ComboBox item.
        {
            
            using ( conn = new SqlConnection(conStr))
            {
                conn.Open();
               string  query =
                    "SELECT Volunteer_ID, Volunteer_FirstName, Volunteer_LastName, Volunteer_Email " +
                    "FROM dbo.VOLUNTEER " +
                    "WHERE Volunteer_FirstName LIKE @Search";


                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Search", "%" + cbxSearchVolunteers.Text.Trim() + "%");

               
                DataTable dt = new DataTable();
               
                dt.Load(cmd.ExecuteReader());

                dgvShowCurrentV.DataSource = dt;
                

            }
            
        }
        private void FilterUpdate()// for update section
        {
            
            using (conn = new SqlConnection(conStr))
            {

                conn.Open();
                string query =
                     "SELECT Volunteer_ID, Volunteer_FirstName, Volunteer_LastName, Volunteer_Email " +
                     "FROM dbo.VOLUNTEER " +
                     "WHERE Volunteer_FirstName LIKE @Search";


                SqlCommand cmd = new SqlCommand(query, conn);
              
                cmd.Parameters.AddWithValue("@Search", "%" + cbxVName.Text.Trim() + "%");               
                
                DataTable dt = new DataTable();
               
                dt.Load(cmd.ExecuteReader());

                dgvUpdateV.DataSource = dt;
                if (cbxVName.SelectedItem != null)
                {
                  
                   

                    SqlDataReader reader = cmd.ExecuteReader();
                    
                    if (reader.Read())
                    {
                        string firstName = reader["Volunteer_FirstName"].ToString();
                        string lastName = reader["Volunteer_LastName"].ToString();
                        string email = reader["Volunteer_Email"].ToString();
                        cbxVName.Text = firstName;
                        cbxVSurname.Text = lastName;
                        cbxVEmail.Text = email;
                        
                    }

                    reader.Close();

                }

            }
            
        }
        private void FilterDelete()// for delete section
        {
            
            using (conn = new SqlConnection(conStr))
            {
                conn.Open();
                string query =
                     "SELECT Volunteer_ID, Volunteer_FirstName, Volunteer_LastName, Volunteer_Email " +
                     "FROM dbo.VOLUNTEER " +
                     "WHERE Volunteer_FirstName LIKE @Search";


                SqlCommand cmd = new SqlCommand(query, conn);
               
                cmd.Parameters.AddWithValue("@Search", "%" + cbxVDelete.Text.Trim() + "%");


                
                DataTable dt = new DataTable();
               
                dt.Load(cmd.ExecuteReader());
                dgvDeleteV.DataSource = dt;
               

            }
            
        }

        private void cbxSearchVolunteers_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            FilterGrid();
            
        }

        private void cbxSearchVolunteers_TextChanged(object sender, EventArgs e)
        {
            
          
            FilterGrid();
            
        }

       

        private void button5_Click_1(object sender, EventArgs e)
        {
           
        }

        

        private void cbxVName_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            FilterUpdate();
            
            
        }

        private void cbxVName_TextChanged(object sender, EventArgs e)
        {
            
            FilterUpdate();
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            if (cbxVDelete.SelectedItem == null)
            {
                MessageBox.Show("Please select a volunteer to delete.");
                return;
            }

            string firstName = cbxVDelete.SelectedItem.ToString();

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DeleteVolunteer", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FirstName", firstName);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show( "Volunteer deleted successfully.");
                        cbxVDelete.Items.Clear();
               
                        LoadTable(); // Refresh the DataGridView
                        PopulateComboBox("");
                    }
                    else
                    {
                       MessageBox.Show( "Failed to delete volunteer.");
                    }
                    if( cbxVDelete.Text==firstName )
                    {
                        string sql = "DELETE FROM dbo WHERE Volunteer_FistName ="+ cbxVDelete.Text;
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            } 
            
        }

        private void cbxVDelete_SelectedIndexChanged(object sender, EventArgs e)
        {
            
           FilterDelete();

            
        }

        private void cbxVDelete_TextChanged(object sender, EventArgs e)
        {
            
            FilterDelete();
            
        }

        private void tpgUpdateVol_Click(object sender, EventArgs e)
        {
            
            cbxVName.Items.Clear();
            PopulateComboBox("");
             
            
        }

        private void tpgDeleteVol_Click(object sender, EventArgs e)
        {
            
            PopulateComboBox("");
           

        }

        private void dgvUpdateV_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void btnMinimise_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;

        }

        private void btnMaximise_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: softer peach-yellow
            Color bottomColor = ColorTranslator.FromHtml("#ffaa51");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // Top → Bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelDeleteVolunteer_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: softer peach-yellow
            Color bottomColor = ColorTranslator.FromHtml("#ffaa51");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // Top → Bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelAddNewVolunteer_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: softer peach-yellow
            Color bottomColor = ColorTranslator.FromHtml("#ffaa51");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // Top → Bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void panelUpdateVolunteer_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, 1176, 678);

            // Top: dark blue
            Color topColor = ColorTranslator.FromHtml("#0B1624");

            // Bottom: softer peach-yellow
            Color bottomColor = ColorTranslator.FromHtml("#ffaa51");

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                topColor,
                bottomColor,
                LinearGradientMode.Vertical)) // Top → Bottom
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }
        // Event handler for the "DELETE Volunteer" button.
        private void pictureBox6_Click(object sender, EventArgs e)
        {
            if (cbxVDelete.SelectedItem == null)
            {
                MessageBox.Show("Please select a volunteer to delete.");
                return;
            }

            string firstName = cbxVDelete.SelectedItem.ToString();

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DeleteVolunteer", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FirstName", firstName);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show( "Volunteer deleted successfully.");
                        cbxVDelete.Items.Clear();

                        LoadTable(); // Refresh the DataGridView
                        PopulateComboBox("");

                    }
                    else
                    {
                        MessageBox.Show( "Failed to delete volunteer.");
                    }
                    if (cbxVDelete.Text == firstName)
                    {
                        string sql = "DELETE FROM dbo WHERE Volunteer_FistName =" + cbxVDelete.Text;
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }
        // Event handler for the "Update Volunteer" button.
        private void pictureBox6_Click_1(object sender, EventArgs e)
        {
            string firstName = cbxVName.Text.Trim();
            string lastName = cbxVSurname.Text.Trim();
            string email = cbxVEmail.Text.Trim();
            // Check if all fields are filled.

            // Regular expressions for validation
            string nameRegex = @"^[a-zA-Z]+(([' ']+[a-zA-Z]+)?)*$";
            string emailRegex = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$";

            // Check if the inputs match the expected formats
            bool isValidName = Regex.IsMatch(firstName, nameRegex) && Regex.IsMatch(lastName, nameRegex);
            bool isValidEmail = Regex.IsMatch(email, emailRegex);

            // Error Handling
            if (!isValidName || !isValidEmail)
            {
                MessageBox.Show("Please enter valid information.");
                return;
            }
            if (firstName == "" || lastName == "" || email == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("UpdateVolunteer", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    cmd.Parameters.AddWithValue("@Email", email);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show( "Volunteer updated successfully.");
                        cbxVName.Items.Clear();
                        cbxVSurname.Items.Clear();
                        cbxVEmail.Items.Clear();
                        LoadTable(); // Refresh the DataGridView
                        PopulateComboBox("");
                    }
                    else
                    {
                        MessageBox.Show( "Failed to update volunteer.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
        // Event handler for the "Add New Volunteer" button.
        private void pictureBox6_Click_2(object sender, EventArgs e)
        {
            
            {
                string firstName = txtNameAdd.Text.Trim();
                string lastName = txtSurnameAdd.Text.Trim();
                string email = txtEmailAdd.Text.Trim();

                // Regular expressions for validation
                string nameRegex = @"^[a-zA-Z]+(([' ']+[a-zA-Z]+)?)*$";
                string emailRegex = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$";

                // Check if the inputs match the expected formats
                bool isValidName = Regex.IsMatch(firstName, nameRegex) && Regex.IsMatch(lastName, nameRegex);
                bool isValidEmail = Regex.IsMatch(email, emailRegex);

                // Error Handling
                if (!isValidName || !isValidEmail)
                {
                    MessageBox.Show("Please enter valid information.");
                    return;
                }
                // Error Handling
                if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }

                using (conn = new SqlConnection(conStr))
                {
                    try
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("AddVolunteer", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FirstName", firstName);
                        cmd.Parameters.AddWithValue("@LastName", lastName);
                        cmd.Parameters.AddWithValue("@Email", email);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                           MessageBox.Show("Volunteer added successfully.");
                            // Optionally clear the text boxes OR YOU CAN SAY refreshes the form
                            txtNameAdd.Clear();
                            txtSurnameAdd.Clear();
                            txtEmailAdd.Clear();
                            LoadTable();
                            PopulateComboBox("");
                        }
                        else
                        {
                            MessageBox.Show( "Failed to add volunteer.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
            
        }

        private void dgvUpdateV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;               // header row
            DataGridViewRow row = dgvUpdateV.Rows[e.RowIndex];

            string name = row.Cells["Volunteer_FirstName"].Value.ToString();            
            string lastname = row.Cells["Volunteer_LastName"].Value.ToString();
            string email = row.Cells["Volunteer_Email"].Value.ToString();


            cbxVName.Text = name;
            cbxVSurname.Text = lastname;
            cbxVEmail.Text = email;


        }

        private void dgvShowCurrentV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;               // header row
            DataGridViewRow row = dgvShowCurrentV.Rows[e.RowIndex];
            string name = row.Cells["Volunteer_FirstName"].Value.ToString();

            cbxSearchVolunteers.Text = name;

        }

        private void dgvDeleteV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;               // header row
            DataGridViewRow row = dgvDeleteV.Rows[e.RowIndex];
            string name = row.Cells["Volunteer_FirstName"].Value.ToString();

            cbxVDelete.Text = name;
        }

        private void btnReturnCS_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReturnANS_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReturnU_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnReturnD_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
