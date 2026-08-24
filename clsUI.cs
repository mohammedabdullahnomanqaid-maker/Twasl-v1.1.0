using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Student
{
    class clsUI
    {
        
        static public void MauseEnter(PictureBox pic,short Length,short wideth)
        {
            pic.Size = new System.Drawing.Size(Length, wideth);
        }

        static public void MauseLeave(PictureBox pic, short Length, short wideth)
        {
            pic.Size = new System.Drawing.Size(Length, wideth);

        }

        static public void MauseEnterBtn(Button btn, short Length, short wideth)
        {
            btn.Size = new System.Drawing.Size(Length, wideth);
        }

        static public void MauseLeaveBbtn(Button btn, short Length, short wideth)
        {
            btn.Size = new System.Drawing.Size(Length, wideth);

        }


    }
}
