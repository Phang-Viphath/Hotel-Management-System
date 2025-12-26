using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using Newtonsoft.Json;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using System.Windows.Forms;
using System.IO;

namespace ASSIGNMENT.allfrm
{
    public partial class frmlogin : Form
    {
        private string settingsFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HotelManagement", "login_settings.json");
        public frmlogin()
        {
            InitializeComponent();
            Show_Password();
            Load_Saved_Login();
            guna2ProgressIndicator1.Visible = false;
            timer1.Stop();
        }
        // show/hide password
        private void pictureBox1_show_password_Click(object sender, EventArgs e)
        {
            Show_Password();
        }
        private void Show_Password()
        {
            if (guna2TextBox1_password.UseSystemPasswordChar)
            {
                guna2TextBox1_password.UseSystemPasswordChar = false;
                pictureBox1_show_password.Image = Properties.Resources.view;
            }
            else
            {
                guna2TextBox1_password.UseSystemPasswordChar = true;
                pictureBox1_show_password.Image = Properties.Resources.hide;
            }
        }
        // login button
        private void guna2Button_login_Click(object sender, EventArgs e)
        {
            guna2Button_login.Text = "";
            string username = guna2TextBox1_username.Text.Trim();
            string password = guna2TextBox1_password.Text.Trim();

            if (username == "" || password == "")
            {
                guna2Button_login.Text = "Login";
                Message_Enter.Show();
                return;
            }
            guna2ProgressIndicator1.Visible = true;
            timer1.Start();
        }
        // timer tick for progress bar
        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            Check_Login();
        }
        // check login
        private void Check_Login()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Properties.Settings.Default.SQL))
                {
                    connection.Open();

                    string query = "SELECT full_name, role FROM users WHERE full_name=@full_name AND pin_code=@pin_code AND status='active'";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@full_name", guna2TextBox1_username.Text.Trim());
                        cmd.Parameters.AddWithValue("@pin_code", guna2TextBox1_password.Text.Trim());

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string Username = reader["full_name"].ToString();
                                string Role = reader["role"].ToString();
                                Save_Login();
                                guna2ProgressIndicator1.Visible = false;
                                guna2Button_login.Text = "Login";
                                //Message_Success.Show();
                                frmhotelmanagementsystem dashboard = new frmhotelmanagementsystem(Username, Role);
                                dashboard.Show();
                                this.Hide();
                            }
                            else
                            {
                                guna2ProgressIndicator1.Visible = false;
                                guna2Button_login.Text = "Login";
                                Message_User_Pass.Show();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                guna2ProgressIndicator1.Visible = false;
                guna2Button_login.Text = "Login";
                Message_Connecting_MySql.Show();
            }
        }
        // save login
        private void Save_Login()
        {
            try
            {
                var settings = new LoginSettings
                {
                    SavedUsername = guna2CustomCheckBox_save.Checked ? guna2TextBox1_username.Text.Trim() : "",
                    SavedPassword = guna2CustomCheckBox_save.Checked ? guna2TextBox1_password.Text.Trim() : "",
                    RememberMe = guna2CustomCheckBox_save.Checked
                };

                File.WriteAllText(settingsFilePath,
                    JsonConvert.SerializeObject(settings, Formatting.Indented));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving login: " + ex.Message);
            }
        }
        // uncheck save login
        private void guna2CustomCheckBox_save_Click(object sender, EventArgs e)
        {
            if (!guna2CustomCheckBox_save.Checked)
            {
                try
                {
                    if (File.Exists(settingsFilePath))
                        File.Delete(settingsFilePath);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error clearing saved credentials: " + ex.Message);
                }
            }
        }
        // load saved login
        private void Load_Saved_Login()
        {
            try
            {
                if (File.Exists(settingsFilePath))
                {
                    string json = File.ReadAllText(settingsFilePath);
                    var settings = JsonConvert.DeserializeObject<LoginSettings>(json);

                    if (settings != null && settings.RememberMe)
                    {
                        guna2TextBox1_username.Text = settings.SavedUsername;
                        guna2TextBox1_password.Text = settings.SavedPassword;
                        guna2CustomCheckBox_save.Checked = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading saved login: " + ex.Message);
            }
        }
        // login settings class
        public class LoginSettings
        {
            public string SavedUsername { get; set; } = "";
            public string SavedPassword { get; set; } = "";
            public bool RememberMe { get; set; } = false;
        }
    }
}