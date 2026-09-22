using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Video_Management
{
    public partial class Video_Main : Form
    {
        public Video_Main()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            ActiveMdiChild.Close();
        }

        private void All_Close_Click(object sender, EventArgs e)
        {
            foreach( Form child in this.MdiChildren)
            {
                child.Close();
            }
        }

        private void Video_Info_Click(object sender, EventArgs e)
        { 
            Video_Info video_info = new Video_Info();
            video_info.MdiParent = this;
            video_info.Show();
        }

        private void Video_Rental_Click(object sender, EventArgs e)
        {
            Video_Rental video_rental = new Video_Rental();
            video_rental.MdiParent = this;
            video_rental.Show();
        }

        private void Video_User_Click(object sender, EventArgs e)
        {
            Video_User video_user = new Video_User();
            video_user.MdiParent = this;
            video_user.Show();
        }

        private void Video_View_Info_Click(object sender, EventArgs e)
        {
            Video_View_Info video_view_info = new Video_View_Info();
            video_view_info.MdiParent = this;
            video_view_info.Show();
        }
        private void Video_Setting_Excel_Click(object sender, EventArgs e)
        {
            Video_Setting_Excel video_setting_excel = new Video_Setting_Excel();
            video_setting_excel.MdiParent = this;
            video_setting_excel.Show();
        }

        private void Video_Rental_Setting_Click(object sender, EventArgs e)
        {
            Video_Rental_Setting video_rental_setting = new Video_Rental_Setting();
            video_rental_setting.MdiParent = this;
            video_rental_setting.Show();
        }

        private void Help_Click(object sender, EventArgs e)
        {
            MessageBox.Show("2516110148 송민창", "알림", MessageBoxButtons.OK);
        }
        // 툴 스트립 부분
        private void Video_Rental_T_Click(object sender, EventArgs e)
        {
            Video_Rental_Click(sender, e);
        }

        private void Video_Info_T_Click(object sender, EventArgs e)
        {
            Video_Info_Click(sender, e);
        }

        private void Video_User_T_Click(object sender, EventArgs e)
        {
            Video_User_Click(sender, e);
        }

        private void Video_View_Info_T_Click(object sender, EventArgs e)
        {
            Video_View_Info_Click(sender, e);
        }

        private void Setting_T_Click(object sender, EventArgs e)
        {
            Video_Setting_Excel_Click(sender, e);
            Video_Rental_Setting_Click(sender, e);
        }
    }
}
