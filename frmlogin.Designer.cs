namespace ASSIGNMENT.allfrm
{
    partial class frmlogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.guna2ProgressIndicator1 = new Guna.UI2.WinForms.Guna2ProgressIndicator();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2CustomCheckBox_save = new Guna.UI2.WinForms.Guna2CustomCheckBox();
            this.pictureBox1_show_password = new System.Windows.Forms.PictureBox();
            this.guna2Button_login = new Guna.UI2.WinForms.Guna2Button();
            this.guna2TextBox1_password = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2TextBox1_username = new Guna.UI2.WinForms.Guna2TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.Message_Enter = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.Message_Connecting_MySql = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.Message_User_Pass = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.Message_Success = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.guna2CustomGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1_show_password)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 15;
            this.guna2Elipse1.TargetControl = this;
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2ProgressIndicator1);
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2PictureBox1);
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2CustomCheckBox_save);
            this.guna2CustomGradientPanel1.Controls.Add(this.pictureBox1_show_password);
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2Button_login);
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2TextBox1_password);
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2TextBox1_username);
            this.guna2CustomGradientPanel1.Controls.Add(this.label2);
            this.guna2CustomGradientPanel1.Controls.Add(this.label1);
            this.guna2CustomGradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CustomGradientPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(78)))), ((int)(((byte)(214)))));
            this.guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(77)))), ((int)(((byte)(155)))));
            this.guna2CustomGradientPanel1.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(104)))), ((int)(((byte)(220)))));
            this.guna2CustomGradientPanel1.FillColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(78)))), ((int)(((byte)(214)))));
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(410, 520);
            this.guna2CustomGradientPanel1.TabIndex = 0;
            // 
            // guna2ProgressIndicator1
            // 
            this.guna2ProgressIndicator1.AutoStart = true;
            this.guna2ProgressIndicator1.BackColor = System.Drawing.Color.Transparent;
            this.guna2ProgressIndicator1.Location = new System.Drawing.Point(185, 402);
            this.guna2ProgressIndicator1.Name = "guna2ProgressIndicator1";
            this.guna2ProgressIndicator1.Size = new System.Drawing.Size(40, 40);
            this.guna2ProgressIndicator1.TabIndex = 21;
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.guna2PictureBox1.Image = global::ASSIGNMENT.Properties.Resources.User_login;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(145, 23);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(120, 120);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 20;
            this.guna2PictureBox1.TabStop = false;
            this.guna2PictureBox1.UseTransparentBackground = true;
            // 
            // guna2CustomCheckBox_save
            // 
            this.guna2CustomCheckBox_save.Animated = true;
            this.guna2CustomCheckBox_save.BackColor = System.Drawing.Color.Transparent;
            this.guna2CustomCheckBox_save.CheckedState.BorderColor = System.Drawing.Color.White;
            this.guna2CustomCheckBox_save.CheckedState.BorderRadius = 3;
            this.guna2CustomCheckBox_save.CheckedState.BorderThickness = 1;
            this.guna2CustomCheckBox_save.CheckedState.FillColor = System.Drawing.Color.Transparent;
            this.guna2CustomCheckBox_save.Cursor = System.Windows.Forms.Cursors.Default;
            this.guna2CustomCheckBox_save.ForeColor = System.Drawing.Color.Transparent;
            this.guna2CustomCheckBox_save.Location = new System.Drawing.Point(68, 351);
            this.guna2CustomCheckBox_save.Name = "guna2CustomCheckBox_save";
            this.guna2CustomCheckBox_save.ShadowDecoration.BorderRadius = 3;
            this.guna2CustomCheckBox_save.ShadowDecoration.Color = System.Drawing.Color.White;
            this.guna2CustomCheckBox_save.Size = new System.Drawing.Size(20, 20);
            this.guna2CustomCheckBox_save.TabIndex = 19;
            this.guna2CustomCheckBox_save.Text = "Remember Me";
            this.guna2CustomCheckBox_save.UncheckedState.BorderColor = System.Drawing.Color.White;
            this.guna2CustomCheckBox_save.UncheckedState.BorderRadius = 3;
            this.guna2CustomCheckBox_save.UncheckedState.BorderThickness = 1;
            this.guna2CustomCheckBox_save.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.guna2CustomCheckBox_save.UseTransparentBackground = true;
            // 
            // pictureBox1_show_password
            // 
            this.pictureBox1_show_password.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(87)))), ((int)(((byte)(205)))));
            this.pictureBox1_show_password.Cursor = System.Windows.Forms.Cursors.Default;
            this.pictureBox1_show_password.Image = global::ASSIGNMENT.Properties.Resources.hide;
            this.pictureBox1_show_password.Location = new System.Drawing.Point(311, 304);
            this.pictureBox1_show_password.Name = "pictureBox1_show_password";
            this.pictureBox1_show_password.Size = new System.Drawing.Size(25, 25);
            this.pictureBox1_show_password.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1_show_password.TabIndex = 18;
            this.pictureBox1_show_password.TabStop = false;
            this.pictureBox1_show_password.Click += new System.EventHandler(this.pictureBox1_show_password_Click);
            // 
            // guna2Button_login
            // 
            this.guna2Button_login.Animated = true;
            this.guna2Button_login.AutoRoundedCorners = true;
            this.guna2Button_login.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button_login.BorderColor = System.Drawing.Color.White;
            this.guna2Button_login.BorderRadius = 24;
            this.guna2Button_login.BorderThickness = 1;
            this.guna2Button_login.Cursor = System.Windows.Forms.Cursors.Default;
            this.guna2Button_login.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button_login.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button_login.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button_login.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button_login.FillColor = System.Drawing.Color.Transparent;
            this.guna2Button_login.Font = new System.Drawing.Font("AKbalthom Kbach", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button_login.ForeColor = System.Drawing.Color.White;
            this.guna2Button_login.ImageSize = new System.Drawing.Size(15, 15);
            this.guna2Button_login.Location = new System.Drawing.Point(151, 397);
            this.guna2Button_login.Name = "guna2Button_login";
            this.guna2Button_login.Size = new System.Drawing.Size(114, 50);
            this.guna2Button_login.TabIndex = 17;
            this.guna2Button_login.Text = "Login";
            this.guna2Button_login.UseTransparentBackground = true;
            this.guna2Button_login.Click += new System.EventHandler(this.guna2Button_login_Click);
            // 
            // guna2TextBox1_password
            // 
            this.guna2TextBox1_password.BackColor = System.Drawing.Color.Transparent;
            this.guna2TextBox1_password.BorderRadius = 8;
            this.guna2TextBox1_password.Cursor = System.Windows.Forms.Cursors.Default;
            this.guna2TextBox1_password.DefaultText = "";
            this.guna2TextBox1_password.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.guna2TextBox1_password.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.guna2TextBox1_password.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox1_password.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox1_password.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(87)))), ((int)(((byte)(205)))));
            this.guna2TextBox1_password.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox1_password.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.guna2TextBox1_password.ForeColor = System.Drawing.Color.White;
            this.guna2TextBox1_password.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox1_password.IconLeft = global::ASSIGNMENT.Properties.Resources.password;
            this.guna2TextBox1_password.IconLeftOffset = new System.Drawing.Point(5, 0);
            this.guna2TextBox1_password.IconLeftSize = new System.Drawing.Size(21, 21);
            this.guna2TextBox1_password.Location = new System.Drawing.Point(65, 294);
            this.guna2TextBox1_password.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.guna2TextBox1_password.Name = "guna2TextBox1_password";
            this.guna2TextBox1_password.PlaceholderText = "Password";
            this.guna2TextBox1_password.SelectedText = "";
            this.guna2TextBox1_password.Size = new System.Drawing.Size(280, 43);
            this.guna2TextBox1_password.TabIndex = 16;
            // 
            // guna2TextBox1_username
            // 
            this.guna2TextBox1_username.BackColor = System.Drawing.Color.Transparent;
            this.guna2TextBox1_username.BorderRadius = 8;
            this.guna2TextBox1_username.Cursor = System.Windows.Forms.Cursors.Default;
            this.guna2TextBox1_username.DefaultText = "";
            this.guna2TextBox1_username.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.guna2TextBox1_username.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.guna2TextBox1_username.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox1_username.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox1_username.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(87)))), ((int)(((byte)(205)))));
            this.guna2TextBox1_username.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox1_username.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.guna2TextBox1_username.ForeColor = System.Drawing.Color.White;
            this.guna2TextBox1_username.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox1_username.IconLeft = global::ASSIGNMENT.Properties.Resources.usernsme;
            this.guna2TextBox1_username.IconLeftOffset = new System.Drawing.Point(5, 0);
            this.guna2TextBox1_username.IconLeftSize = new System.Drawing.Size(21, 21);
            this.guna2TextBox1_username.Location = new System.Drawing.Point(65, 213);
            this.guna2TextBox1_username.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.guna2TextBox1_username.Name = "guna2TextBox1_username";
            this.guna2TextBox1_username.PlaceholderText = "Username";
            this.guna2TextBox1_username.SelectedText = "";
            this.guna2TextBox1_username.Size = new System.Drawing.Size(280, 43);
            this.guna2TextBox1_username.TabIndex = 15;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("AKbalthom Seoul", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(93, 350);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 24);
            this.label2.TabIndex = 13;
            this.label2.Text = "Remember Me";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Algerian", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(160, 140);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 31);
            this.label1.TabIndex = 14;
            this.label1.Text = "Login";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 2500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Message_Enter
            // 
            this.Message_Enter.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            this.Message_Enter.Caption = "Login";
            this.Message_Enter.Icon = Guna.UI2.WinForms.MessageDialogIcon.Warning;
            this.Message_Enter.Parent = this;
            this.Message_Enter.Style = Guna.UI2.WinForms.MessageDialogStyle.Dark;
            this.Message_Enter.Text = "Please enter username and password...";
            // 
            // Message_Connecting_MySql
            // 
            this.Message_Connecting_MySql.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            this.Message_Connecting_MySql.Caption = "Login";
            this.Message_Connecting_MySql.Icon = Guna.UI2.WinForms.MessageDialogIcon.Error;
            this.Message_Connecting_MySql.Parent = this;
            this.Message_Connecting_MySql.Style = Guna.UI2.WinForms.MessageDialogStyle.Dark;
            this.Message_Connecting_MySql.Text = "Error connecting to database...";
            // 
            // Message_User_Pass
            // 
            this.Message_User_Pass.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            this.Message_User_Pass.Caption = "Login";
            this.Message_User_Pass.Icon = Guna.UI2.WinForms.MessageDialogIcon.Error;
            this.Message_User_Pass.Parent = this;
            this.Message_User_Pass.Style = Guna.UI2.WinForms.MessageDialogStyle.Dark;
            this.Message_User_Pass.Text = "Invalid username or password...";
            // 
            // Message_Success
            // 
            this.Message_Success.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            this.Message_Success.Caption = "Login";
            this.Message_Success.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
            this.Message_Success.Parent = null;
            this.Message_Success.Style = Guna.UI2.WinForms.MessageDialogStyle.Dark;
            this.Message_Success.Text = "Login successful…";
            // 
            // frmlogin
            // 
            this.AcceptButton = this.guna2Button_login;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(410, 520);
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmlogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmlogin";
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.guna2CustomGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1_show_password)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2CustomCheckBox guna2CustomCheckBox_save;
        private System.Windows.Forms.PictureBox pictureBox1_show_password;
        private Guna.UI2.WinForms.Guna2Button guna2Button_login;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox1_password;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox1_username;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2ProgressIndicator guna2ProgressIndicator1;
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2MessageDialog Message_Enter;
        private Guna.UI2.WinForms.Guna2MessageDialog Message_Connecting_MySql;
        private Guna.UI2.WinForms.Guna2MessageDialog Message_User_Pass;
        private Guna.UI2.WinForms.Guna2MessageDialog Message_Success;
    }
}