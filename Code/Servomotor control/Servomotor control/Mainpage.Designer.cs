namespace Servomotor_control
{
    partial class Mainpage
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
            this.Label_UserID = new System.Windows.Forms.Label();
            this.Label_Password = new System.Windows.Forms.Label();
            this.textBox_UserID = new System.Windows.Forms.TextBox();
            this.textBox_Password = new System.Windows.Forms.TextBox();
            this.checkBox_showpassword = new System.Windows.Forms.CheckBox();
            this.button_Enter = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem_Functions = new System.Windows.Forms.ToolStripMenuItem();
            this.techCallingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.emergencyStopToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Title = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label_time = new System.Windows.Forms.Label();
            this.label_date = new System.Windows.Forms.Label();
            this.button_quit = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Label_UserID
            // 
            this.Label_UserID.AutoSize = true;
            this.Label_UserID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_UserID.Location = new System.Drawing.Point(122, 224);
            this.Label_UserID.Name = "Label_UserID";
            this.Label_UserID.Size = new System.Drawing.Size(56, 16);
            this.Label_UserID.TabIndex = 0;
            this.Label_UserID.Text = "UserID";
            this.Label_UserID.Click += new System.EventHandler(this.label1_Click);
            // 
            // Label_Password
            // 
            this.Label_Password.AutoSize = true;
            this.Label_Password.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label_Password.Location = new System.Drawing.Point(122, 261);
            this.Label_Password.Name = "Label_Password";
            this.Label_Password.Size = new System.Drawing.Size(76, 16);
            this.Label_Password.TabIndex = 1;
            this.Label_Password.Text = "Password";
            this.Label_Password.Click += new System.EventHandler(this.Label_Password_Click);
            // 
            // textBox_UserID
            // 
            this.textBox_UserID.Location = new System.Drawing.Point(220, 219);
            this.textBox_UserID.Name = "textBox_UserID";
            this.textBox_UserID.Size = new System.Drawing.Size(149, 20);
            this.textBox_UserID.TabIndex = 2;
            this.textBox_UserID.TextChanged += new System.EventHandler(this.textBox_UserID_TextChanged);
            // 
            // textBox_Password
            // 
            this.textBox_Password.Location = new System.Drawing.Point(220, 261);
            this.textBox_Password.Name = "textBox_Password";
            this.textBox_Password.Size = new System.Drawing.Size(149, 20);
            this.textBox_Password.TabIndex = 3;
            this.textBox_Password.UseSystemPasswordChar = true;
            this.textBox_Password.TextChanged += new System.EventHandler(this.textBox_Password_TextChanged);
            this.textBox_Password.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox_Password_KeyDown);
            // 
            // checkBox_showpassword
            // 
            this.checkBox_showpassword.AutoSize = true;
            this.checkBox_showpassword.Location = new System.Drawing.Point(399, 264);
            this.checkBox_showpassword.Name = "checkBox_showpassword";
            this.checkBox_showpassword.Size = new System.Drawing.Size(99, 17);
            this.checkBox_showpassword.TabIndex = 4;
            this.checkBox_showpassword.Text = "ShowPassword";
            this.checkBox_showpassword.UseVisualStyleBackColor = true;
            this.checkBox_showpassword.CheckedChanged += new System.EventHandler(this.checkBox_showpassword_CheckedChanged);
            // 
            // button_Enter
            // 
            this.button_Enter.Location = new System.Drawing.Point(220, 345);
            this.button_Enter.Name = "button_Enter";
            this.button_Enter.Size = new System.Drawing.Size(150, 40);
            this.button_Enter.TabIndex = 5;
            this.button_Enter.Text = "Enter";
            this.button_Enter.UseVisualStyleBackColor = true;
            this.button_Enter.Click += new System.EventHandler(this.button1_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem_Functions});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(584, 24);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem_Functions
            // 
            this.toolStripMenuItem_Functions.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.techCallingToolStripMenuItem,
            this.emergencyStopToolStripMenuItem});
            this.toolStripMenuItem_Functions.Name = "toolStripMenuItem_Functions";
            this.toolStripMenuItem_Functions.Size = new System.Drawing.Size(71, 20);
            this.toolStripMenuItem_Functions.Text = "Functions";
            // 
            // techCallingToolStripMenuItem
            // 
            this.techCallingToolStripMenuItem.Name = "techCallingToolStripMenuItem";
            this.techCallingToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.techCallingToolStripMenuItem.Text = "Tech Calling ";
            this.techCallingToolStripMenuItem.Click += new System.EventHandler(this.techCallingToolStripMenuItem_Click);
            // 
            // emergencyStopToolStripMenuItem
            // 
            this.emergencyStopToolStripMenuItem.Name = "emergencyStopToolStripMenuItem";
            this.emergencyStopToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.emergencyStopToolStripMenuItem.Text = "Emergency Stop";
            // 
            // Title
            // 
            this.Title.AutoSize = true;
            this.Title.Font = new System.Drawing.Font("Arial Narrow", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Title.Location = new System.Drawing.Point(106, 131);
            this.Title.Name = "Title";
            this.Title.Size = new System.Drawing.Size(131, 31);
            this.Title.TabIndex = 7;
            this.Title.Text = "User Login";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(121, 171);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(341, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "Your login credentials are required for safety concerns. ";
            // 
            // label_time
            // 
            this.label_time.AutoSize = true;
            this.label_time.Location = new System.Drawing.Point(66, 687);
            this.label_time.Name = "label_time";
            this.label_time.Size = new System.Drawing.Size(30, 13);
            this.label_time.TabIndex = 9;
            this.label_time.Text = "Time";
            this.label_time.Click += new System.EventHandler(this.label_time_Click);
            // 
            // label_date
            // 
            this.label_date.AutoSize = true;
            this.label_date.Location = new System.Drawing.Point(12, 687);
            this.label_date.Name = "label_date";
            this.label_date.Size = new System.Drawing.Size(30, 13);
            this.label_date.TabIndex = 10;
            this.label_date.Text = "Date";
            // 
            // button_quit
            // 
            this.button_quit.Location = new System.Drawing.Point(219, 407);
            this.button_quit.Name = "button_quit";
            this.button_quit.Size = new System.Drawing.Size(150, 40);
            this.button_quit.TabIndex = 11;
            this.button_quit.Text = "Quit";
            this.button_quit.UseVisualStyleBackColor = true;
            this.button_quit.Click += new System.EventHandler(this.button_quit_Click);
            // 
            // Mainpage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 761);
            this.Controls.Add(this.button_quit);
            this.Controls.Add(this.label_date);
            this.Controls.Add(this.label_time);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Title);
            this.Controls.Add(this.button_Enter);
            this.Controls.Add(this.checkBox_showpassword);
            this.Controls.Add(this.textBox_Password);
            this.Controls.Add(this.textBox_UserID);
            this.Controls.Add(this.Label_Password);
            this.Controls.Add(this.Label_UserID);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Mainpage";
            this.Text = "Control Panel";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Label_UserID;
        private System.Windows.Forms.Label Label_Password;
        private System.Windows.Forms.TextBox textBox_UserID;
        private System.Windows.Forms.TextBox textBox_Password;
        private System.Windows.Forms.CheckBox checkBox_showpassword;
        private System.Windows.Forms.Button button_Enter;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_Functions;
        private System.Windows.Forms.ToolStripMenuItem techCallingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem emergencyStopToolStripMenuItem;
        private System.Windows.Forms.Label Title;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label_time;
        private System.Windows.Forms.Label label_date;
        private System.Windows.Forms.Button button_quit;
    }
}

