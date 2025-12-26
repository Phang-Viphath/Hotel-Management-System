using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ASSIGNMENT.allfrm
{
    public partial class frmmanageuser : Form
    {
        private int selectedUserId = 0;

        public frmmanageuser()
        {
            InitializeComponent();
            Load_ComboBox_Data_Role_and_Status();
            load_user_data();
            AttachEvents();
            timer1.Stop();
            timer2.Stop();
            guna2ProgressIndicator1.Visible = false;
        }

        // Attach CellClick and CellFormatting
        private void AttachEvents()
        {
            guna2DataGridView_load_data_user.CellClick += guna2DataGridView_load_data_user_CellClick;
            guna2DataGridView_load_data_user.CellFormatting += guna2DataGridView_load_data_user_CellFormatting;
        }

        // Load ComboBox values
        private void Load_ComboBox_Data_Role_and_Status()
        {
            guna2ComboBox_role.Items.Clear();
            guna2ComboBox_role.Items.AddRange(new string[] { "Admin", "Manager", "Cashier" });
            guna2ComboBox_role.SelectedIndex = 0;

            guna2ComboBox_status.Items.Clear();
            guna2ComboBox_status.Items.AddRange(new string[] { "Active", "Inactive" });
            guna2ComboBox_status.SelectedIndex = 0;
        }

        // Load user data into DataGridView
        private void load_user_data()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    connection.Open();

                    string query = "SELECT id, full_name, role, email, pin_code, status, created_at FROM users";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        guna2DataGridView_load_data_user.DataSource = dt;

                        // Rename headers
                        if (guna2DataGridView_load_data_user.Columns.Count > 0)
                        {
                            guna2DataGridView_load_data_user.Columns["full_name"].HeaderText = "Name";
                            guna2DataGridView_load_data_user.Columns["role"].HeaderText = "Role";
                            guna2DataGridView_load_data_user.Columns["email"].HeaderText = "Email";
                            guna2DataGridView_load_data_user.Columns["pin_code"].HeaderText = "Password";
                            guna2DataGridView_load_data_user.Columns["status"].HeaderText = "Status";
                            guna2DataGridView_load_data_user.Columns["created_at"].HeaderText = "Date";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
        }

        // Highlight status column
        private void guna2DataGridView_load_data_user_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv.Columns["status"] == null) return;

            if (e.ColumnIndex == dgv.Columns["status"].Index && e.Value != null)
            {
                string status = e.Value.ToString();
                if (status == "active")
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else if (status == "inactive")
                {
                    e.CellStyle.BackColor = Color.LightCoral;
                    e.CellStyle.ForeColor = Color.Black;
                }
            }
        }

        // Select user from DataGridView
        private void guna2DataGridView_load_data_user_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = guna2DataGridView_load_data_user.Rows[e.RowIndex];
            selectedUserId = Convert.ToInt32(row.Cells["id"].Value);
            guna2TextBox_full_name.Text = row.Cells["full_name"].Value.ToString();
            guna2TextBox_email.Text = row.Cells["email"].Value.ToString();
            guna2TextBox_password.Text = row.Cells["pin_code"].Value.ToString();
            guna2ComboBox_role.SelectedItem = row.Cells["role"].Value.ToString();
            guna2ComboBox_status.SelectedItem = row.Cells["status"].Value.ToString();
        }

        // Add user
        private void guna2Button_save_user_Click(object sender, EventArgs e)
        {
            guna2ProgressIndicator1.Visible = true;
            timer1.Start();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            add();
        }
        private void add()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    connection.Open();

                    string query = @"INSERT INTO users (full_name, role, email, pin_code, status, created_at) 
                                     VALUES (@full_name, @role, @email, @pin_code, @status, @created_at)";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@full_name", guna2TextBox_full_name.Text.Trim());
                        cmd.Parameters.AddWithValue("@role", guna2ComboBox_role.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@email", guna2TextBox_email.Text.Trim());
                        cmd.Parameters.AddWithValue("@pin_code", guna2TextBox_password.Text.Trim());
                        cmd.Parameters.AddWithValue("@status", guna2ComboBox_status.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@created_at", DateTime.Now);

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            guna2ProgressIndicator1.Visible = false;
                            load_user_data();
                            Message_success.Show();
                            ClearForm();
                        }
                        else
                        {
                            guna2ProgressIndicator1.Visible = false;
                            Message_Err_Add.Show();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                guna2ProgressIndicator1.Visible = false;
                MessageBox.Show($"Error adding user: {ex.Message}");
            }
        }

        // Edit user
        private void guna2Button_edit_user_Click(object sender, EventArgs e)
        {
            guna2ProgressIndicator1.Visible = true;
            timer2.Start();
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            timer2.Stop();
            edit();
        }

        private void edit()
        {
            if (selectedUserId <= 0)
            {
                MessageBox.Show("Please select a user to edit.");
                return;
            }

            try
            {
                using (MySqlConnection connection = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    connection.Open();

                    string query = @"UPDATE users 
                                     SET full_name=@full_name, role=@role, email=@email, pin_code=@pin_code, status=@status 
                                     WHERE id=@id";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@full_name", guna2TextBox_full_name.Text.Trim());
                        cmd.Parameters.AddWithValue("@role", guna2ComboBox_role.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@email", guna2TextBox_email.Text.Trim());
                        cmd.Parameters.AddWithValue("@pin_code", guna2TextBox_password.Text.Trim());
                        cmd.Parameters.AddWithValue("@status", guna2ComboBox_status.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@id", selectedUserId);

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            guna2ProgressIndicator1.Visible = false;
                            load_user_data();
                            Message_success.Show();
                            ClearForm();
                            selectedUserId = 0;
                        }
                        else
                        {
                            guna2ProgressIndicator1.Visible = false;
                            Message_Err_Add.Show();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                guna2ProgressIndicator1.Visible = false;
                MessageBox.Show($"Error editing user: {ex.Message}");
            }
        }

        // Delete user
        private void guna2Button_delete_user_Click(object sender, EventArgs e)
        {
            guna2ProgressIndicator1.Visible = true;
            timer3.Start();
        }
        private void timer3_Tick(object sender, EventArgs e)
        {
            timer3.Stop();
            delete();
        }
        private void delete()
        {
            if (selectedUserId <= 0)
            {
                MessageBox.Show("Please select a user to delete.");
                return;
            }

            if (Message_Delete.Show() != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    connection.Open();

                    string query = "DELETE FROM users WHERE id=@id";
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedUserId);
                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            guna2ProgressIndicator1.Visible = false;
                            load_user_data();
                            Message_success.Show();
                            ClearForm();
                            selectedUserId = 0;
                        }
                        else
                        {
                            guna2ProgressIndicator1.Visible = false;
                            Message_Err_Add.Show();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                guna2ProgressIndicator1.Visible = false;
                MessageBox.Show($"Error deleting user: {ex.Message}");
            }
        }
        // Clear form
        private void ClearForm()
        {
            guna2TextBox_full_name.Clear();
            guna2TextBox_email.Clear();
            guna2TextBox_password.Clear();
            guna2ComboBox_role.SelectedIndex = 0;
            guna2ComboBox_status.SelectedIndex = 0;
        }
    }
}
