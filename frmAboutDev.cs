using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Student
{
    public partial class frmAboutDev : Form
    {
        public frmAboutDev()
        {
            InitializeComponent();
        }

        private void frmAboutDev_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(225, 229, 234);

        }

        void Visit(string URL)
        {





            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = URL,
                    UseShellExecute = true,

                }

                    );

            }

            catch (Exception ex)
            {
                MessageBox.Show("Sorry , Faild");
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Visit("https://wa.me/967783020427");
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Visit("https://t.me/mohammedabdullahnoman");

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Visit("https://www.instagram.com/1m._i_t");

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Visit("https://www.linkedin.com/in/dev-moh-noman?utm_source=share_via&utm_content=profile&utm_medium=member_android");

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Visit("https://github.com/mohammedabdullahnomanqaid-maker");

        }


        private void pictureBox2_MouseEnter(object sender, EventArgs e)
        {
            clsUI.MauseEnter(pictureBox2, 136, 82);
        }

        private void pictureBox2_MouseLeave(object sender, EventArgs e)
        {
            clsUI.MauseLeave(pictureBox2, 136, 77);

        }

        private void pictureBox3_MouseEnter(object sender, EventArgs e)
        {
            clsUI.MauseEnter(pictureBox3, 136, 82);

        }

        private void pictureBox3_MouseLeave(object sender, EventArgs e)
        {
            clsUI.MauseLeave(pictureBox3, 136, 77);

        }

        private void pictureBox4_MouseEnter(object sender, EventArgs e)
        {
            clsUI.MauseEnter(pictureBox4, 136, 82);

        }

        private void pictureBox4_MouseLeave(object sender, EventArgs e)
        {
            clsUI.MauseLeave(pictureBox4, 136, 77);

        }

        private void pictureBox5_MouseEnter(object sender, EventArgs e)
        {
            clsUI.MauseEnter(pictureBox5, 136, 82);

        }

        private void pictureBox5_MouseLeave(object sender, EventArgs e)
        {
            clsUI.MauseLeave(pictureBox5,136,77);

        }

        private void pictureBox6_MouseEnter(object sender, EventArgs e)
        {
            clsUI.MauseEnter(pictureBox6, 136, 82);

        }

        private void pictureBox6_MouseLeave(object sender, EventArgs e)
        {
            clsUI.MauseLeave(pictureBox6, 136, 77);

        }
    }
}
