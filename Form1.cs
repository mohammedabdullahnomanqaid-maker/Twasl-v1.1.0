using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.IO;

namespace Project_Student
{
    public partial class Form1 : Form
    {
        string Filename = "Stuent.text";
        string BackupFile = "Backup_Stuent.text";

        string Seprator = "#";
        int selectindex;
        byte ClickCounter;
        string NewRecord;
        string currentID;
        bool isappear = true;
        bool IsSearch = false;

        public Form1()
        {
            InitializeComponent();
        }

        private int counter = 0;
        private void label1_Click(object sender, EventArgs e)
        {

        }

        void UploadForm()
        {
            cbSkills.RightToLeft = RightToLeft.Yes;
            picSubmit.Image = Properties.Resources.addIcon;
            picEdit.Image = Properties.Resources.editIcon;
            picDelete.Image = Properties.Resources.deleteIcon;
            picStudent.Image = Properties.Resources.male;
            picMaleIcon.Image = Properties.Resources.male;
            picFemalIcon.Image = Properties.Resources.femal;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            int i = 0;


            lbDate.Text = DateTime.Now.ToShortDateString();
            UploadForm();
            GetData();

            foreach (ListViewItem row in listView1.Items)
            {
                i++;
                if (i % 2 == 0)
                    row.BackColor = Color.White;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            lblClock.Text = DateTime.Now.ToString("hh:mm tt", CultureInfo.InvariantCulture);

        }

        private void lblClock_Click(object sender, EventArgs e)
        {

        }


        void Save(string ID, string name, string skills, string Gender, string date)
        {
            string Line = ID + Seprator + name + Seprator + skills + Seprator + Gender + Seprator + date;
            try
            {
                using (StreamWriter writer = new StreamWriter(Filename, true))
                {
                    writer.WriteLine(Line);
                }
                //
                File.Copy(Filename, BackupFile, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("تنبيه:يبدو ان ملف البيانات مفتوح يرجى اغلاقه والمحاوله مرة اخرى" + ex.Message,"مشكلة في الوصول الى الملف",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        }

        void GetData()
        {
            string[] data = new string[5];
            string line;
            if (!File.Exists(Filename))
                return;

            try
            {
                using (StreamReader reader = new StreamReader(Filename))
                {
                    while ((line = reader.ReadLine()) != null)
                    {
                        counter++;
                        lbNumberOfStudent.Text = counter.ToString();

                        data = line.Split('#');


                        ListViewItem item = new ListViewItem(data[0]);



                        item.SubItems.Add(data[1]);
                        item.SubItems.Add(data[2]);
                        item.SubItems.Add(data[3]);
                        item.SubItems.Add(data[4]);

                        if (Convert.ToString(data[3]) == "ذكر")
                        {
                            item.ImageIndex = 1;
                        }
                        else
                        {
                            item.ImageIndex = 0;
                        }
                        listView1.Items.Add(item);

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تنبيه:يبدو ان ملف البيانات مفتوح يرجى اغلاقه والمحاوله مرة اخرى" + ex.Message, "مشكلة في الوصول الى الملف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        void SaveInformation()
        {
            counter++;
            lbNumberOfStudent.Text = counter.ToString();
            tbName.Focus();
            string Gender = "";
            string skills = "";

            ListViewItem item = new ListViewItem(counter.ToString());

            if (rbMale.Checked)
            {

                Gender = "ذكر";
            }
            else
            {

                Gender = "انثى";
            }

            item.SubItems.Add(tbName.Text.Trim());
            item.SubItems.Add(cbSkills.Text.Trim());
            item.SubItems.Add(Gender.Trim());


            item.SubItems.Add(dtpRegister.Text.ToString());
            if (rbMale.Checked)
            {
                item.ImageIndex = 1;
            }
            else
            {
                item.ImageIndex = 0;
            }




            Save(Convert.ToString(counter), tbName.Text, cbSkills.Text, Gender, dtpRegister.Text.ToString());

            listView1.Items.Add(item);

            tbName.Focus();
            tbName.Clear();
            cbSkills.Text = "";
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveInformation();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbView.SelectedItem.ToString())
            {
                case "التفاصيل":
                    listView1.View = View.Details;
                    break;

                case "قائمة":
                    listView1.View = View.List;
                    break;

                case "لوحات":
                    listView1.View = View.Tile;
                    break;

                case "ايقونات صغيره":
                    listView1.View = View.SmallIcon;
                    break;

                case "ايقونات كبيرة":
                    listView1.View = View.LargeIcon;
                    break;
            }
        }

        void UploadFromFile()
        {
            counter = 0;
            string[] data = new string[5];
            string line;
            List<string[]> listData = new List<string[]>();

            try
            {
                using (StreamReader reader = new StreamReader(Filename))
                {
                    while ((line = reader.ReadLine()) != null)
                    {
                        data = line.Split('#');
                        listData.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تنبيه:يبدو ان ملف البيانات مفتوح يرجى اغلاقه والمحاوله مرة اخرى" + ex.Message, "مشكلة في الوصول الى الملف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            try
            {
                using (StreamWriter writer = new StreamWriter(Filename, false))
                {

                }
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("تنبيه:يبدو ان ملف البيانات مفتوح يرجى اغلاقه والمحاوله مرة اخرى" + ex.Message, "مشكلة في الوصول الى الملف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            foreach (string[] D in listData)
            {
                if (Convert.ToInt32(D[0]) != selectindex)//use selectindeces "[0]" to select the line that user in form
                {

                    Save(Convert.ToString(++counter), D[1], D[2], D[3], D[4]);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!AreUSure())
                return;

            if (listView1.Items.Count > 0)
            {
                ListViewItem item = listView1.SelectedItems[0];
                selectindex = Convert.ToInt32(item.SubItems[0].Text);
                listView1.Items.Remove(listView1.SelectedItems[0]);

                UploadFromFile();

                counter--;
                lbNumberOfStudent.Text = counter.ToString();

            }
        }

        void FillCard()
        {
            string Gender;

            if (listView1.SelectedItems.Count > 0)
            {


                ListViewItem item = listView1.SelectedItems[0];




                lbID.Text = item.SubItems[0].Text;
                lbName.Text = item.SubItems[1].Text;
                lbSkills.Text = item.SubItems[2].Text.Trim();
                lbGender.Text = item.SubItems[3].Text;
                lbRegisterDate.Text = item.SubItems[4].Text;
                picStudent.Image = listView1.LargeImageList.Images[item.ImageIndex];

            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ////if(!IsSearch)
            FillCard();
           

        }

        bool AreUSure()
        {
            if (MessageBox.Show("Are you sure ?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                return true;

            return false;
        }

        void UpdateRecord(string Gender)
        {
            ListViewItem item = listView1.SelectedItems[0];
            currentID = item.SubItems[0].Text;
            NewRecord += currentID + Seprator + tbName.Text + Seprator + cbSkills.Text + Seprator + Gender.Trim() + Seprator + dtpRegister.Text;

        }

        //'''
        void UpdateFile()
        {
            string line;
            string[] data;
            string Record;

            List<string[]> item = new List<string[]>();

            try
            {
                using (StreamReader reader = new StreamReader(Filename))
                {
                    while ((line = reader.ReadLine()) != null)
                    {
                        data = line.Split('#');
                        item.Add(data);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تنبيه:يبدو ان ملف البيانات مفتوح يرجى اغلاقه والمحاوله مرة اخرى" + ex.Message, "مشكلة في الوصول الى الملف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            try
            {
                using (StreamWriter writer = new StreamWriter(Filename, false))
                {

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تنبيه:يبدو ان ملف البيانات مفتوح يرجى اغلاقه والمحاوله مرة اخرى" + ex.Message, "مشكلة في الوصول الى الملف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            try
            {
                using (StreamWriter writer = new StreamWriter(Filename, true))
                {
                    foreach (string[] D in item)
                    {
                        line = D[0] + Seprator + D[1] + Seprator + D[2] + Seprator + D[3] + Seprator + D[4];
                        if (Convert.ToInt32(D[0]) != Convert.ToInt32(currentID))
                        {
                            Record = line;
                        }
                        else
                        {
                            Record = NewRecord;
                        }
                        writer.WriteLine(Record);
                    }
                }
                //
                File.Copy(Filename, BackupFile, true);

            }
            catch (Exception ex)
            {
                MessageBox.Show("تنبيه:يبدو ان ملف البيانات مفتوح يرجى اغلاقه والمحاوله مرة اخرى" + ex.Message, "مشكلة في الوصول الى الملف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        void FillForm()
        {
            tbName.Text = lbName.Text;
            cbSkills.Text = lbSkills.Text;
        }
        void EditInformation()
        {
            ClickCounter = 0;
            string Gender;


            if (listView1.SelectedItems.Count > 0)

            {

                ListViewItem item = listView1.SelectedItems[0];



                if (rbMale.Checked)
                {
                    item.ImageIndex = 1;
                    Gender = "ذكر";
                }
                else
                {
                    item.ImageIndex = 0;
                    Gender = "انثى";
                }


                item.SubItems[1].Text = tbName.Text;
                item.SubItems[2].Text = cbSkills.Text;
                item.SubItems[3].Text = Gender.Trim();

                UpdateRecord(Gender);
                UpdateFile();

            }
            FillCard();
            tbName.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            ClickCounter++;


            if (ClickCounter == 1)
                FillForm();

            if (ClickCounter == 2)
                EditInformation();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pnlSetting.Visible = isappear;
            isappear = !isappear;
        }

        private void btnAboutDr_MouseEnter(object sender, EventArgs e)
        {
            btnAboutDr.BackColor = Color.Blue;
        }

        private void btnAboutDr_MouseLeave(object sender, EventArgs e)
        {
            btnAboutDr.BackColor = Color.FromArgb(128, 128, 255);

        }

        private void btnAboutDev_MouseEnter(object sender, EventArgs e)
        {
            btnAboutDev.BackColor = Color.Blue;

        }

        private void btnAboutDev_MouseLeave(object sender, EventArgs e)
        {
            btnAboutDev.BackColor = Color.FromArgb(128, 128, 255);

        }

        private void btnAboutDr_Click(object sender, EventArgs e)
        {
            Form frm = new frmAboutDr();
            frm.ShowDialog();
        }

        private void btnAboutDev_Click(object sender, EventArgs e)
        {
            Form frm = new frmAboutDev();
            frm.ShowDialog();
        }

        private void btnSubmit_MouseEnter(object sender, EventArgs e)
        {
            clsUI.MauseEnterBtn(btnSubmit, 58, 25);
        }

        private void btnSubmit_MouseLeave(object sender, EventArgs e)
        {
            clsUI.MauseEnterBtn(btnSubmit, 58, 23);

        }

        private void btnEdit_MouseEnter(object sender, EventArgs e)
        {
            clsUI.MauseEnterBtn(btnEdit, 58, 25);

        }

        private void btnEdit_MouseLeave(object sender, EventArgs e)
        {
            clsUI.MauseEnterBtn(btnEdit, 58, 23);

        }

        private void btnDelete_MouseEnter(object sender, EventArgs e)
        {
            clsUI.MauseEnterBtn(btnDelete, 58, 25);

        }

        private void btnDelete_MouseLeave(object sender, EventArgs e)
        {
            clsUI.MauseEnterBtn(btnDelete, 58, 23);

        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            clsUI.MauseEnterBtn(button1, 58, 25);

        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            clsUI.MauseEnterBtn(button1, 58, 23);

        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        void FillForSearch()
        {
            listView1.Items.Clear();
            string line;
            string[] data;
            string Search = tbSearch.Text;


            try
            {
                using (StreamReader reader = new StreamReader(Filename))
                {
                    while ((line = reader.ReadLine()) != null)
                    {
                        data = line.Split('#');
                        if (data[1].Trim() == Search.Trim() || data[2].Trim() == Search.Trim())
                        {

                            ListViewItem itemW = new ListViewItem(data[0]);
                            itemW.SubItems.Add(data[1]);
                            itemW.SubItems.Add(data[2]);
                            itemW.SubItems.Add(data[3]);
                            itemW.SubItems.Add(data[4]);
                            if (Convert.ToString(data[3]) == "ذكر")
                            {
                                itemW.ImageIndex = 1;
                            }
                            else
                            {
                                itemW.ImageIndex = 0;
                            }
                            listView1.Items.Add(itemW);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تنبيه:يبدو ان ملف البيانات مفتوح يرجى اغلاقه والمحاوله مرة اخرى" + ex.Message, "مشكلة في الوصول الى الملف", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            FillForSearch();
           // IsSearch = true;
        }

        private void btnSearch_MouseEnter(object sender, EventArgs e)
        {
            clsUI.MauseEnterBtn(btnSearch, 58, 25);
        }

        private void btnSearch_MouseLeave(object sender, EventArgs e)
        {
            clsUI.MauseEnterBtn(btnSearch, 58, 23);

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lbID_Click(object sender, EventArgs e)
        {

        }

        private void gbCard_Enter(object sender, EventArgs e)
        {

        }
    }
}
