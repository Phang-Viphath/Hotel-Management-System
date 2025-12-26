using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Image = System.Drawing.Image;

namespace ASSIGNMENT.allfrm
{
    public partial class frmhotelmanagementsystem : Form
    {
        private string Username = "";
        private string Role = "";
        private bool isLoadingFromGrid = false;
        private int selectedPaymentId = -1;
        public frmhotelmanagementsystem(string username, string role)
        {
            InitializeComponent();
            Username = username;
            Role = role;
            Cell_all();
        }
        // Cell_all_function
        private void Cell_all()
        {
            Cell_Load_Data();
            Cell_ComboBox();
            Attach_Event();
            Claer_from();
        }
        private void Cell_Load_Data()
        {
            Load_User();
            Load_Room_Data();
            Load_Guest_Data();
            Load_Booking_Data();
            Load_Payment_Data();
            Load_Status_Dashboard();
            Load_Payment_Data_Dashboard();
        }
        private void Cell_ComboBox()
        {
            ComboBox_Room();
            ComboBox_Load_Room();
            ComboBox_Guest();
            ComboBox_Load_Guest();
            ComboBox_Booking();
            ComboBox_Payment();
            ComboBox_Load_Booking_For_Payment();
            Combobox_Payment_Status();
        }
        private void Attach_Event()
        {
            guna2DataGridView_load_data_room.CellFormatting += guna2DataGridView_load_data_room_CellFormatting;
            guna2DataGridView_load_data_room.CellClick += guna2DataGridView_load_data_room_CellClick;
            guna2DataGridView_load_data_guest.CellFormatting += guna2DataGridView_load_data_guest_CellFormatting;
            guna2DataGridView_load_data_guest.CellClick += guna2DataGridView_load_data_guest_CellClick;
            guna2DataGridView_load_data_booking.CellFormatting += guna2DataGridView_load_data_booking_CellFormatting;
            guna2DataGridView_load_data_booking.CellClick += guna2DataGridView_load_data_booking_CellClick;
            guna2DataGridView_load_data_payment.CellClick += guna2DataGridView_load_data_payment_CellClick;
            guna2DataGridView_load_data_payment.CellFormatting += guna2DataGridView_load_data_payment_CellFormatting;
            guna2DataGridView_load_booking_dashoard.CellFormatting += guna2DataGridView_load_booking_dashoard_CellFormatting;
        }
        private void Claer_from()
        {
            Clear_Room();
            Clear_Guest();
            Clear_Booking();
            Clear_Payment();
        }
        // Hotel Information Load
        private void guna2Button_edit_hotel_info_Click(object sender, EventArgs e)
        {
            if (Role != "Admin")
            {
                Message_Access.Show();
                return;
            }

            frmhotelinfo hotel_info = new frmhotelinfo();
            hotel_info.ShowDialog();
        }
        // Load User Information
        private void Load_User()
        {
            try
            {
                if (!string.IsNullOrEmpty(Username) && !string.IsNullOrEmpty(Role))
                {
                    label_show_role.Text = Role;
                    label_show_username.Text = Username;
                    Load_User_Profile_Image(Username);
                    return;
                }

                using (MySqlConnection connection = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    connection.Open();
                    string query = "SELECT full_name, role, image_data FROM users WHERE status = 'active' LIMIT 1";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Role = reader["role"].ToString();
                                Username = reader["full_name"].ToString();
                                label_show_role.Text = Role;
                                label_show_username.Text = Username;

                                if (!reader.IsDBNull(reader.GetOrdinal("image_data")))
                                {
                                    byte[] imageData = (byte[])reader["image_data"];
                                    Load_Profile_Image_From_Bytes(imageData);
                                }
                                else
                                {
                                    Default_Profile_Image();
                                }
                            }
                            else
                            {
                                label_show_role.Text = "Unknown";
                                label_show_username.Text = "Unknown User";
                                Default_Profile_Image();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error loading user information: " + ex.Message);
                label_show_role.Text = "Error";
                label_show_username.Text = "Error";
                Default_Profile_Image();
            }
        }
        private void Load_User_Profile_Image(string username)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    connection.Open();
                    string query = "SELECT image_data FROM users WHERE full_name = @username AND status = 'active'";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (!reader.IsDBNull(reader.GetOrdinal("image_data")))
                                {
                                    byte[] imageData = (byte[])reader["image_data"];
                                    Load_Profile_Image_From_Bytes(imageData);
                                }
                                else
                                {
                                    Default_Profile_Image();
                                }
                            }
                            else
                            {
                                Default_Profile_Image();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error loading profile image: " + ex.Message);
                Default_Profile_Image();
            }
        }
        private void Load_Profile_Image_From_Bytes(byte[] imageData)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    Image profileImage = Image.FromStream(ms);
                    sataPictureBox_profile_image.Image = profileImage;
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error loading image: " + ex.Message);
                Default_Profile_Image();
            }
        }

        // update profile image
        private void sataPictureBox_profile_image_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog.Title = "Select Profile Image";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = openFileDialog.FileName;
                    byte[] originalImage = File.ReadAllBytes(filePath);
                    byte[] resizedImage = Resize_Image(originalImage, 150, 150);
                    Update_User_Profile_Image(resizedImage);

                    using (MemoryStream ms = new MemoryStream(resizedImage))
                    {
                        sataPictureBox_profile_image.Image = Image.FromStream(ms);
                    }

                    Message_information.Show("Profile image updated successfully!");
                }
                catch (Exception ex)
                {
                    Message_information.Show("Error updating profile image: " + ex.Message);
                }
            }
        }
        private byte[] Resize_Image(byte[] originalImageBytes, int width, int height)
        {
            using (MemoryStream inputStream = new MemoryStream(originalImageBytes))
            using (Image originalImage = Image.FromStream(inputStream))
            using (Bitmap resizedBitmap = new Bitmap(width, height))
            using (Graphics graphics = Graphics.FromImage(resizedBitmap))
            {
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(originalImage, 0, 0, width, height);

                using (MemoryStream outputStream = new MemoryStream())
                {
                    resizedBitmap.Save(outputStream, System.Drawing.Imaging.ImageFormat.Jpeg);
                    return outputStream.ToArray();
                }
            }
        }
        private void Update_User_Profile_Image(byte[] imageData)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    connection.Open();
                    string query = "UPDATE users SET image_data = @imageData WHERE full_name = @username";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@imageData", imageData);
                        command.Parameters.AddWithValue("@username", Username);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            Message_information.Show("Failed to update profile image.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error updating profile image in database: " + ex.Message);
            }
        }
        private void Default_Profile_Image()
        {
            try
            {
                sataPictureBox_profile_image.Image = Properties.Resources.account;
            }
            catch (Exception ex)
            {
                Message_information.Show("Error setting default image: " + ex.Message);
            }
        }
        // Logout
        private void button_Logout_Click(object sender, EventArgs e)
        {
            DialogResult result = Message_Logout.Show();

            if (result == DialogResult.Yes)
            {
                frmlogin loginForm = new frmlogin();
                loginForm.Show();
                this.Hide();
            }
        }
        // add user edit user delete user
        private void guna2Button3_add_user_Click(object sender, EventArgs e)
        {
            if (Role != "Admin")
            {
                Message_Access.Show();
                return;
            }

            frmmanageuser add_user = new frmmanageuser();
            add_user.ShowDialog();
        }
        // Tab Contect Developer
        private void guna2PictureBox_phath_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/Phang-Viphath");
        }
        private void guna2PictureBox_phors_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://web.facebook.com/f0ahm3wij0");
        }
        private void guna2PictureBox_dy_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://web.facebook.com/NEANGbunthandy");
        }
        private void guna2PictureBox_long_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://web.facebook.com/lay.venlong.2025");
        }
        // Tab Room
        private void ComboBox_Room()
        {
            guna2ComboBox_floor.Items.Clear();
            guna2ComboBox_floor.Items.AddRange(new string[] { "-- Select Floor --", "1", "2", "3", "4", "5" });
            guna2ComboBox_floor.SelectedIndex = 0;
            guna2ComboBox_room_type.Items.Clear();
            guna2ComboBox_room_type.Items.AddRange(new string[] { "-- Select Room Type --", "VIP", "Normal" });
            guna2ComboBox_room_type.SelectedIndex = 0;
            guna2ComboBox_bed_type.Items.Clear();
            guna2ComboBox_bed_type.Items.AddRange(new string[] { "-- Select Bed Type --", "Single", "Double", "Triple" });
            guna2ComboBox_bed_type.SelectedIndex = 0;
            guna2ComboBox_status_room.Items.Clear();
            guna2ComboBox_status_room.Items.AddRange(new string[] { "-- Select Status --", "Empty", "Booked", "Stayed", "Maintenance" });
            guna2ComboBox_status_room.SelectedIndex = 0;
        }
        private void ComboBox_Load_Room()
        {
            guna2ComboBox_load_room_all.Items.Clear();
            guna2ComboBox_load_room_all.Items.Add("-- Select Room --");

            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string query = "SELECT room_number, floor, room_type FROM room WHERE status = 'Empty' ORDER BY room_number ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string roomNumber = reader["room_number"].ToString();
                            string floor = reader["floor"].ToString();
                            string type = reader["room_type"].ToString();

                            string displayText = $"{roomNumber} - Floor {floor} - {type}";
                            guna2ComboBox_load_room_all.Items.Add(displayText);
                        }
                    }
                }
                guna2ComboBox_load_room_all.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message);
            }
        }
        private void Load_Room_Data()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    connection.Open();
                    string Select_Room = @"SELECT room_number, floor, room_type, bed_type, price_per_night, status from room ORDER BY room_number";
                    using (MySqlCommand command = new MySqlCommand(Select_Room, connection))
                    {
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            guna2DataGridView_load_data_room.DataSource = dataTable;
                            if (guna2DataGridView_load_data_room.Columns.Count > 0)
                            {
                                guna2DataGridView_load_data_room.Columns["room_number"].HeaderText = "Room Number";
                                guna2DataGridView_load_data_room.Columns["floor"].HeaderText = "Floor";
                                guna2DataGridView_load_data_room.Columns["room_type"].HeaderText = "Room Type";
                                guna2DataGridView_load_data_room.Columns["bed_type"].HeaderText = "Bed Type";
                                guna2DataGridView_load_data_room.Columns["price_per_night"].HeaderText = "Price/Night";
                                guna2DataGridView_load_data_room.Columns["status"].HeaderText = "Status";
                                guna2DataGridView_load_data_room.Columns["price_per_night"].DefaultCellStyle.Format = "C2";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error loading room data: " + ex.Message);
            }
        }
        private void guna2DataGridView_load_data_room_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (guna2DataGridView_load_data_room.Columns[e.ColumnIndex].Name == "status")
            {
                if (e.Value != null)
                {
                    string status = e.Value.ToString();
                    if (status == "Empty")
                    {
                        e.CellStyle.BackColor = Color.LightGreen;
                        e.CellStyle.ForeColor = Color.Black;
                    }
                    else if (status == "Booked")
                    {
                        e.CellStyle.BackColor = Color.LightBlue;
                        e.CellStyle.ForeColor = Color.Black;
                    }
                    else if (status == "Stayed")
                    {
                        e.CellStyle.BackColor = Color.Orange;
                        e.CellStyle.ForeColor = Color.Black;
                    }
                    else if (status == "Maintenance")
                    {
                        e.CellStyle.BackColor = Color.LightGray;
                        e.CellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }
        private void guna2Button_save_room_Click(object sender, EventArgs e)
        {
            if (Role != "Admin" && Role != "Manager")
            {
                Message_Access.Show();
                return;
            }
            string roomNumber = guna2TextBox_room_number.Text;
            string floor = guna2ComboBox_floor.Text;
            string roomType = guna2ComboBox_room_type.Text;
            string bedType = guna2ComboBox_bed_type.Text;
            string priceNight = guna2TextBox_price_night.Text;
            string status = guna2ComboBox_status_room.Text;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string checkQuery = "SELECT COUNT(*) FROM room WHERE room_number = @room_number";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@room_number", roomNumber);
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (exists > 0)
                        {
                            Message_information.Show("Room number already exists.");
                            return;
                        }
                    }

                    string insertQuery = @"INSERT INTO room (room_number, floor, room_type, bed_type, price_per_night, status)
                                            VALUES (@room_number, @floor, @room_type, @bed_type, @price_per_night, @status)";

                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@room_number", roomNumber);
                        cmd.Parameters.AddWithValue("@floor", floor);
                        cmd.Parameters.AddWithValue("@room_type", roomType);
                        cmd.Parameters.AddWithValue("@bed_type", bedType);
                        cmd.Parameters.AddWithValue("@price_per_night", priceNight);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.ExecuteNonQuery();
                    }
                }

                Message_information.Show("Room added successfully!");
                Refresh_Data();
            }
            catch (Exception ex)
            {
                Message_information.Show("Error inserting room: " + ex.Message);
            }
        }
        private void guna2DataGridView_load_data_room_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = guna2DataGridView_load_data_room.Rows[e.RowIndex];

                guna2TextBox_room_number.Text = row.Cells["room_number"].Value.ToString();
                guna2ComboBox_floor.Text = row.Cells["floor"].Value.ToString();
                guna2ComboBox_room_type.Text = row.Cells["room_type"].Value.ToString();
                guna2ComboBox_bed_type.Text = row.Cells["bed_type"].Value.ToString();
                guna2TextBox_price_night.Text = row.Cells["price_per_night"].Value.ToString();
                guna2ComboBox_status_room.Text = row.Cells["status"].Value.ToString();
            }
        }
        private void guna2Button_edit_room_Click(object sender, EventArgs e)
        {
            if (Role != "Admin" && Role != "Manager")
            {
                Message_Access.Show();
                return;
            }
            string roomNumber = guna2TextBox_room_number.Text;
            string floor = guna2ComboBox_floor.Text;
            string roomType = guna2ComboBox_room_type.Text;
            string bedType = guna2ComboBox_bed_type.Text;
            string priceNight = guna2TextBox_price_night.Text;
            string status = guna2ComboBox_status_room.Text;
            if (roomNumber == ""){Message_information.Show("Please select a room to edit.");return;}
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string updateQuery = @"UPDATE room SET floor = @floor,room_type = @room_type,price_per_night = @price_per_night,
                                            status = @status WHERE room_number = @room_number";
                    using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@floor", floor);
                        cmd.Parameters.AddWithValue("@room_type", roomType);
                        cmd.Parameters.AddWithValue("@bed_type", bedType);
                        cmd.Parameters.AddWithValue("@price_per_night", priceNight);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@room_number", roomNumber);
                        cmd.ExecuteNonQuery();
                    }
                }

                Message_information.Show("Room updated successfully!");
                Refresh_Data();
            }
            catch (Exception ex)
            {
                Message_information.Show("Error updating room: " + ex.Message);
            }
        }
        private void guna2Button_delete_room_Click(object sender, EventArgs e)
        {
            if (Role != "Admin" && Role != "Manager")
            {
                Message_Access.Show();
                return;
            }
            string roomNumber = guna2TextBox_room_number.Text;
            if (roomNumber == ""){ Message_information.Show("Please select a room to delete.");return;}
            DialogResult Delete_Room = Message_Delete.Show();
            if (Delete_Room == DialogResult.No){ return; }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    string deleteQuery = "DELETE FROM room WHERE room_number = @room_number";

                    using (MySqlCommand cmd = new MySqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@room_number", roomNumber);
                        cmd.ExecuteNonQuery();
                    }
                }
                Message_information.Show("Room deleted successfully!");
                Refresh_Data();
            }
            catch (Exception ex)
            {
                Message_information.Show("Error deleting room: " + ex.Message);
            }
        }
        private void Clear_Room()
        {
            guna2TextBox_room_number.Clear();
            guna2ComboBox_floor.SelectedIndex = 0;
            guna2ComboBox_room_type.SelectedIndex = 0;
            guna2ComboBox_bed_type.SelectedIndex = 0;
            guna2TextBox_price_night.Clear();
            guna2ComboBox_status_room.SelectedIndex = 0;
        }
        // Tab Guest
        private void ComboBox_Guest()
        {
            guna2ComboBox_gender.Items.Clear();
            guna2ComboBox_gender.Items.AddRange(new string[] { "-- Select Gender --", "Male", "Female", "Other" });
            guna2ComboBox_gender.SelectedIndex = 0;
            guna2ComboBox_status_guest.Items.Clear();
            guna2ComboBox_status_guest.Items.AddRange(new string[] { "-- Select Status --", "Active", "Inactive" });
            guna2ComboBox_status_guest.SelectedIndex = 0;
        }
        private void ComboBox_Load_Guest()
        {
            guna2ComboBox_load_guest_all.Items.Clear();
            guna2ComboBox_load_guest_all.Items.Add("-- Select Guest --");

            using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
            {
                conn.Open();
                string query = "SELECT full_name FROM guest WHERE status = 'Inactive' ORDER BY full_name ASC";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        guna2ComboBox_load_guest_all.Items.Add(reader["full_name"].ToString());
                    }
                }
            }
            guna2ComboBox_load_guest_all.SelectedIndex = 0;
        }
        private void guna2DataGridView_load_data_guest_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (guna2DataGridView_load_data_guest.Columns[e.ColumnIndex].Name == "status")
            {
                if (e.Value == null) return;
                string status = e.Value.ToString();
                if (status == "Active")
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else if (status == "Inactive")
                {
                    e.CellStyle.BackColor = Color.LightCoral;
                    e.CellStyle.ForeColor = Color.Black;
                }
            }
        }
        private void Load_Guest_Data()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    connection.Open();
                    string query = @"SELECT id_number,full_name, gender, phone,email,status FROM guest ORDER BY full_name";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            guna2DataGridView_load_data_guest.DataSource = dataTable;
                            if (guna2DataGridView_load_data_guest.Columns.Count > 0)
                            {
                                guna2DataGridView_load_data_guest.Columns["id_number"].HeaderText = "ID Number";
                                guna2DataGridView_load_data_guest.Columns["full_name"].HeaderText = "Full Name";
                                guna2DataGridView_load_data_guest.Columns["gender"].HeaderText = "Gender";
                                guna2DataGridView_load_data_guest.Columns["phone"].HeaderText = "Phone";
                                guna2DataGridView_load_data_guest.Columns["email"].HeaderText = "Email";
                                guna2DataGridView_load_data_guest.Columns["status"].HeaderText = "Status";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error loading guest data: " + ex.Message);
            }
        }
        private void guna2Button_save_guest_Click(object sender, EventArgs e)
        {
            if (Role != "Admin" && Role != "Manager" && Role != "Cashier")
            {
                Message_Access.Show();
                return;
            }
            string idNumber = guna2TextBox_id_number.Text;
            string fullName = guna2TextBox_full_name.Text;
            string gender = guna2ComboBox_gender.Text;
            string phone = guna2TextBox_phone.Text;
            string email = guna2TextBox_email.Text;
            string status = guna2ComboBox_status_guest.Text;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string checkQuery = "SELECT COUNT(*) FROM guest WHERE id_number = @id_number";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@id_number", idNumber);
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (exists > 0)
                        {
                            Message_information.Show("ID number already exists.");
                            return;
                        }
                    }

                    string insertQuery = @"INSERT INTO guest (id_number, full_name, gender, phone, email, status)
                                        VALUES (@id_number, @full_name, @gender, @phone, @email, @status)";
                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_number", idNumber);
                        cmd.Parameters.AddWithValue("@full_name", fullName);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.ExecuteNonQuery();
                    }
                }
                Message_information.Show("Guest added successfully!");
                Refresh_Data();
            }
            catch (Exception ex)
            {
                Message_information.Show("Error inserting guest: " + ex.Message);
            }
        }
        private void guna2DataGridView_load_data_guest_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = guna2DataGridView_load_data_guest.Rows[e.RowIndex];
            guna2TextBox_id_number.Text = row.Cells["id_number"].Value.ToString();
            guna2TextBox_full_name.Text = row.Cells["full_name"].Value.ToString();
            guna2ComboBox_gender.Text = row.Cells["gender"].Value.ToString();
            guna2TextBox_phone.Text = row.Cells["phone"].Value.ToString();
            guna2TextBox_email.Text = row.Cells["email"].Value.ToString();
            guna2ComboBox_status_guest.Text = row.Cells["status"].Value.ToString();
        }
        private void guna2Button_edit_guest_Click(object sender, EventArgs e)
        {
            if (Role != "Admin" && Role != "Manager" && Role != "Cashier")
            {
                Message_Access.Show();
                return;
            }
            string idNumber = guna2TextBox_id_number.Text;
            string fullName = guna2TextBox_full_name.Text;
            string gender = guna2ComboBox_gender.Text;
            string phone = guna2TextBox_phone.Text;
            string email = guna2TextBox_email.Text;
            string status = guna2ComboBox_status_guest.Text;
            if (idNumber == "") { Message_information.Show("Please select a guest to edit."); return; }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string updateQuery = @"UPDATE guest SET full_name = @full_name,gender = @gender,phone = @phone,
                                        email = @email,status = @status WHERE id_number = @id_number";
                    using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@full_name", fullName);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@id_number", idNumber);
                        cmd.ExecuteNonQuery();
                    }
                }
                Message_information.Show("Guest updated successfully!");
                Refresh_Data();
            }
            catch (Exception ex)
            {
                Message_information.Show("Error updating guest: " + ex.Message);
            }
        }
        private void guna2Button_delete_guest_Click(object sender, EventArgs e)
        {
            if (Role != "Admin" && Role != "Manager")
            {
                Message_Access.Show();
                return;
            }
            string idNumber = guna2TextBox_id_number.Text;
            if (idNumber == "") { Message_information.Show("Please select a guest to delete."); return; }
            DialogResult Delete_Guest = Message_Delete.Show();
            if (Delete_Guest == DialogResult.No) { return; }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string deleteQuery = "DELETE FROM guest WHERE id_number = @id_number";
                    using (MySqlCommand cmd = new MySqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_number", idNumber);
                        cmd.ExecuteNonQuery();
                    }
                }
                Message_information.Show("Guest deleted successfully!");
                Refresh_Data();
            }
            catch (Exception ex)
            {
                Message_information.Show("Error deleting guest: " + ex.Message);
            }
        }
        private void Clear_Guest()
        {
            guna2TextBox_id_number.Clear();
            guna2TextBox_full_name.Clear();
            guna2ComboBox_gender.SelectedIndex = 0;
            guna2TextBox_phone.Clear();
            guna2TextBox_email.Clear();
            guna2ComboBox_status_guest.SelectedIndex = 0;
        }
        // Tab Booking
        private void ComboBox_Booking()
        {
            guna2ComboBox_status_booking.Items.Clear();
            guna2ComboBox_status_booking.Items.AddRange(new string[] { "-- Select Status --", "Confirmed", "Cancelled" });
            guna2ComboBox_status_booking.SelectedIndex = 0;
        }
        private void Load_Booking_Data()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    connection.Open();
                    string query = @" SELECT g.full_name,r.room_number,b.check_in_date,b.check_out_date,b.total_amount,b.status
                        FROM booking b INNER JOIN guest g ON b.guest_id = g.guest_id INNER JOIN room r ON b.room_id = r.room_id
                        ORDER BY b.check_in_date DESC";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            guna2DataGridView_load_data_booking.DataSource = dataTable;
                            if (guna2DataGridView_load_data_booking.Columns.Count > 0)
                            {
                                guna2DataGridView_load_data_booking.Columns["full_name"].HeaderText = "Guest Name";
                                guna2DataGridView_load_data_booking.Columns["room_number"].HeaderText = "Room Number";
                                guna2DataGridView_load_data_booking.Columns["check_in_date"].HeaderText = "Check In";
                                guna2DataGridView_load_data_booking.Columns["check_out_date"].HeaderText = "Check Out";
                                guna2DataGridView_load_data_booking.Columns["total_amount"].HeaderText = "Total Amount";
                                guna2DataGridView_load_data_booking.Columns["status"].HeaderText = "Status";
                                guna2DataGridView_load_data_booking.Columns["check_in_date"].DefaultCellStyle.Format = "yyyy-MM-dd";
                                guna2DataGridView_load_data_booking.Columns["check_out_date"].DefaultCellStyle.Format = "yyyy-MM-dd";
                                guna2DataGridView_load_data_booking.Columns["total_amount"].DefaultCellStyle.Format = "C2";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error loading booking data: " + ex.Message);
            }
        }
        private void guna2DataGridView_load_data_booking_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                isLoadingFromGrid = true;
                try
                {
                    DataGridViewRow row = guna2DataGridView_load_data_booking.Rows[e.RowIndex];

                    //guna2ComboBox_load_guest_all.Text = row.Cells["full_name"].Value?.ToString();
                    //guna2ComboBox_load_room_all.Text = row.Cells["room_number"].Value?.ToString();
                    guna2DateTimePicker_check_in.Value = Convert.ToDateTime(row.Cells["check_in_date"].Value);
                    guna2DateTimePicker_check_out.Value = Convert.ToDateTime(row.Cells["check_out_date"].Value);
                    guna2ComboBox_status_booking.Text = row.Cells["status"].Value?.ToString();
                    decimal totalAmount = Convert.ToDecimal(row.Cells["total_amount"].Value);
                    guna2TextBox_load_calculate.Text = totalAmount.ToString("F2");
                }
                finally
                {
                    isLoadingFromGrid = false;
                }
            }
        }
        private void guna2DateTimePicker_check_out_ValueChanged(object sender, EventArgs e)
        {
            if (!isLoadingFromGrid)
            {
                Auto_Calculate_Total();
            }
        }
        private void Auto_Calculate_Total()
        {
            try
            {
                if (guna2ComboBox_load_room_all.SelectedIndex > 0 &&
                    guna2DateTimePicker_check_in.Value != null &&
                    guna2DateTimePicker_check_out.Value != null)
                {
                    DateTime checkIn = guna2DateTimePicker_check_in.Value.Date;
                    DateTime checkOut = guna2DateTimePicker_check_out.Value.Date;

                    if (checkOut > checkIn)
                    {
                        string selectedText = guna2ComboBox_load_room_all.Text;
                        string selectedRoom = selectedText.Split(' ')[0];

                        decimal pricePerNight = 0;

                        using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                        {
                            conn.Open();
                            string query = "SELECT price_per_night FROM room WHERE room_number = @room_number";
                            using (MySqlCommand cmd = new MySqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@room_number", selectedRoom);
                                object result = cmd.ExecuteScalar();
                                if (result != null)
                                {
                                    pricePerNight = Convert.ToDecimal(result);

                                    int nights = (checkOut - checkIn).Days;
                                    decimal total = pricePerNight * nights;
                                    guna2TextBox_load_calculate.Text = total.ToString("F2");
                                }
                                else
                                {
                                    guna2TextBox_load_calculate.Text = "0.00";
                                }
                            }
                        }
                    }
                    else
                    {
                        guna2TextBox_load_calculate.Text = "0.00";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Auto-calculation error: " + ex.Message);
            }
        }
        private void guna2DataGridView_load_data_booking_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (guna2DataGridView_load_data_booking.Columns[e.ColumnIndex].Name == "status")
            {
                if (e.Value == null) return;
                string status = e.Value.ToString();
                if (status == "Confirmed")
                {
                    e.CellStyle.BackColor = Color.LightBlue;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else if (status == "Cancelled")
                {
                    e.CellStyle.BackColor = Color.IndianRed;
                    e.CellStyle.ForeColor = Color.White;
                }
            }
        }
        private void guna2Button_save_booking_Click(object sender, EventArgs e)
        {
            if (Role != "Admin" && Role != "Manager" && Role != "Cashier")
            {
                Message_Access.Show();
                return;
            }
            if (!decimal.TryParse(guna2TextBox_load_calculate.Text, out decimal totalAmount) || totalAmount <= 0)
            {
                Message_information.Show("Invalid total amount. Please calculate again.");
                return;
            }

            if (guna2ComboBox_load_guest_all.SelectedIndex <= 0 || guna2ComboBox_load_room_all.SelectedIndex <= 0)
            {
                Message_information.Show("Please select guest and room.");
                return;
            }

            string guestName = guna2ComboBox_load_guest_all.Text;
            string roomNumber = guna2ComboBox_load_room_all.Text.Split(' ')[0];
            DateTime checkIn = guna2DateTimePicker_check_in.Value.Date;
            DateTime checkOut = guna2DateTimePicker_check_out.Value.Date;
            string status = guna2ComboBox_status_booking.Text;

            if (checkOut <= checkIn)
            {
                Message_information.Show("Check-out date must be after check-in date.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    // Get guest ID
                    int guestId = Convert.ToInt32(new MySqlCommand(
                        "SELECT guest_id FROM guest WHERE full_name=@name", conn)
                    {
                        Parameters = { new MySqlParameter("@name", guestName) }
                    }.ExecuteScalar() ?? 0);

                    if (guestId == 0)
                    {
                        Message_information.Show("Guest not found.");
                        return;
                    }

                    // Get room ID
                    int roomId = Convert.ToInt32(new MySqlCommand(
                        "SELECT room_id FROM room WHERE room_number=@room AND status='Empty'", conn)
                    {
                        Parameters = { new MySqlParameter("@room", roomNumber) }
                    }.ExecuteScalar() ?? 0);

                    if (roomId == 0)
                    {
                        Message_information.Show("Selected room is no longer available.");
                        return;
                    }

                    // Insert booking
                    new MySqlCommand(
                        @"INSERT INTO booking (guest_id, room_id, check_in_date, check_out_date, total_amount, status) 
                  VALUES (@guest, @room, @checkin, @checkout, @total, @status)", conn)
                    {
                        Parameters =
                {
                    new MySqlParameter("@guest", guestId),
                    new MySqlParameter("@room", roomId),
                    new MySqlParameter("@checkin", checkIn),
                    new MySqlParameter("@checkout", checkOut),
                    new MySqlParameter("@total", totalAmount),
                    new MySqlParameter("@status", status)
                }
                    }.ExecuteNonQuery();

                    //new MySqlCommand("UPDATE room SET status='Booked' WHERE room_id=@room", conn)
                    //{
                    //    Parameters = { new MySqlParameter("@room", roomId) }
                    //}.ExecuteNonQuery();

                    new MySqlCommand("UPDATE guest SET status='Active' WHERE guest_id=@guest", conn)
                    {
                        Parameters = { new MySqlParameter("@guest", guestId) }
                    }.ExecuteNonQuery();
                }

                Message_information.Show("Booking saved successfully!");
                Refresh_Data();
            }
            catch (Exception ex)
            {
                Message_information.Show("Error saving booking: " + ex.Message);
            }
        }
        private void guna2Button_edit_booking_Click(object sender, EventArgs e)
        {
            if (Role != "Admin" && Role != "Manager" && Role != "Cashier")
            {
                Message_Access.Show();
                return;
            }
            if (guna2DataGridView_load_data_booking.SelectedRows.Count == 0)
            {
                Message_information.Show("Please select a booking to edit.");
                return;
            }

            DataGridViewRow row = guna2DataGridView_load_data_booking.SelectedRows[0];
            string guestName = row.Cells["full_name"].Value?.ToString();
            string roomNumber = row.Cells["room_number"].Value?.ToString()?.Split(' ')[0];

            if (string.IsNullOrEmpty(guestName) || string.IsNullOrEmpty(roomNumber))
            {
                Message_information.Show("Invalid booking selected.");
                return;
            }

            DateTime newCheckIn = guna2DateTimePicker_check_in.Value.Date;
            DateTime newCheckOut = guna2DateTimePicker_check_out.Value.Date;

            if (newCheckOut <= newCheckIn)
            {
                Message_information.Show("Check-out date must be after check-in date.");
                return;
            }

            if (!decimal.TryParse(guna2TextBox_load_calculate.Text, out decimal totalAmount) || totalAmount <= 0)
            {
                Message_information.Show("Invalid total amount. Please calculate again.");
                return;
            }

            string newStatus = guna2ComboBox_status_booking.Text;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    // Get booking, guest, room IDs
                    using (MySqlCommand cmd = new MySqlCommand(
                        @"SELECT b.booking_id, b.guest_id, b.room_id FROM booking b
                  INNER JOIN guest g ON b.guest_id = g.guest_id
                  INNER JOIN room r ON b.room_id = r.room_id
                  WHERE g.full_name=@guest AND r.room_number=@room", conn))
                    {
                        cmd.Parameters.AddWithValue("@guest", guestName);
                        cmd.Parameters.AddWithValue("@room", roomNumber);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                Message_information.Show("Cannot find selected booking.");
                                return;
                            }

                            int bookingId = reader.GetInt32("booking_id");
                            int guestId = reader.GetInt32("guest_id");
                            int roomId = reader.GetInt32("room_id");

                            reader.Close();

                            // Update booking
                            new MySqlCommand(
                                @"UPDATE booking SET check_in_date=@checkin, check_out_date=@checkout,
                          total_amount=@total, status=@status WHERE booking_id=@bookingId", conn)
                            {
                                Parameters =
                        {
                            new MySqlParameter("@checkin", newCheckIn),
                            new MySqlParameter("@checkout", newCheckOut),
                            new MySqlParameter("@total", totalAmount),
                            new MySqlParameter("@status", newStatus),
                            new MySqlParameter("@bookingId", bookingId)
                        }
                            }.ExecuteNonQuery();

                            // Update room status
                            string roomStatus = (newStatus == "Cancelled") ? "Empty" : "Booked";
                            new MySqlCommand("UPDATE room SET status=@status WHERE room_id=@roomId", conn)
                            {
                                Parameters =
                        {
                            new MySqlParameter("@status", roomStatus),
                            new MySqlParameter("@roomId", roomId)
                        }
                            }.ExecuteNonQuery();

                            // Update guest status
                            if (newStatus == "Cancelled")
                            {
                                new MySqlCommand(
                                    @"UPDATE guest SET status='Inactive' WHERE guest_id=@guestId 
                              AND NOT EXISTS (SELECT 1 FROM booking WHERE guest_id=@guestId AND status='Confirmed')", conn)
                                { Parameters = { new MySqlParameter("@guestId", guestId) } }.ExecuteNonQuery();
                            }
                            else
                            {
                                new MySqlCommand("UPDATE guest SET status='Active' WHERE guest_id=@guestId", conn)
                                { Parameters = { new MySqlParameter("@guestId", guestId) } }.ExecuteNonQuery();
                            }
                        }
                    }
                }

                Message_information.Show("Booking updated successfully!");
                Refresh_Data();
            }
            catch (Exception ex)
            {
                Message_information.Show("Error updating booking: " + ex.Message);
            }
        }
        private void guna2Button_delete_booking_Click(object sender, EventArgs e)
        {
            if (Role != "Admin" && Role != "Manager")
            {
                Message_Access.Show();
                return;
            }
            if (guna2DataGridView_load_data_booking.SelectedRows.Count == 0) return;

            if (Message_Delete.Show() != DialogResult.Yes) return;

            DataGridViewRow row = guna2DataGridView_load_data_booking.SelectedRows[0];
            string guestName = row.Cells["full_name"].Value?.ToString();
            string roomNumber = row.Cells["room_number"].Value?.ToString()?.Split(' ')[0];

            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    // Get booking IDs
                    using (var cmd = new MySqlCommand(
                        @"SELECT b.booking_id, b.guest_id, b.room_id FROM booking b
                  INNER JOIN guest g ON b.guest_id = g.guest_id
                  INNER JOIN room r ON b.room_id = r.room_id
                  WHERE g.full_name=@guest AND r.room_number=@room", conn))
                    {
                        cmd.Parameters.AddWithValue("@guest", guestName);
                        cmd.Parameters.AddWithValue("@room", roomNumber);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                Message_information.Show("Cannot find selected booking.");
                                return;
                            }

                            int bookingId = reader.GetInt32("booking_id");
                            int guestId = reader.GetInt32("guest_id");
                            int roomId = reader.GetInt32("room_id");

                            reader.Close();

                            // Delete booking
                            new MySqlCommand("DELETE FROM booking WHERE booking_id=@id", conn)
                            { Parameters = { new MySqlParameter("@id", bookingId) } }.ExecuteNonQuery();

                            // Update room
                            new MySqlCommand("UPDATE room SET status='Empty' WHERE room_id=@roomId", conn)
                            { Parameters = { new MySqlParameter("@roomId", roomId) } }.ExecuteNonQuery();

                            // Update guest
                            new MySqlCommand(
                                @"UPDATE guest SET status='Inactive' WHERE guest_id=@guestId 
                          AND NOT EXISTS (SELECT 1 FROM booking WHERE guest_id=@guestId AND status='Confirmed')", conn)
                            { Parameters = { new MySqlParameter("@guestId", guestId) } }.ExecuteNonQuery();
                        }
                    }
                }

                Message_information.Show("Booking deleted successfully. Room is now available.");
                Refresh_Data();
            }
            catch (Exception ex)
            {
                Message_information.Show("Error deleting booking: " + ex.Message);
            }
        }
        private void Clear_Booking()
        {
            guna2ComboBox_load_guest_all.SelectedIndex = 0;
            guna2ComboBox_load_room_all.SelectedIndex = 0;
            guna2DateTimePicker_check_in.Value = DateTime.Now;
            guna2DateTimePicker_check_out.Value = DateTime.Now.AddDays(1);
            guna2TextBox_load_calculate.Clear();
            guna2ComboBox_status_booking.SelectedIndex = 0;
        }
        // Tab Payment
        private void ComboBox_Payment()
        {
            guna2ComboBox_payment_method.Items.Clear();
            guna2ComboBox_payment_method.Items.AddRange(new string[] { "-- Select Payment Method --", "Cash", "Credit Card", "Mobile Payment" });
            guna2ComboBox_payment_method.SelectedIndex = 0;
        }
        private void Combobox_Payment_Status()
        {
            guna2ComboBox_payment_status.Items.Clear();
            guna2ComboBox_payment_status.Items.AddRange(new string[] { "-- Select Payment Status --", "Completed", "Failed" });
            guna2ComboBox_payment_status.SelectedIndex = 0;
        }
        private void ComboBox_Load_Booking_For_Payment()
        {
            guna2ComboBox_load_booking_payment.Items.Clear();
            guna2ComboBox_load_booking_payment.Items.Add("-- Select Booking --");

            using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
            {
                conn.Open();

                string query = @"SELECT g.full_name, r.room_number, b.check_in_date, b.check_out_date, b.created_date
                FROM booking b 
                INNER JOIN guest g ON b.guest_id = g.guest_id 
                INNER JOIN room r ON b.room_id = r.room_id
                WHERE b.status = 'Confirmed'
                ORDER BY b.created_date DESC
                LIMIT 3";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string bookingDisplay = $"{reader["full_name"]}";
                        guna2ComboBox_load_booking_payment.Items.Add(bookingDisplay);
                    }
                }
            }

            guna2ComboBox_load_booking_payment.SelectedIndex = 0;
        }
        private void Load_Payment_Data()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    connection.Open();
                    string query = @" SELECT p.payment_id, g.full_name, r.room_number, b.check_in_date, b.check_out_date, p.amount, p.method, p.status, p.payment_date
                        FROM payment p 
                        INNER JOIN booking b ON p.booking_id = b.booking_id
                        INNER JOIN guest g ON b.guest_id = g.guest_id 
                        INNER JOIN room r ON b.room_id = r.room_id
                        ORDER BY p.payment_date DESC";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            guna2DataGridView_load_data_payment.DataSource = dataTable;
                            if (guna2DataGridView_load_data_payment.Columns.Count > 0)
                            {
                                if (guna2DataGridView_load_data_payment.Columns.Contains("payment_id"))
                                {
                                    guna2DataGridView_load_data_payment.Columns["payment_id"].Visible = false;
                                }
                                guna2DataGridView_load_data_payment.Columns["full_name"].HeaderText = "Guest Name";
                                guna2DataGridView_load_data_payment.Columns["room_number"].HeaderText = "Room Number";
                                guna2DataGridView_load_data_payment.Columns["check_in_date"].HeaderText = "Check In";
                                guna2DataGridView_load_data_payment.Columns["check_out_date"].HeaderText = "Check Out";
                                guna2DataGridView_load_data_payment.Columns["amount"].HeaderText = "Amount Paid";
                                guna2DataGridView_load_data_payment.Columns["method"].HeaderText = "Payment Method";
                                guna2DataGridView_load_data_payment.Columns["status"].HeaderText = "Payment Status";
                                guna2DataGridView_load_data_payment.Columns["payment_date"].HeaderText = "Payment Date";
                                guna2DataGridView_load_data_payment.Columns["check_in_date"].DefaultCellStyle.Format = "yyyy-MM-dd";
                                guna2DataGridView_load_data_payment.Columns["check_out_date"].DefaultCellStyle.Format = "yyyy-MM-dd";
                                guna2DataGridView_load_data_payment.Columns["payment_date"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                                guna2DataGridView_load_data_payment.Columns["amount"].DefaultCellStyle.Format = "C2";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error loading payment data: " + ex.Message);
            }
        }
        private void guna2DataGridView_load_data_payment_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (guna2DataGridView_load_data_payment.Columns[e.ColumnIndex].Name == "status")
            {
                if(e.Value != null)
                {
                    string status = e.Value.ToString();
                    if (status == "Completed")
                    {
                        e.CellStyle.BackColor = Color.LightGreen;
                        e.CellStyle.ForeColor = Color.Black;
                    }
                    else if (status == "Failed")
                    {
                        e.CellStyle.BackColor = Color.IndianRed;
                        e.CellStyle.ForeColor = Color.White;
                    }
                }
            }
        }
        private void guna2ComboBox_load_booking_payment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (guna2ComboBox_load_booking_payment.SelectedIndex <= 0) return;
            string selectedBooking = guna2ComboBox_load_booking_payment.Text;
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string query = @"SELECT b.total_amount 
                                    FROM booking b 
                                    INNER JOIN guest g ON b.guest_id = g.guest_id 
                                    WHERE g.full_name = @name AND b.status = 'Confirmed'";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", selectedBooking);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            decimal totalAmount = Convert.ToDecimal(result);
                            guna2TextBox_load_data_amount.Text = totalAmount.ToString("F2");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error loading payment amount: " + ex.Message);
            }
        }
        private void guna2Button_save_payment_Click(object sender, EventArgs e)
        {
            if (Role != "Admin" && Role != "Manager" && Role != "Cashier")
            {
                Message_Access.Show();
                return;
            }
            if (guna2ComboBox_load_booking_payment.SelectedIndex <= 0)
            {
                Message_information.Show("Please select a booking for payment.");
                return;
            }
            string selectedBooking = guna2ComboBox_load_booking_payment.Text;
            string paymentMethod = guna2ComboBox_payment_method.Text;
            string paymentStatus = guna2ComboBox_payment_status.Text;
            string amountPaid = guna2TextBox_load_data_amount.Text;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    int bookingId = 0;
                    using (MySqlCommand cmd = new MySqlCommand(@"SELECT b.booking_id FROM booking b 
                        INNER JOIN guest g ON b.guest_id = g.guest_id 
                        WHERE g.full_name = @name AND b.status = 'Confirmed'", conn))
                    {
                        cmd.Parameters.AddWithValue("@name", selectedBooking);
                        object result = cmd.ExecuteScalar();
                        if (result == null)
                        {
                            Message_information.Show("Booking not found for payment.");
                            return;
                        }
                        bookingId = Convert.ToInt32(result);
                    }
                    string insertQuery = @"INSERT INTO payment (booking_id,payment_date, amount, method, status)
                                        VALUES (@bookingId, @date, @amount, @method, @status)";
                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@bookingId", bookingId);
                        cmd.Parameters.AddWithValue("@date", DateTime.Now);
                        cmd.Parameters.AddWithValue("@amount", amountPaid);
                        cmd.Parameters.AddWithValue("@method", paymentMethod);
                        cmd.Parameters.AddWithValue("@status", paymentStatus);
                        cmd.ExecuteNonQuery();
                    }
                }
                Message_information.Show("Payment recorded successfully!");
                Refresh_Data();
            }
            catch (Exception ex)
            {
                Message_information.Show("Error recording payment: " + ex.Message);
            }
        }
        private void guna2DataGridView_load_data_payment_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                var row = guna2DataGridView_load_data_payment.Rows[e.RowIndex];

                // Get payment ID
                if (row.Cells["payment_id"]?.Value != null && int.TryParse(row.Cells["payment_id"].Value.ToString(), out int pid))
                {
                    selectedPaymentId = pid;
                }
                else
                {
                    selectedPaymentId = -1;
                    Message_information.Show("Cannot identify payment ID.");
                    return;
                }

                // Rest of your existing code...
                string guestName = row.Cells["full_name"]?.Value?.ToString() ?? "";
                int idx = guna2ComboBox_load_booking_payment.FindStringExact(guestName);
                if (idx >= 0)
                    guna2ComboBox_load_booking_payment.SelectedIndex = idx;

                if (row.Cells["amount"]?.Value != null && decimal.TryParse(row.Cells["amount"].Value.ToString(), out decimal amt))
                {
                    guna2TextBox_load_data_amount.Text = amt.ToString("F2");
                }

                string method = row.Cells["method"]?.Value?.ToString() ?? "";
                int mIdx = guna2ComboBox_payment_method.FindStringExact(method);
                guna2ComboBox_payment_method.SelectedIndex = mIdx >= 0 ? mIdx : 0;

                string status = row.Cells["status"]?.Value?.ToString() ?? "";
                int sIdx = guna2ComboBox_payment_status.FindStringExact(status);
                guna2ComboBox_payment_status.SelectedIndex = sIdx >= 0 ? sIdx : 0;

                if (row.Cells["payment_date"]?.Value != null &&
                    DateTime.TryParse(row.Cells["payment_date"].Value.ToString(), out DateTime dt))
                {
                    guna2DateTimePicker_payment_date.Value = dt;
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error selecting payment record:\n" + ex.Message);
            }
        }
        private void guna2Button_payment_edit_Click(object sender, EventArgs e)
        {
            if (Role != "Admin" && Role != "Manager" && Role != "Cashier")
            {
                Message_Access.Show();
                return;
            }
            decimal amount = 0;
            int bookingId = 0, guestId = 0, roomId = 0;
            string oldPaymentStatus = "";

            // Validate amount input
            if (!decimal.TryParse(guna2TextBox_load_data_amount.Text, out amount) || amount <= 0)
            {
                Message_information.Show("Please enter a valid positive amount.");
                return;
            }

            // Validate selected payment record
            if (selectedPaymentId <= 0)
            {
                Message_information.Show("Please select a payment record to edit.");
                return;
            }

            string newStatus = guna2ComboBox_payment_status.Text;
            string newMethod = guna2ComboBox_payment_method.Text;
            DateTime newDate = guna2DateTimePicker_payment_date.Value;

            try
            {
                using (var conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    // Start SQL Transaction
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Get related booking, guest, room info
                            string getInfoSql = @"
                        SELECT 
                            p.booking_id,
                            p.status AS old_status,
                            b.guest_id,
                            b.room_id
                        FROM payment p
                        INNER JOIN booking b ON p.booking_id = b.booking_id
                        WHERE p.payment_id = @paymentId";

                            using (var cmd = new MySqlCommand(getInfoSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@paymentId", selectedPaymentId);
                                using (var r = cmd.ExecuteReader())
                                {
                                    if (!r.Read()) throw new Exception("Payment record not found.");

                                    bookingId = Convert.ToInt32(r["booking_id"]);
                                    oldPaymentStatus = r["old_status"].ToString();
                                    guestId = Convert.ToInt32(r["guest_id"]);
                                    roomId = Convert.ToInt32(r["room_id"]);
                                }
                            }

                            if (bookingId == 0) throw new Exception("Associated booking not found.");

                            // Update payment record
                            string updatePaymentSql = @"
                        UPDATE payment 
                        SET amount = @amount,
                            method = @method,
                            status = @status,
                            payment_date = @date
                        WHERE payment_id = @paymentId";

                            using (var cmd = new MySqlCommand(updatePaymentSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@paymentId", selectedPaymentId);
                                cmd.Parameters.AddWithValue("@amount", amount);
                                cmd.Parameters.AddWithValue("@method", newMethod);
                                cmd.Parameters.AddWithValue("@status", newStatus);
                                cmd.Parameters.AddWithValue("@date", newDate);

                                if (cmd.ExecuteNonQuery() == 0)
                                    throw new Exception("Failed to update payment.");
                            }

                            // Map status for related tables
                            string bookingStatus = "";
                            string roomStatus = "";
                            string guestStatus = "";

                            switch (newStatus)
                            {
                                case "Completed":
                                    bookingStatus = "Confirmed";
                                    roomStatus = "Booked";
                                    guestStatus = "Active";
                                    break;

                                case "Failed":
                                    bookingStatus = "Cancelled";
                                    roomStatus = "Empty";
                                    guestStatus = "Inactive";
                                    break;

                                case "Refunded":
                                    bookingStatus = "Refunded";
                                    roomStatus = "Empty";
                                    guestStatus = "Inactive";
                                    break;

                                case "Processing":
                                case "Pending":
                                    bookingStatus = "Pending";
                                    roomStatus = "Reserved";
                                    guestStatus = "Pending";
                                    break;

                                default:
                                    bookingStatus = "Pending";
                                    roomStatus = "Reserved";
                                    guestStatus = "Pending";
                                    break;
                            }

                            bool statusChanged = oldPaymentStatus != newStatus;

                            if (statusChanged)
                            {
                                using (var cmd = new MySqlCommand("UPDATE booking SET status=@s WHERE booking_id=@id", conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@s", bookingStatus);
                                    cmd.Parameters.AddWithValue("@id", bookingId);
                                    cmd.ExecuteNonQuery();
                                }

                                using (var cmd = new MySqlCommand("UPDATE room SET status=@s WHERE room_id=@id", conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@s", roomStatus);
                                    cmd.Parameters.AddWithValue("@id", roomId);
                                    cmd.ExecuteNonQuery();
                                }

                                using (var cmd = new MySqlCommand("UPDATE guest SET status=@s WHERE guest_id=@id", conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@s", guestStatus);
                                    cmd.Parameters.AddWithValue("@id", guestId);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            transaction.Commit();
                            string msg = $"Payment updated successfully!\nAmount: {amount:C}\nMethod: {newMethod}\nStatus: {newStatus}";

                            if (statusChanged)
                            {
                                msg += "\n\nRelated records updated:";
                                msg += $"\n• Booking status: {bookingStatus}";
                                msg += $"\n• Room status: {roomStatus}";
                                msg += $"\n• Guest status: {guestStatus}";
                            }

                            Message_information.Show(msg);
                            Refresh_Data();
                            selectedPaymentId = -1;
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error updating payment: " + ex.Message);
            }
        }
        private void Clear_Payment()
        {
            guna2ComboBox_load_booking_payment.SelectedIndex = 0;
            guna2ComboBox_payment_method.SelectedIndex = 0;
            guna2ComboBox_payment_status.SelectedIndex = 0;
            guna2TextBox_load_data_amount.Clear();
        }
        // 1. Invoice button click handler
        private void guna2Button_invoice_Click(object sender, EventArgs e)
        {
            if (Role != "Admin" && Role != "Manager" && Role != "Cashier")
            {
                Message_Access.Show();
                return;
            }
            DataGridViewRow selectedRow = null;

            if (guna2DataGridView_load_data_payment.SelectedRows.Count > 0)
            {
                selectedRow = guna2DataGridView_load_data_payment.SelectedRows[0];
            }
            else if (guna2DataGridView_load_data_payment.CurrentRow != null)
            {
                selectedRow = guna2DataGridView_load_data_payment.CurrentRow;
            }

            if (selectedRow == null)
            {
                Message_information.Show("Please select a payment record by clicking on a row in the payment list.");
                return;
            }

            try
            {
                string paymentId = selectedRow.Cells["payment_id"].Value?.ToString();

                if (string.IsNullOrEmpty(paymentId))
                {
                    if (selectedRow.Cells.Count > 0 && selectedRow.Cells[0].Value != null)
                    {
                        paymentId = selectedRow.Cells[0].Value.ToString();
                    }
                    else
                    {
                        Message_information.Show("Cannot identify payment ID from selected record.");
                        return;
                    }
                }

                string guestName = selectedRow.Cells["full_name"].Value?.ToString();
                string roomNumber = selectedRow.Cells["room_number"].Value?.ToString();
                PaymentInvoiceDetails invoiceDetails = Get_Payment_Invoice_Details(paymentId);

                if (invoiceDetails != null)
                {
                    using (SaveFileDialog saveFile = new SaveFileDialog())
                    {
                        saveFile.Title = "Save Payment Invoice PDF";
                        saveFile.Filter = "PDF Files (*.pdf)|*.pdf";
                        saveFile.FileName = $"Payment_Invoice_{invoiceDetails.PaymentId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                        if (saveFile.ShowDialog() == DialogResult.OK)
                        {
                            string filePath = saveFile.FileName;
                            Generate_Payment_Invoice_PDF(invoiceDetails, filePath);
                            Message_information.Show($"Payment invoice generated successfully!\nSaved to: {filePath}");

                            DialogResult openResult = Message_Open.Show();

                            if (openResult == DialogResult.Yes)
                            {
                                try
                                {
                                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                                    {
                                        FileName = filePath,
                                        UseShellExecute = true
                                    });
                                }
                                catch (Exception ex)
                                {
                                    Message_information.Show("Cannot open PDF: " + ex.Message);
                                }
                            }
                        }
                    }
                }
                else
                {
                    Message_information.Show("Could not retrieve payment details for invoice.");
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error generating payment invoice: " + ex.Message);
            }
        }
        public class PaymentInvoiceDetails
        {
            public string PaymentId { get; set; }
            public string InvoiceNumber { get; set; }
            public DateTime InvoiceDate { get; set; }

            // Guest Information
            public string GuestName { get; set; }
            public string GuestPhone { get; set; }
            public string GuestEmail { get; set; }
            public string GuestIdNumber { get; set; }
            public string GuestAddress { get; set; }

            // Room Information
            public string RoomNumber { get; set; }
            public string RoomType { get; set; }
            public string Floor { get; set; }
            public string BedType { get; set; }
            public decimal RoomPrice { get; set; }

            // Booking Information
            public string BookingId { get; set; }
            public DateTime CheckInDate { get; set; }
            public DateTime CheckOutDate { get; set; }
            public int Nights { get; set; }
            public decimal TotalRoomCharge { get; set; }

            // Payment Information
            public decimal AmountPaid { get; set; }
            public string PaymentMethod { get; set; }
            public string PaymentStatus { get; set; }
            public DateTime PaymentDate { get; set; }
            public string TransactionReference { get; set; }

            // Additional Charges
            public decimal TaxAmount { get; set; }
            public decimal ServiceCharge { get; set; }
            public decimal Discount { get; set; }
            public decimal GrandTotal { get; set; }

            // Hotel Information
            public string HotelName { get; set; }
            public string HotelAddress { get; set; }
            public string HotelPhone { get; set; }
            public string HotelEmail { get; set; }
            public string HotelTaxId { get; set; }
        }

        // 3. Method to get payment invoice details from database
        private PaymentInvoiceDetails Get_Payment_Invoice_Details(string paymentId)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    -- Payment Details
                    p.payment_id,
                    p.amount,
                    p.method,
                    p.status,
                    p.payment_date,
                    
                    -- Booking Details
                    b.booking_id,
                    b.check_in_date,
                    b.check_out_date,
                    b.total_amount,
                    b.tax_amount,
                    b.service_charge,
                    b.discount,
                    b.grand_total,
                    
                    -- Guest Details
                    g.full_name,
                    g.phone,
                    g.email,
                    g.id_number,
                    g.address,
                    
                    -- Room Details
                    r.room_number,
                    r.room_type,
                    r.floor,
                    r.bed_type,
                    r.price_per_night,
                    
                    -- Hotel Details (from settings or separate table)
                    h.hotel_name,
                    h.address as hotel_address,
                    h.phone as hotel_phone,
                    h.email as hotel_email,
                    h.tax_id
                    
                FROM payment p
                INNER JOIN booking b ON p.booking_id = b.booking_id
                INNER JOIN guest g ON b.guest_id = g.guest_id
                INNER JOIN room r ON b.room_id = r.room_id
                LEFT JOIN hotel_info h ON 1=1 -- Assuming hotel_info table exists
                WHERE p.payment_id = @paymentId";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@paymentId", paymentId);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                DateTime checkInDate = reader.GetDateTime("check_in_date");
                                DateTime checkOutDate = reader.GetDateTime("check_out_date");
                                int nights = (checkOutDate - checkInDate).Days;

                                string invoiceNumber = $"INV-{DateTime.Now:yyyyMMdd}-{paymentId.PadLeft(6, '0')}";

                                return new PaymentInvoiceDetails
                                {
                                    // Invoice Info
                                    PaymentId = reader["payment_id"].ToString(),
                                    InvoiceNumber = invoiceNumber,
                                    InvoiceDate = DateTime.Now,

                                    // Guest Info
                                    GuestName = reader["full_name"].ToString(),
                                    GuestPhone = reader["phone"]?.ToString() ?? "N/A",
                                    GuestEmail = reader["email"]?.ToString() ?? "N/A",
                                    GuestIdNumber = reader["id_number"]?.ToString() ?? "N/A",
                                    GuestAddress = reader["address"]?.ToString() ?? "N/A",

                                    // Room Info
                                    RoomNumber = reader["room_number"].ToString(),
                                    RoomType = reader["room_type"].ToString(),
                                    Floor = reader["floor"]?.ToString() ?? "N/A",
                                    BedType = reader["bed_type"].ToString(),
                                    RoomPrice = Convert.ToDecimal(reader["price_per_night"]),

                                    // Booking Info
                                    BookingId = reader["booking_id"].ToString(),
                                    CheckInDate = checkInDate,
                                    CheckOutDate = checkOutDate,
                                    Nights = nights,
                                    TotalRoomCharge = Convert.ToDecimal(reader["total_amount"]),

                                    // Payment Info
                                    AmountPaid = Convert.ToDecimal(reader["amount"]),
                                    PaymentMethod = reader["method"].ToString(),
                                    PaymentStatus = reader["status"].ToString(),
                                    PaymentDate = reader.GetDateTime("payment_date"),
                                    TransactionReference = $"TRX-{paymentId}",

                                    // Additional Charges
                                    TaxAmount = reader["tax_amount"] != DBNull.Value ? Convert.ToDecimal(reader["tax_amount"]) : 0,
                                    ServiceCharge = reader["service_charge"] != DBNull.Value ? Convert.ToDecimal(reader["service_charge"]) : 0,
                                    Discount = reader["discount"] != DBNull.Value ? Convert.ToDecimal(reader["discount"]) : 0,
                                    GrandTotal = reader["grand_total"] != DBNull.Value ? Convert.ToDecimal(reader["grand_total"]) : Convert.ToDecimal(reader["amount"]),

                                    // Hotel Info (use default values if table doesn't exist)
                                    HotelName = reader["hotel_name"]?.ToString() ?? "GRAND HOTEL",
                                    HotelAddress = reader["hotel_address"]?.ToString() ?? "123 Hotel Street, City, Country",
                                    HotelPhone = reader["hotel_phone"]?.ToString() ?? "+1 234 567 8900",
                                    HotelEmail = reader["hotel_email"]?.ToString() ?? "info@grandhotel.com",
                                    HotelTaxId = reader["tax_id"]?.ToString() ?? "TAX-123456789"
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error retrieving payment details: " + ex.Message);
            }

            return null;
        }

        // 4. Method to generate PDF invoice
        private void Generate_Payment_Invoice_PDF(PaymentInvoiceDetails details, string filePath)
        {
            iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 40, 40, 40, 40);

            try
            {
                iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();

                // ===== HEADER SECTION =====
                try
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        Properties.Resources.Hotel_icon.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(ms.ToArray());
                        logo.ScaleAbsolute(80f, 80f);
                        logo.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                        doc.Add(logo);
                    }
                }
                catch
                {
                    // Ignore logo
                }

                // Hotel Information
                iTextSharp.text.Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                iTextSharp.text.Font normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
                iTextSharp.text.Font smallFont = FontFactory.GetFont(FontFactory.HELVETICA, 8);

                Paragraph hotelName = new Paragraph(details.HotelName + " INVOICE", headerFont);
                hotelName.Alignment = Element.ALIGN_CENTER;
                doc.Add(hotelName);

                doc.Add(new Paragraph(details.HotelAddress, smallFont));
                doc.Add(new Paragraph($"Phone: {details.HotelPhone} | Email: {details.HotelEmail}", smallFont));
                doc.Add(new Paragraph($"Tax ID: {details.HotelTaxId}", smallFont));

                doc.Add(new Paragraph("\n"));

                //doc.Add(new Paragraph("\n"));

                // ===== INVOICE INFO TABLE =====
                PdfPTable infoTable = new PdfPTable(4);
                infoTable.WidthPercentage = 100;
                infoTable.SetWidths(new float[] { 25, 25, 25, 25 });

                infoTable.AddCell(CreateCell("Invoice Number:", true));
                infoTable.AddCell(CreateCell(details.InvoiceNumber, false));
                infoTable.AddCell(CreateCell("Invoice Date:", true));
                infoTable.AddCell(CreateCell(details.InvoiceDate.ToString("yyyy-MM-dd"), false));

                infoTable.AddCell(CreateCell("Payment ID:", true));
                infoTable.AddCell(CreateCell(details.PaymentId, false));
                infoTable.AddCell(CreateCell("Payment Date:", true));
                infoTable.AddCell(CreateCell(details.PaymentDate.ToString("yyyy-MM-dd HH:mm"), false));

                infoTable.AddCell(CreateCell("Booking ID:", true));
                infoTable.AddCell(CreateCell(details.BookingId, false));
                infoTable.AddCell(CreateCell("Payment Status:", true));
                infoTable.AddCell(CreateCell(details.PaymentStatus, false));

                doc.Add(infoTable);
                doc.Add(new Paragraph("\n"));

                // ===== CUSTOMER & HOTEL INFO =====
                PdfPTable addressTable = new PdfPTable(2);
                addressTable.WidthPercentage = 100;

                // Bill To (Customer)
                addressTable.AddCell(CreateCell("BILL TO:", true));
                addressTable.AddCell(CreateCell("ISSUED BY:", true));

                string customerInfo = $"{details.GuestName}\n" +
                                    $"Phone: {details.GuestPhone}\n" +
                                    $"Email: {details.GuestEmail}\n" +
                                    $"ID: {details.GuestIdNumber}\n" +
                                    $"{details.GuestAddress}";

                string hotelInfo = $"{details.HotelName}\n" +
                                  $"{details.HotelAddress}\n" +
                                  $"Phone: {details.HotelPhone}\n" +
                                  $"Email: {details.HotelEmail}\n" +
                                  $"Tax ID: {details.HotelTaxId}";

                addressTable.AddCell(CreateCell(customerInfo, false));
                addressTable.AddCell(CreateCell(hotelInfo, false));

                doc.Add(addressTable);
                doc.Add(new Paragraph("\n"));

                // ===== BOOKING DETAILS =====
                Paragraph bookingTitle = new Paragraph("BOOKING DETAILS",
                    FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12));
                bookingTitle.SpacingBefore = 10f;
                doc.Add(bookingTitle);

                PdfPTable bookingTable = new PdfPTable(2);
                bookingTable.WidthPercentage = 100;

                bookingTable.AddCell(CreateCell("Room Number:", true));
                bookingTable.AddCell(CreateCell(details.RoomNumber, false));

                bookingTable.AddCell(CreateCell("Room Type:", true));
                bookingTable.AddCell(CreateCell(details.RoomType, false));

                bookingTable.AddCell(CreateCell("Floor:", true));
                bookingTable.AddCell(CreateCell(details.Floor, false));

                bookingTable.AddCell(CreateCell("Bed Type:", true));
                bookingTable.AddCell(CreateCell(details.BedType, false));

                bookingTable.AddCell(CreateCell("Check-in Date:", true));
                bookingTable.AddCell(CreateCell(details.CheckInDate.ToString("yyyy-MM-dd"), false));

                bookingTable.AddCell(CreateCell("Check-out Date:", true));
                bookingTable.AddCell(CreateCell(details.CheckOutDate.ToString("yyyy-MM-dd"), false));

                bookingTable.AddCell(CreateCell("Number of Nights:", true));
                bookingTable.AddCell(CreateCell(details.Nights.ToString(), false));

                doc.Add(bookingTable);
                doc.Add(new Paragraph("\n"));

                // ===== PAYMENT BREAKDOWN =====
                Paragraph paymentTitle = new Paragraph("PAYMENT BREAKDOWN",
                    FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12));
                paymentTitle.SpacingBefore = 10f;
                doc.Add(paymentTitle);

                PdfPTable paymentTable = new PdfPTable(4);
                paymentTable.WidthPercentage = 100;
                paymentTable.SetWidths(new float[] { 40, 20, 20, 20 });

                // Table Header
                paymentTable.AddCell(CreateCell("Description", true, Element.ALIGN_LEFT));
                paymentTable.AddCell(CreateCell("Quantity", true, Element.ALIGN_CENTER));
                paymentTable.AddCell(CreateCell("Unit Price", true, Element.ALIGN_RIGHT));
                paymentTable.AddCell(CreateCell("Amount", true, Element.ALIGN_RIGHT));

                // Room Charge
                paymentTable.AddCell(CreateCell("Room Accommodation (" + details.Nights + " nights)", false, Element.ALIGN_LEFT));
                paymentTable.AddCell(CreateCell(details.Nights.ToString(), false, Element.ALIGN_CENTER));
                paymentTable.AddCell(CreateCell(details.RoomPrice.ToString("C2"), false, Element.ALIGN_RIGHT));
                paymentTable.AddCell(CreateCell(details.TotalRoomCharge.ToString("C2"), false, Element.ALIGN_RIGHT));

                // Tax
                if (details.TaxAmount > 0)
                {
                    paymentTable.AddCell(CreateCell("Tax (10%)", false, Element.ALIGN_LEFT));
                    paymentTable.AddCell(CreateCell("-", false, Element.ALIGN_CENTER));
                    paymentTable.AddCell(CreateCell("-", false, Element.ALIGN_RIGHT));
                    paymentTable.AddCell(CreateCell(details.TaxAmount.ToString("C2"), false, Element.ALIGN_RIGHT));
                }

                // Service Charge
                if (details.ServiceCharge > 0)
                {
                    paymentTable.AddCell(CreateCell("Service Charge", false, Element.ALIGN_LEFT));
                    paymentTable.AddCell(CreateCell("-", false, Element.ALIGN_CENTER));
                    paymentTable.AddCell(CreateCell("-", false, Element.ALIGN_RIGHT));
                    paymentTable.AddCell(CreateCell(details.ServiceCharge.ToString("C2"), false, Element.ALIGN_RIGHT));
                }

                // Discount
                if (details.Discount > 0)
                {
                    paymentTable.AddCell(CreateCell("Discount", false, Element.ALIGN_LEFT));
                    paymentTable.AddCell(CreateCell("-", false, Element.ALIGN_CENTER));
                    paymentTable.AddCell(CreateCell("-", false, Element.ALIGN_RIGHT));
                    paymentTable.AddCell(CreateCell("-" + details.Discount.ToString("C2"), false, Element.ALIGN_RIGHT));
                }

                doc.Add(paymentTable);
                doc.Add(new Paragraph("\n"));

                // ===== TOTAL SECTION =====
                PdfPTable totalTable = new PdfPTable(2);
                totalTable.WidthPercentage = 50;
                totalTable.HorizontalAlignment = Element.ALIGN_RIGHT;

                totalTable.AddCell(CreateCell("Subtotal:", true, Element.ALIGN_RIGHT));
                totalTable.AddCell(CreateCell(details.TotalRoomCharge.ToString("C2"), false, Element.ALIGN_RIGHT));

                if (details.TaxAmount > 0)
                {
                    totalTable.AddCell(CreateCell("Tax:", true, Element.ALIGN_RIGHT));
                    totalTable.AddCell(CreateCell(details.TaxAmount.ToString("C2"), false, Element.ALIGN_RIGHT));
                }

                if (details.ServiceCharge > 0)
                {
                    totalTable.AddCell(CreateCell("Service Charge:", true, Element.ALIGN_RIGHT));
                    totalTable.AddCell(CreateCell(details.ServiceCharge.ToString("C2"), false, Element.ALIGN_RIGHT));
                }

                if (details.Discount > 0)
                {
                    totalTable.AddCell(CreateCell("Discount:", true, Element.ALIGN_RIGHT));
                    totalTable.AddCell(CreateCell("-" + details.Discount.ToString("C2"), false, Element.ALIGN_RIGHT));
                }

                totalTable.AddCell(CreateCell("Grand Total:", true, Element.ALIGN_RIGHT));
                totalTable.AddCell(CreateCell(details.GrandTotal.ToString("C2"), false, Element.ALIGN_RIGHT));

                totalTable.AddCell(CreateCell("Amount Paid:", true, Element.ALIGN_RIGHT));
                totalTable.AddCell(CreateCell(details.AmountPaid.ToString("C2"), false, Element.ALIGN_RIGHT));

                decimal balance = details.GrandTotal - details.AmountPaid;
                if (balance > 0)
                {
                    totalTable.AddCell(CreateCell("Balance Due:", true, Element.ALIGN_RIGHT));
                    totalTable.AddCell(CreateCell(balance.ToString("C2"), false, Element.ALIGN_RIGHT));
                }
                else if (balance < 0)
                {
                    totalTable.AddCell(CreateCell("Overpayment:", true, Element.ALIGN_RIGHT));
                    totalTable.AddCell(CreateCell((-balance).ToString("C2"), false, Element.ALIGN_RIGHT));
                }
                else
                {
                    totalTable.AddCell(CreateCell("Balance:", true, Element.ALIGN_RIGHT));
                    totalTable.AddCell(CreateCell("Paid in Full", false, Element.ALIGN_RIGHT));
                }

                doc.Add(totalTable);
                doc.Add(new Paragraph("\n"));

                // ===== PAYMENT METHOD =====
                Paragraph paymentMethod = new Paragraph($"Payment Method: {details.PaymentMethod} | " +
                                                      $"Transaction Reference: {details.TransactionReference}", normalFont);
                doc.Add(paymentMethod);

                // ===== FOOTER =====
                doc.Add(new Paragraph("\n"));

                Paragraph thankYou = new Paragraph("Thank you for your payment!",
                    FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10));
                thankYou.Alignment = Element.ALIGN_CENTER;
                doc.Add(thankYou);

                Paragraph notes = new Paragraph("This is a computer generated invoice. No signature required.", smallFont);
                notes.Alignment = Element.ALIGN_CENTER;
                doc.Add(notes);

                Paragraph contact = new Paragraph($"For any inquiries, please contact: {details.HotelPhone} or {details.HotelEmail}", smallFont);
                contact.Alignment = Element.ALIGN_CENTER;
                doc.Add(contact);
            }
            catch (Exception ex)
            {
                Message_information.Show("Error generating PDF: " + ex.Message);
            }
            finally
            {
                doc.Close();
            }
        }
        // 5. Helper method to create table cells
        private PdfPCell CreateCell(string text, bool isHeader, int alignment = Element.ALIGN_LEFT)
        {
            iTextSharp.text.Font font = isHeader
                ? FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9)
                : FontFactory.GetFont(FontFactory.HELVETICA, 9);

            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.Padding = 5;
            cell.Border = PdfPCell.BOTTOM_BORDER | PdfPCell.TOP_BORDER;
            cell.BorderWidth = 0.5f;
            cell.HorizontalAlignment = alignment;

            if (isHeader)
            {
                cell.BackgroundColor = new BaseColor(240, 240, 240);
            }

            return cell;
        }
        // Print Excel
        private void guna2Button_print_data_payment_all_excel_Click(object sender, EventArgs e)
        {
            if (Role != "Admin" && Role != "Manager")
            {
                Message_Access.Show();
                return;
            }
            if (guna2DataGridView_load_data_payment.Rows.Count == 0)
            {
                Message_information.Show("No payment data available to export.");
                return;
            }

            try
            {
                using (SaveFileDialog saveFile = new SaveFileDialog())
                {
                    saveFile.Title = "Export Payment Data to Excel";
                    saveFile.Filter = "Excel Files (*.xlsx)|*.xlsx|Excel 97-2003 (*.xls)|*.xls";
                    saveFile.FileName = $"Payment_Data_{DateTime.Now:yyyyMMdd_HHmmss}";
                    saveFile.DefaultExt = "xlsx";

                    if (saveFile.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = saveFile.FileName;

                        // Show progress
                        Message_information.Show("Exporting payment data to Excel...");
                        Application.DoEvents();

                        // Export to Excel
                        Export_Payment_Data_To_Excel(filePath);

                        Message_information.Show($"Payment data exported successfully!\nSaved to:\n{filePath}");

                        // Ask if user wants to open the Excel file
                        DialogResult openResult = guna2MessageDialog1.Show();

                        if (openResult == DialogResult.Yes)
                        {
                            try
                            {
                                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                                {
                                    FileName = filePath,
                                    UseShellExecute = true
                                });
                            }
                            catch (Exception ex)
                            {
                                Message_information.Show("Cannot open Excel file: " + ex.Message);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error exporting to Excel: " + ex.Message);
            }
        }
        private void Export_Payment_Data_To_Excel(string filePath)
        {
            try
            {
                using (var workbook = new ClosedXML.Excel.XLWorkbook())
                {
                    // ===== Sheet 1: All Payment Records =====
                    var worksheet = workbook.Worksheets.Add("Payment Records");

                    // Add title and date
                    worksheet.Cell(1, 1).Value = "PAYMENT REPORT";
                    worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Range(1, 1, 1, 8).Merge();
                    worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    worksheet.Cell(2, 1).Value = $"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                    worksheet.Range(2, 1, 2, 8).Merge();
                    worksheet.Cell(2, 1).Style.Font.Italic = true;
                    worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // Add headers starting from row 4
                    int headerRow = 4;
                    int columnIndex = 1;

                    // Define columns to export
                    var columnsToExport = new List<DataGridViewColumn>();
                    foreach (DataGridViewColumn col in guna2DataGridView_load_data_payment.Columns)
                    {
                        if (col.Visible && col.Name != "payment_id")
                        {
                            columnsToExport.Add(col);
                        }
                    }

                    // Add column headers
                    foreach (var col in columnsToExport)
                    {
                        worksheet.Cell(headerRow, columnIndex).Value = col.HeaderText;
                        worksheet.Cell(headerRow, columnIndex).Style.Font.Bold = true;
                        worksheet.Cell(headerRow, columnIndex).Style.Fill.BackgroundColor = XLColor.LightGray;
                        worksheet.Cell(headerRow, columnIndex).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        columnIndex++;
                    }

                    // Add data rows
                    int dataStartRow = headerRow + 1;
                    for (int i = 0; i < guna2DataGridView_load_data_payment.Rows.Count; i++)
                    {
                        var row = guna2DataGridView_load_data_payment.Rows[i];
                        columnIndex = 1;

                        foreach (var col in columnsToExport)
                        {
                            object cellValue = row.Cells[col.Name].Value;
                            string displayValue = Format_Cell_Value(cellValue, col.Name);

                            // Explicit cast to XLCellValue
                            worksheet.Cell(dataStartRow + i, columnIndex).Value = (XLCellValue)displayValue;
                            worksheet.Cell(dataStartRow + i, columnIndex).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                            // Apply number formatting for amount column
                            if (col.Name == "amount" && decimal.TryParse(displayValue, out decimal amount))
                            {
                                worksheet.Cell(dataStartRow + i, columnIndex).Value = (XLCellValue)amount;
                                worksheet.Cell(dataStartRow + i, columnIndex).Style.NumberFormat.Format = "#,##0.00";
                            }

                            // Apply date formatting for date columns
                            if (col.Name.Contains("date") && DateTime.TryParse(displayValue, out DateTime dateValue))
                            {
                                if (col.Name == "payment_date" && displayValue.Contains(":"))
                                {
                                    worksheet.Cell(dataStartRow + i, columnIndex).Value = (XLCellValue)dateValue;
                                    worksheet.Cell(dataStartRow + i, columnIndex).Style.DateFormat.Format = "yyyy-MM-dd HH:mm";
                                }
                                else if (col.Name.Contains("date"))
                                {
                                    worksheet.Cell(dataStartRow + i, columnIndex).Value = (XLCellValue)dateValue;
                                    worksheet.Cell(dataStartRow + i, columnIndex).Style.DateFormat.Format = "yyyy-MM-dd";
                                }
                            }

                            columnIndex++;
                        }
                    }

                    // Auto-fit columns
                    worksheet.Columns().AdjustToContents();

                    // Add total row
                    int totalRow = dataStartRow + guna2DataGridView_load_data_payment.Rows.Count + 1;
                    worksheet.Cell(totalRow, 1).Value = "TOTAL PAYMENTS:";
                    worksheet.Cell(totalRow, 1).Style.Font.Bold = true;

                    // Find amount column index
                    int amountColumnIndex = columnsToExport.FindIndex(c => c.Name == "amount") + 1;
                    if (amountColumnIndex > 0)
                    {
                        // Calculate total amount
                        decimal totalAmount = 0;
                        for (int i = 0; i < guna2DataGridView_load_data_payment.Rows.Count; i++)
                        {
                            if (guna2DataGridView_load_data_payment.Rows[i].Cells["amount"].Value != null &&
                                decimal.TryParse(guna2DataGridView_load_data_payment.Rows[i].Cells["amount"].Value.ToString(), out decimal amount))
                            {
                                totalAmount += amount;
                            }
                        }

                        worksheet.Cell(totalRow, amountColumnIndex).Value = (XLCellValue)totalAmount;
                        worksheet.Cell(totalRow, amountColumnIndex).Style.NumberFormat.Format = "#,##0.00";
                        worksheet.Cell(totalRow, amountColumnIndex).Style.Font.Bold = true;
                        worksheet.Cell(totalRow, amountColumnIndex).Style.Fill.BackgroundColor = XLColor.LightGreen;
                    }

                    // Add summary statistics
                    int summaryRow = totalRow + 2;
                    Add_Payment_Summary(worksheet, summaryRow);

                    // ===== Sheet 2: Payment Summary =====
                    var summarySheet = workbook.Worksheets.Add("Summary");
                    Add_Detailed_Payment_Summary(summarySheet);

                    // ===== Sheet 3: Payment by Method =====
                    var methodSheet = workbook.Worksheets.Add("Payment Methods");
                    Add_Payment_Method_Analysis(methodSheet);

                    // ===== Sheet 4: Monthly Report =====
                    var monthlySheet = workbook.Worksheets.Add("Monthly Report");
                    Add_Monthly_Payment_Report(monthlySheet);

                    // Save the workbook
                    workbook.SaveAs(filePath);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating Excel file: {ex.Message}", ex);
            }
        }
        private string Format_Cell_Value(object cellValue, string columnName)
        {
            if (cellValue == null || cellValue == DBNull.Value)
                return "";

            string value = cellValue.ToString();

            // Format date values
            if (columnName.Contains("date") && DateTime.TryParse(value, out DateTime dateValue))
            {
                if (columnName == "payment_date")
                    return dateValue.ToString("yyyy-MM-dd HH:mm");
                else
                    return dateValue.ToString("yyyy-MM-dd");
            }

            // Format currency values
            if (columnName == "amount" && decimal.TryParse(value, out decimal amount))
            {
                return amount.ToString("F2");
            }

            return value;
        }
        private void Add_Payment_Summary(IXLWorksheet worksheet, int startRow)
        {
            worksheet.Cell(startRow, 1).Value = "SUMMARY STATISTICS";
            worksheet.Cell(startRow, 1).Style.Font.FontSize = 14;
            worksheet.Cell(startRow, 1).Style.Font.Bold = true;
            worksheet.Range(startRow, 1, startRow, 3).Merge();

            startRow++;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    // Get total payment statistics
                    string query = @"
                SELECT 
                    COUNT(*) as total_payments,
                    SUM(amount) as total_amount,
                    AVG(amount) as average_amount,
                    MIN(amount) as min_amount,
                    MAX(amount) as max_amount,
                    COUNT(DISTINCT booking_id) as unique_bookings
                FROM payment
                WHERE status = 'Completed'";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            worksheet.Cell(startRow, 1).Value = (XLCellValue)"Total Payments:";
                            worksheet.Cell(startRow, 2).Value = (XLCellValue)Convert.ToInt32(reader["total_payments"]);

                            startRow++;
                            worksheet.Cell(startRow, 1).Value = (XLCellValue)"Total Amount Collected:";
                            worksheet.Cell(startRow, 2).Value = (XLCellValue)Convert.ToDecimal(reader["total_amount"]);
                            worksheet.Cell(startRow, 2).Style.NumberFormat.Format = "#,##0.00";

                            startRow++;
                            worksheet.Cell(startRow, 1).Value = (XLCellValue)"Average Payment:";
                            worksheet.Cell(startRow, 2).Value = (XLCellValue)Convert.ToDecimal(reader["average_amount"]);
                            worksheet.Cell(startRow, 2).Style.NumberFormat.Format = "#,##0.00";

                            startRow++;
                            worksheet.Cell(startRow, 1).Value = (XLCellValue)"Minimum Payment:";
                            worksheet.Cell(startRow, 2).Value = (XLCellValue)Convert.ToDecimal(reader["min_amount"]);
                            worksheet.Cell(startRow, 2).Style.NumberFormat.Format = "#,##0.00";

                            startRow++;
                            worksheet.Cell(startRow, 1).Value = (XLCellValue)"Maximum Payment:";
                            worksheet.Cell(startRow, 2).Value = (XLCellValue)Convert.ToDecimal(reader["max_amount"]);
                            worksheet.Cell(startRow, 2).Style.NumberFormat.Format = "#,##0.00";

                            startRow++;
                            worksheet.Cell(startRow, 1).Value = (XLCellValue)"Unique Bookings Paid:";
                            worksheet.Cell(startRow, 2).Value = (XLCellValue)Convert.ToInt32(reader["unique_bookings"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                worksheet.Cell(startRow, 1).Value = (XLCellValue)$"Error loading summary: {ex.Message}";
            }
        }
        private void Add_Detailed_Payment_Summary(IXLWorksheet worksheet)
        {
            int row = 1;

            worksheet.Cell(row, 1).Value = (XLCellValue)"DETAILED PAYMENT SUMMARY";
            worksheet.Cell(row, 1).Style.Font.FontSize = 16;
            worksheet.Cell(row, 1).Style.Font.Bold = true;
            worksheet.Range(row, 1, row, 4).Merge();
            row++;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    // Summary by payment method
                    string methodQuery = @"
                SELECT 
                    method as Payment_Method,
                    COUNT(*) as Transaction_Count,
                    SUM(amount) as Total_Amount,
                    AVG(amount) as Average_Amount
                FROM payment
                WHERE status = 'Completed'
                GROUP BY method
                ORDER BY Total_Amount DESC";

                    worksheet.Cell(row, 1).Value = (XLCellValue)"Payment Method Analysis";
                    worksheet.Cell(row, 1).Style.Font.FontSize = 14;
                    worksheet.Cell(row, 1).Style.Font.Bold = true;
                    row++;

                    // Add headers
                    worksheet.Cell(row, 1).Value = (XLCellValue)"Payment Method";
                    worksheet.Cell(row, 2).Value = (XLCellValue)"Transactions";
                    worksheet.Cell(row, 3).Value = (XLCellValue)"Total Amount";
                    worksheet.Cell(row, 4).Value = (XLCellValue)"Average Amount";

                    for (int i = 1; i <= 4; i++)
                    {
                        worksheet.Cell(row, i).Style.Font.Bold = true;
                        worksheet.Cell(row, i).Style.Fill.BackgroundColor = XLColor.LightBlue;
                    }
                    row++;

                    using (MySqlCommand cmd = new MySqlCommand(methodQuery, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            worksheet.Cell(row, 1).Value = (XLCellValue)reader["Payment_Method"].ToString();
                            worksheet.Cell(row, 2).Value = (XLCellValue)Convert.ToInt32(reader["Transaction_Count"]);
                            worksheet.Cell(row, 3).Value = (XLCellValue)Convert.ToDecimal(reader["Total_Amount"]);
                            worksheet.Cell(row, 4).Value = (XLCellValue)Convert.ToDecimal(reader["Average_Amount"]);

                            worksheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
                            worksheet.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00";
                            row++;
                        }
                    }

                    row += 2;

                    // Summary by payment status
                    string statusQuery = @"
                SELECT 
                    status as Payment_Status,
                    COUNT(*) as Count,
                    SUM(amount) as Total_Amount
                FROM payment
                GROUP BY status
                ORDER BY status";

                    worksheet.Cell(row, 1).Value = (XLCellValue)"Payment Status Summary";
                    worksheet.Cell(row, 1).Style.Font.FontSize = 14;
                    worksheet.Cell(row, 1).Style.Font.Bold = true;
                    row++;

                    worksheet.Cell(row, 1).Value = (XLCellValue)"Status";
                    worksheet.Cell(row, 2).Value = (XLCellValue)"Count";
                    worksheet.Cell(row, 3).Value = (XLCellValue)"Total Amount";

                    for (int i = 1; i <= 3; i++)
                    {
                        worksheet.Cell(row, i).Style.Font.Bold = true;
                        worksheet.Cell(row, i).Style.Fill.BackgroundColor = XLColor.LightGreen;
                    }
                    row++;

                    using (MySqlCommand cmd = new MySqlCommand(statusQuery, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            worksheet.Cell(row, 1).Value = (XLCellValue)reader["Payment_Status"].ToString();
                            worksheet.Cell(row, 2).Value = (XLCellValue)Convert.ToInt32(reader["Count"]);
                            worksheet.Cell(row, 3).Value = (XLCellValue)Convert.ToDecimal(reader["Total_Amount"]);

                            worksheet.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
                            row++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                worksheet.Cell(row, 1).Value = (XLCellValue)$"Error: {ex.Message}";
            }

            worksheet.Columns().AdjustToContents();
        }
        private void Add_Payment_Method_Analysis(IXLWorksheet worksheet)
        {
            int row = 1;

            worksheet.Cell(row, 1).Value = (XLCellValue)"PAYMENT METHOD ANALYSIS";
            worksheet.Cell(row, 1).Style.Font.FontSize = 16;
            worksheet.Cell(row, 1).Style.Font.Bold = true;
            worksheet.Range(row, 1, row, 5).Merge();
            row += 2;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    // Detailed method analysis with dates
                    string query = @"
                SELECT 
                    DATE(payment_date) as Payment_Date,
                    method as Payment_Method,
                    COUNT(*) as Daily_Transactions,
                    SUM(amount) as Daily_Amount
                FROM payment
                WHERE status = 'Completed'
                GROUP BY DATE(payment_date), method
                ORDER BY Payment_Date DESC, Payment_Method";

                    worksheet.Cell(row, 1).Value = (XLCellValue)"Date";
                    worksheet.Cell(row, 2).Value = (XLCellValue)"Payment Method";
                    worksheet.Cell(row, 3).Value = (XLCellValue)"Transactions";
                    worksheet.Cell(row, 4).Value = (XLCellValue)"Daily Amount";
                    worksheet.Cell(row, 5).Value = (XLCellValue)"Average per Transaction";

                    for (int i = 1; i <= 5; i++)
                    {
                        worksheet.Cell(row, i).Style.Font.Bold = true;
                        worksheet.Cell(row, i).Style.Fill.BackgroundColor = XLColor.LightYellow;
                    }
                    row++;

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime paymentDate = Convert.ToDateTime(reader["Payment_Date"]);
                            string method = reader["Payment_Method"].ToString();
                            int transactions = Convert.ToInt32(reader["Daily_Transactions"]);
                            decimal dailyAmount = Convert.ToDecimal(reader["Daily_Amount"]);
                            decimal average = transactions > 0 ? dailyAmount / transactions : 0;

                            worksheet.Cell(row, 1).Value = (XLCellValue)paymentDate;
                            worksheet.Cell(row, 2).Value = (XLCellValue)method;
                            worksheet.Cell(row, 3).Value = (XLCellValue)transactions;
                            worksheet.Cell(row, 4).Value = (XLCellValue)dailyAmount;
                            worksheet.Cell(row, 5).Value = (XLCellValue)average;

                            worksheet.Cell(row, 1).Style.DateFormat.Format = "yyyy-MM-dd";
                            worksheet.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00";
                            worksheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
                            row++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                worksheet.Cell(row, 1).Value = (XLCellValue)$"Error: {ex.Message}";
            }

            worksheet.Columns().AdjustToContents();
        }
        private void Add_Monthly_Payment_Report(IXLWorksheet worksheet)
        {
            int row = 1;

            worksheet.Cell(row, 1).Value = (XLCellValue)"MONTHLY PAYMENT REPORT";
            worksheet.Cell(row, 1).Style.Font.FontSize = 16;
            worksheet.Cell(row, 1).Style.Font.Bold = true;
            worksheet.Range(row, 1, row, 6).Merge();
            row += 2;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    // Monthly summary
                    string query = @"
                SELECT 
                    YEAR(payment_date) as Year,
                    MONTH(payment_date) as Month,
                    COUNT(*) as Monthly_Transactions,
                    SUM(amount) as Monthly_Amount,
                    AVG(amount) as Average_Amount,
                    MIN(amount) as Min_Amount,
                    MAX(amount) as Max_Amount
                FROM payment
                WHERE status = 'Completed'
                GROUP BY YEAR(payment_date), MONTH(payment_date)
                ORDER BY Year DESC, Month DESC";

                    worksheet.Cell(row, 1).Value = (XLCellValue)"Year";
                    worksheet.Cell(row, 2).Value = (XLCellValue)"Month";
                    worksheet.Cell(row, 3).Value = (XLCellValue)"Transactions";
                    worksheet.Cell(row, 4).Value = (XLCellValue)"Total Amount";
                    worksheet.Cell(row, 5).Value = (XLCellValue)"Average";
                    worksheet.Cell(row, 6).Value = (XLCellValue)"Min - Max";

                    for (int i = 1; i <= 6; i++)
                    {
                        worksheet.Cell(row, i).Style.Font.Bold = true;
                        worksheet.Cell(row, i).Style.Fill.BackgroundColor = XLColor.LightSalmon;
                    }
                    row++;

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int year = Convert.ToInt32(reader["Year"]);
                            int month = Convert.ToInt32(reader["Month"]);
                            int transactions = Convert.ToInt32(reader["Monthly_Transactions"]);
                            decimal monthlyAmount = Convert.ToDecimal(reader["Monthly_Amount"]);
                            decimal averageAmount = Convert.ToDecimal(reader["Average_Amount"]);
                            decimal minAmount = Convert.ToDecimal(reader["Min_Amount"]);
                            decimal maxAmount = Convert.ToDecimal(reader["Max_Amount"]);

                            string monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);
                            string minMaxRange = $"{minAmount:#,##0.00} - {maxAmount:#,##0.00}";

                            worksheet.Cell(row, 1).Value = (XLCellValue)year;
                            worksheet.Cell(row, 2).Value = (XLCellValue)monthName;
                            worksheet.Cell(row, 3).Value = (XLCellValue)transactions;
                            worksheet.Cell(row, 4).Value = (XLCellValue)monthlyAmount;
                            worksheet.Cell(row, 5).Value = (XLCellValue)averageAmount;
                            worksheet.Cell(row, 6).Value = (XLCellValue)minMaxRange;

                            worksheet.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00";
                            worksheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
                            row++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                worksheet.Cell(row, 1).Value = (XLCellValue)$"Error: {ex.Message}";
            }

            worksheet.Columns().AdjustToContents();
        }
        // Load Status Dashboard
        private void Load_Status_Dashboard()
        {
            // Room Status
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM room";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        int totalRooms = Convert.ToInt32(cmd.ExecuteScalar());
                        label_count_total_room.Text = totalRooms.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error counting rooms: " + ex.Message);
            }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    string query = "SELECT COUNT(*) FROM room WHERE status = 'Booked'";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        int bookedRooms = Convert.ToInt32(cmd.ExecuteScalar());
                        label_count_total_bookroom.Text = bookedRooms.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error counting booked rooms: " + ex.Message);
            }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    string query = "SELECT COUNT(*) FROM room WHERE status = 'Stayed'";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        int bookedRooms = Convert.ToInt32(cmd.ExecuteScalar());
                        label_count_total_Stayedroom.Text = bookedRooms.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error counting booked rooms: " + ex.Message);
            }
            // Booking Status
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM booking WHERE status = 'Cancelled'";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        label_count_total_cancel.Text = count.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error counting cancelled bookings: " + ex.Message);
            }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM room WHERE status = 'Empty'";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        label_count_total_empty_room.Text = count.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error counting empty rooms: " + ex.Message);
            }
            // Guest Status
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM guest";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        label_count_total_guest.Text = count.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error counting guests: " + ex.Message);
            }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM guest WHERE status = 'Active'";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        label_count_total_active_guest.Text = count.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error counting active guests: " + ex.Message);
            }
            // Total Payment Status
            try
            {
                guna2ComboBox_Daily_Monthly_Yearly.Items.Clear();
                guna2ComboBox_Daily_Monthly_Yearly.Items.AddRange(new string[] { "Select", "Daily", "Monthly", "Yearly" });

                guna2ComboBox_Daily_Monthly_Yearly.SelectedIndexChanged -= guna2ComboBox_Daily_Monthly_Yearly_SelectedIndexChanged;
                guna2ComboBox_Daily_Monthly_Yearly.SelectedIndexChanged += guna2ComboBox_Daily_Monthly_Yearly_SelectedIndexChanged;
                guna2ComboBox_Daily_Monthly_Yearly.SelectedIndex = 1;
                Load_Daily_Monthly_Yearly_Income("Daily");
            }
            catch (Exception ex)
            {
                Message_information.Show("Error setting up income combo box: " + ex.Message);
            }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string roomQuery = @"SELECT floor, room_type, bed_type, status, COUNT(*) AS count_room FROM room GROUP BY floor, room_type, bed_type, status ORDER BY floor, room_type, bed_type, status";
                    DataTable roomTable = new DataTable();
                    using (MySqlCommand cmd = new MySqlCommand(roomQuery, conn))
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(roomTable);
                    }

                    string bookingQuery = @"SELECT status, COUNT(*) AS count_booking FROM booking GROUP BY status";
                    DataTable bookingTable = new DataTable();
                    using (MySqlCommand cmd = new MySqlCommand(bookingQuery, conn))
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(bookingTable);
                    }

                    string guestQuery = @"SELECT status, COUNT(*) AS count_guest FROM guest GROUP BY status";
                    DataTable guestTable = new DataTable();
                    using (MySqlCommand cmd = new MySqlCommand(guestQuery, conn))
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(guestTable);
                    }

                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("Status:");
                    foreach (DataRow row in roomTable.Rows)
                    {
                        sb.AppendLine($"• floor {row["floor"]} Type {row["room_type"]}, {row["bed_type"]}, {row["status"]}: {row["count_room"]} Room");
                    }

                    int totalRooms = roomTable.AsEnumerable().Sum(r => Convert.ToInt32(r["count_room"]));
                    int emptyRooms = roomTable.AsEnumerable().Where(r => r["status"].ToString() == "Empty").Sum(r => Convert.ToInt32(r["count_room"]));
                    int bookedRooms = roomTable.AsEnumerable().Where(r => r["status"].ToString() == "Booked").Sum(r => Convert.ToInt32(r["count_room"]));
                    int stayedRoom = roomTable.AsEnumerable().Where(r => r["status"].ToString() == "Stayed").Sum(r => Convert.ToInt32(r["count_room"]));
                    double bookingRate = totalRooms > 0 ? (double)bookedRooms / totalRooms * 100 : 0;

                    sb.AppendLine();
                    sb.AppendLine("Total:");
                    sb.AppendLine($"• Room: {totalRooms}");
                    sb.AppendLine($"• Empty: {emptyRooms}");
                    sb.AppendLine($"• Booked: {bookedRooms}");
                    sb.AppendLine($"• Stayed: {stayedRoom}");
                    sb.AppendLine($"• Booking rate: {bookingRate:0.0}%");

                    sb.AppendLine();
                    sb.AppendLine("Total:");
                    int totalBooking = bookingTable.AsEnumerable().Sum(r => Convert.ToInt32(r["count_booking"]));
                    int activeBooking = bookingTable.AsEnumerable().Where(r => r["status"].ToString() == "Confirmed").Sum(r => Convert.ToInt32(r["count_booking"]));
                    int cancelledBooking = bookingTable.AsEnumerable().Where(r => r["status"].ToString() == "Cancelled").Sum(r => Convert.ToInt32(r["count_booking"]));
                    sb.AppendLine($"• bookings: {totalBooking}");
                    sb.AppendLine($"• Active: {activeBooking}");
                    sb.AppendLine($"• Cancel: {cancelledBooking}");

                    sb.AppendLine();
                    sb.AppendLine("Total:");
                    int totalGuest = guestTable.AsEnumerable().Sum(r => Convert.ToInt32(r["count_guest"]));
                    int activeGuest = guestTable.AsEnumerable().Where(r => r["status"].ToString() == "Active").Sum(r => Convert.ToInt32(r["count_guest"]));
                    sb.AppendLine($"• Guests: {totalGuest}");
                    sb.AppendLine($"• Active: {activeGuest}");

                    richTextBox_panel_status_all.Text = sb.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading panel status: " + ex.Message);
            }
        }
        private void guna2ComboBox_Daily_Monthly_Yearly_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (guna2ComboBox_Daily_Monthly_Yearly.SelectedIndex <= 0)
            {
                label_load_data_Daily_Monthly_Yearly.Text = "000.00";
                return;
            }
            string type = guna2ComboBox_Daily_Monthly_Yearly.SelectedItem.ToString();
            Load_Daily_Monthly_Yearly_Income(type);
        }
        private void Load_Daily_Monthly_Yearly_Income(string type)
        {
            string query = "";

            switch (type)
            {
                case "Daily":
                    query = "SELECT SUM(total_amount) FROM booking WHERE DATE(created_date) = CURDATE() AND status != 'Cancelled'";
                    break;
                case "Monthly":
                    query = @"SELECT SUM(total_amount) FROM booking WHERE MONTH(created_date) = MONTH(CURDATE()) AND YEAR(created_date) = YEAR(CURDATE()) AND status != 'Cancelled'";
                    break;
                case "Yearly":
                    query = @"SELECT SUM(total_amount) FROM booking WHERE YEAR(created_date) = YEAR(CURDATE()) AND status != 'Cancelled'";
                    break;
                default:
                    label_load_data_Daily_Monthly_Yearly.Text = "0.00";
                    return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    con.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        object result = cmd.ExecuteScalar();

                        decimal totalIncome = 0m;
                        if (result != null && result != DBNull.Value)
                        {
                            totalIncome = Convert.ToDecimal(result);
                        }

                        label_load_data_Daily_Monthly_Yearly.Text = totalIncome.ToString("0.00");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading income: " + ex.Message);
                label_load_data_Daily_Monthly_Yearly.Text = "0.00";
            }
        }
        // Load Payment Data Dashboard
        private void Load_Payment_Data_Dashboard(string paymentStatus = "", int rowLimit = 10)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    string query = @"
            SELECT 
                p.payment_id AS payment_id,
                g.full_name AS full_name,
                r.room_number AS room_number,
                b.check_in_date AS check_in_date,
                b.check_out_date AS check_out_date,
                p.amount AS amount,
                p.method AS method,
                p.status AS status,
                p.payment_date AS payment_date
            FROM payment p
            JOIN booking b ON p.booking_id = b.booking_id
            JOIN guest g ON b.guest_id = g.guest_id
            JOIN room r ON b.room_id = r.room_id
            {0}
            ORDER BY p.payment_date DESC
            LIMIT {1};";

                    string whereClause = paymentStatus != "" ? "WHERE p.status = @status" : "";
                    query = string.Format(query, whereClause, rowLimit);

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (paymentStatus != "")
                            cmd.Parameters.AddWithValue("@status", paymentStatus);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable paymentTable = new DataTable();
                            adapter.Fill(paymentTable);
                            guna2DataGridView_load_booking_dashoard.DataSource = paymentTable;
                        }
                    }

                    if (guna2DataGridView_load_booking_dashoard.Columns.Count > 0)
                    {
                        guna2DataGridView_load_booking_dashoard.Columns["payment_id"].Visible = false;
                        guna2DataGridView_load_booking_dashoard.Columns["full_name"].HeaderText = "Guest Name";
                        guna2DataGridView_load_booking_dashoard.Columns["room_number"].HeaderText = "Room Number";
                        guna2DataGridView_load_booking_dashoard.Columns["check_in_date"].HeaderText = "Check In";
                        guna2DataGridView_load_booking_dashoard.Columns["check_out_date"].HeaderText = "Check Out";
                        guna2DataGridView_load_booking_dashoard.Columns["amount"].HeaderText = "Amount Paid";
                        guna2DataGridView_load_booking_dashoard.Columns["method"].HeaderText = "Payment Method";
                        guna2DataGridView_load_booking_dashoard.Columns["status"].HeaderText = "Payment Status";
                        guna2DataGridView_load_booking_dashoard.Columns["payment_date"].HeaderText = "Payment Date";

                        guna2DataGridView_load_booking_dashoard.Columns["check_in_date"].DefaultCellStyle.Format = "yyyy-MM-dd";
                        guna2DataGridView_load_booking_dashoard.Columns["check_out_date"].DefaultCellStyle.Format = "yyyy-MM-dd";
                        guna2DataGridView_load_booking_dashoard.Columns["payment_date"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error loading payment dashboard: " + ex.Message);
            }
        }
        private void guna2DataGridView_load_booking_dashoard_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (guna2DataGridView_load_booking_dashoard.Columns[e.ColumnIndex].Name == "status")
            {
                if (e.Value != null)
                {
                    string status = e.Value.ToString();
                    if (status == "Completed")
                    {
                        e.CellStyle.BackColor = Color.LightGreen;
                        e.CellStyle.ForeColor = Color.Black;
                    }
                    else if (status == "Failed")
                    {
                        e.CellStyle.BackColor = Color.IndianRed;
                        e.CellStyle.ForeColor = Color.White;
                    }
                }
            }
        }
        private void guna2Button_load_new_booking_Click(object sender, EventArgs e)
        {
            Load_Payment_Data_Dashboard("Completed", 3);
        }
        private void guna2Button_load_confirm_Click(object sender, EventArgs e)
        {
            Load_Payment_Data_Dashboard("Completed", 10);
        }
        private void guna2Button_load_cancel_Click(object sender, EventArgs e)
        {
            Load_Payment_Data_Dashboard("Failed", 10);
        }
        // Saerch Payment
        private void guna2TextBox_search_payment_TextChanged(object sender, EventArgs e)
        {
            string searchText = guna2TextBox_search_payment.Text.Trim();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();

                    string query = @"
            SELECT 
                p.payment_id AS payment_id,
                g.full_name AS full_name,
                r.room_number AS room_number,
                b.check_in_date AS check_in_date,
                b.check_out_date AS check_out_date,
                p.amount AS amount,
                p.method AS method,
                p.status AS status,
                p.payment_date AS payment_date
            FROM payment p
            JOIN booking b ON p.booking_id = b.booking_id
            JOIN guest g ON b.guest_id = g.guest_id
            JOIN room r ON b.room_id = r.room_id
            WHERE g.full_name LIKE @search 
               OR r.room_number LIKE @search
               OR p.method LIKE @search
               OR p.status LIKE @search
            ORDER BY p.payment_date DESC
            LIMIT 20;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable searchTable = new DataTable();
                            adapter.Fill(searchTable);
                            guna2DataGridView_load_booking_dashoard.DataSource = searchTable;
                        }
                    }

                    // Re-apply column UI formatting
                    if (guna2DataGridView_load_booking_dashoard.Columns.Count > 0)
                    {
                        guna2DataGridView_load_booking_dashoard.Columns["payment_id"].Visible = false;
                        guna2DataGridView_load_booking_dashoard.Columns["full_name"].HeaderText = "Guest Name";
                        guna2DataGridView_load_booking_dashoard.Columns["room_number"].HeaderText = "Room Number";
                        guna2DataGridView_load_booking_dashoard.Columns["check_in_date"].HeaderText = "Check In";
                        guna2DataGridView_load_booking_dashoard.Columns["check_out_date"].HeaderText = "Check Out";
                        guna2DataGridView_load_booking_dashoard.Columns["amount"].HeaderText = "Amount Paid";
                        guna2DataGridView_load_booking_dashoard.Columns["method"].HeaderText = "Payment Method";
                        guna2DataGridView_load_booking_dashoard.Columns["status"].HeaderText = "Payment Status";
                        guna2DataGridView_load_booking_dashoard.Columns["payment_date"].HeaderText = "Payment Date";

                        guna2DataGridView_load_booking_dashoard.Columns["check_in_date"].DefaultCellStyle.Format = "yyyy-MM-dd";
                        guna2DataGridView_load_booking_dashoard.Columns["check_out_date"].DefaultCellStyle.Format = "yyyy-MM-dd";
                        guna2DataGridView_load_booking_dashoard.Columns["payment_date"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Search error: " + ex.Message);
            }
        }
        // Refresh All Data
        public void Refresh_Data()
        {
            Cell_all();
        }
    }
}