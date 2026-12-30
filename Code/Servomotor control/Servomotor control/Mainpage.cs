using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tulpep.NotificationWindow;
using System.Windows.Forms;

namespace Servomotor_control
{
    public partial class Mainpage : Form
    {
        public Mainpage()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Label_Password_Click(object sender, EventArgs e)
        {

        }

        private void textBox_UserID_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_Password_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void checkBox_showpassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_showpassword.Checked)
            {
                textBox_Password.UseSystemPasswordChar = false;
            }
            else
            {
                textBox_Password.UseSystemPasswordChar = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox_Password.Text == "wang19970125.")
            {
                PopupNotifier popup = new PopupNotifier();
                popup.Image = Properties.Resources.iconfinder_Authorization_Manager_3589941;
                popup.TitleText = "Authorize Success!";
                popup.ContentText = "Welcome, Lance";
                popup.Popup();



                
                Servomotor_second_page Second_page = new Servomotor_second_page();
                this.Hide();
                Second_page.ShowDialog();
            }
            else if (textBox_Password.Text == null)
            {
               MessageBox.Show("Password is Incorrect! ", "ALERT! Access Denied");
            }

            else
            {
                MessageBox.Show("Password is Incorrect! ", "ALERT! Access Denied");
                //this.Hide();



            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label_time.Text = DateTime.Now.ToShortTimeString();
            label_date.Text = DateTime.Now.ToShortDateString();
        }

        private void textBox_Password_KeyDown(object sender, KeyEventArgs e)
        {
            textBox_Password.UseSystemPasswordChar = true;
            if (e.KeyValue == (char)Keys.Enter)
            {
                if (textBox_Password.Text == "wang19970125.")
                {
                    DialogResult dialog = MessageBox.Show("Do You Want To Terminate The Machine?", "ALERT! Please Operate under the Guidance of the Professional!", MessageBoxButtons.YesNo);
                    if (dialog == DialogResult.Yes)
                    { Application.Exit(); }
                    else if (dialog == DialogResult.No)
                    {
                    }


                   // Servocontrol_second_page Second_page = new Servocontrol_second_page();
                    //this.Hide();
                    //Second_page.ShowDialog();

                }
                else
                {
                    MessageBox.Show("Password is incorrect! ", "Access Denied");
                    //this.Hide();
                }

            }
        }

        private void techCallingToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label_time_Click(object sender, EventArgs e)
        {
            
         

        }

        private void button_quit_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Do You Want To Terminate The Machine?" , "ALERT! Please Operate under the Guidance of the Professional!",MessageBoxButtons.YesNo);
            if (dialog == DialogResult.Yes)
            { Application.Exit(); }
            else if (dialog == DialogResult.No)
            { 
            }
        }
    }
}
