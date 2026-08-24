using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Project_Student
{
    public partial class frmAboutDr : Form
    {
        public frmAboutDr()
        {
            InitializeComponent();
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


        private void pictureBox2_Paint(object sender, PaintEventArgs e)
        {

          
                GraphicsPath path = new GraphicsPath();
                // رسم دائرة تمس حواف الـ PictureBox
                path.AddEllipse(0, 0, picDr.Width, picDr.Height);
            picDr.Region = new Region(path);
           
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Visit("https://wa.me/967773653701");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnAbout_MouseEnter(object sender, EventArgs e)
        {
            btnAbout.BackColor = Color.Gold;
            btnAbout.Size = new Size(75, 28);
        }

        private void btnAbout_MouseLeave(object sender, EventArgs e)
        {
            btnAbout.BackColor = Color.FromArgb(212,172,13);
            btnAbout.Size = new Size(75, 23);

        }

        private void btnSkills_MouseEnter(object sender, EventArgs e)
        {
            btnAbout.BackColor = Color.Gold;
            btnSkills.Size = new Size(75,28);
        }

        private void btnSkills_MouseLeave(object sender, EventArgs e)
        {
            btnAbout.BackColor = Color.FromArgb(212, 172, 13);
            btnSkills.Size=new Size(75, 23);
        }

        private void btnComunicate_MouseEnter(object sender, EventArgs e)
        {
            btnAbout.BackColor = Color.Gold;
            btnComunicate.Size = new Size(75, 28);
        }

        private void btnComunicate_MouseLeave(object sender, EventArgs e)
        {
            btnAbout.BackColor = Color.FromArgb(212, 172, 13);
            btnComunicate.Size = new Size(75, 23);
        }

        void BackColor(Button btn)
        {
            btnAbout.BackColor = Color.White;
            btnComunicate.BackColor = Color.White;
            btnSkills.BackColor = Color.White;
            btn.BackColor = Color.Goldenrod;
        }
        private void picTlegram_MouseEnter_1(object sender, EventArgs e)
        {
            clsUI.MauseEnter(picTlegram, 117, 95);

        }

        private void picTlegram_MouseLeave_1(object sender, EventArgs e)
        {
            clsUI.MauseLeave(picTlegram, 117, 89);

        }

        private void picWhats_MouseEnter_1(object sender, EventArgs e)
        {
            clsUI.MauseEnter(picWhats, 117, 100);

        }

        private void picWhats_MouseLeave_1(object sender, EventArgs e)
        {
            clsUI.MauseLeave(picWhats, 117, 94);

        }

        private void picFacebook_MouseEnter_1(object sender, EventArgs e)
        {
            clsUI.MauseEnter(picFacebook, 117, 113);

        }

        private void picFacebook_MouseLeave_1(object sender, EventArgs e)
        {
            clsUI.MauseLeave(picFacebook, 117, 107);

        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            BackColor(btnAbout);
        }

        private void btnSkills_Click(object sender, EventArgs e)
        {
            BackColor(btnSkills);

        }

        private void btnComunicate_Click(object sender, EventArgs e)
        {
            BackColor(btnComunicate);

        }

        private void picWhats_Click(object sender, EventArgs e)
        {
            Visit("https://wa.me/967773653701");
        }
    }
}
