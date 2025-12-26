using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace ASSIGNMENT.allfrm
{
    public partial class frmhotelinfo : Form
    {
        private int hotelId = 0;
        private byte[] logoBytes = null;

        public frmhotelinfo()
        {
            InitializeComponent();
            guna2PictureBox_image.BackColor = Color.Transparent;
            LoadHotelInfo();
        }

        private void LoadHotelInfo()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    connection.Open();
                    string query = "SELECT * FROM hotel_info ORDER BY id ASC LIMIT 1;";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            hotelId = reader.GetInt32("id");
                            label_name_hotel.Text = reader["hotel_name"].ToString();
                            label_addrass.Text = reader["address"].ToString();
                            label_phone.Text = reader["phone"].ToString();
                            label_gmail.Text = reader["email"].ToString();
                            label_tax.Text = reader["tax_id"].ToString();

                            if (reader["logo_path"] != DBNull.Value)
                            {
                                logoBytes = reader["logo_path"] as byte[];
                                if (logoBytes != null && logoBytes.Length > 0)
                                {
                                    using (MemoryStream ms = new MemoryStream(logoBytes))
                                    {
                                        Image original = Image.FromStream(ms);
                                        guna2PictureBox_image.Image = MakeSemiTransparent(original, 0.82f);
                                    }
                                }
                                else
                                {
                                    SetDefaultImage();
                                }
                            }
                            else
                            {
                                SetDefaultImage();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading hotel info: " + ex.Message);
            }
        }
        private Image MakeSemiTransparent(Image original, float opacity = 0.82f)
        {
            if (original == null) return null;

            Bitmap bmp = new Bitmap(original.Width, original.Height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);

                ColorMatrix matrix = new ColorMatrix();

                using (ImageAttributes attributes = new ImageAttributes())
                {
                    attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                    g.DrawImage(original,
                                new Rectangle(0, 0, bmp.Width, bmp.Height),
                                0, 0, original.Width, original.Height,
                                GraphicsUnit.Pixel, attributes);
                }
            }
            return bmp;
        }

        private void guna2PictureBox_image_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Select Hotel Logo";
                if (openFileDialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    byte[] originalImage = File.ReadAllBytes(openFileDialog.FileName);
                    byte[] resizedImage = ResizeImage(originalImage, 150, 150);
                    Image semiTransparentImg = MakeSemiTransparent(Image.FromStream(new MemoryStream(resizedImage)), 0.82f);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        semiTransparentImg.Save(ms, ImageFormat.Png);
                        resizedImage = ms.ToArray();
                    }

                    UpdateProfileImage(resizedImage);
                    guna2PictureBox_image.Image = MakeSemiTransparent(Image.FromStream(new MemoryStream(resizedImage)), 0.82f);
                    guna2PictureBox_image.BackColor = Color.Transparent;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating profile image: " + ex.Message);
                }
            }
        }

        private byte[] ResizeImage(byte[] originalImageBytes, int width, int height)
        {
            using (MemoryStream input = new MemoryStream(originalImageBytes))
            using (Image original = Image.FromStream(input))
            using (Bitmap resized = new Bitmap(width, height))
            using (Graphics g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;

                g.DrawImage(original, 0, 0, width, height);

                using (MemoryStream output = new MemoryStream())
                {
                    resized.Save(output, ImageFormat.Png);
                    return output.ToArray();
                }
            }
        }

        private void UpdateProfileImage(byte[] imageBytes)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string query = "UPDATE hotel_info SET logo_path = @logo WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@logo", imageBytes);
                        cmd.Parameters.AddWithValue("@id", hotelId);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                            MessageBox.Show("No rows updated - check hotel ID.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error while updating logo: " + ex.Message);
            }
        }

        private void SetDefaultImage()
        {
            try
            {
                guna2PictureBox_image.Image = Properties.Resources.account;
                guna2PictureBox_image.BackColor = Color.Transparent;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error setting default image: " + ex.Message);
            }
        }

        private void PromptEdit(string title, Label targetLabel, string columnName)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 320;
                prompt.Height = 150;
                prompt.Text = title;
                prompt.StartPosition = FormStartPosition.CenterScreen;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;

                Label lbl = new Label { Text = title + ":", Left = 20, Top = 10, AutoSize = true };
                TextBox txt = new TextBox { Left = 20, Top = 35, Width = 260, Text = targetLabel.Text };
                Button btnSave = new Button { Text = "Save", Left = 130, Top = 75, Width = 80, DialogResult = DialogResult.OK };
                Button btnCancel = new Button { Text = "Cancel", Left = 220, Top = 75, Width = 80, DialogResult = DialogResult.Cancel };

                prompt.Controls.Add(lbl);
                prompt.Controls.Add(txt);
                prompt.Controls.Add(btnSave);
                prompt.Controls.Add(btnCancel);

                prompt.AcceptButton = btnSave;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog() == DialogResult.OK)
                {
                    string newValue = txt.Text.Trim();
                    if (!string.IsNullOrWhiteSpace(newValue))
                    {
                        targetLabel.Text = newValue;
                        UpdateHotelInfo(columnName, newValue);
                    }
                }
            }
        }

        private void UpdateHotelInfo(string columnName, string value)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    conn.Open();
                    string query = $"UPDATE hotel_info SET {columnName} = @val WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@val", value);
                        cmd.Parameters.AddWithValue("@id", hotelId);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                            MessageBox.Show($"Update failed for {columnName} - no matching record.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating {columnName}: " + ex.Message);
            }
        }

        private void label_name_hotel_Click(object sender, EventArgs e) => PromptEdit("Hotel Name", label_name_hotel, "hotel_name");
        private void label_addrass_Click(object sender, EventArgs e) => PromptEdit("Address", label_addrass, "address");
        private void label_phone_Click(object sender, EventArgs e) => PromptEdit("Phone Number", label_phone, "phone");
        private void label_gmail_Click(object sender, EventArgs e) => PromptEdit("Email", label_gmail, "email");
        private void label_tax_Click(object sender, EventArgs e) => PromptEdit("Tax ID", label_tax, "tax_id");
    }
}