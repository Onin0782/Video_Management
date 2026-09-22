namespace Video_Management
{
    partial class Video_Main
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Video_Main));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.Video_Rental_T = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.Video_Info_T = new System.Windows.Forms.ToolStripButton();
            this.Video_User_T = new System.Windows.Forms.ToolStripButton();
            this.Video_View_Info_T = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.Setting_T = new System.Windows.Forms.ToolStripButton();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.File = new System.Windows.Forms.ToolStripMenuItem();
            this.Close = new System.Windows.Forms.ToolStripMenuItem();
            this.All_Close = new System.Windows.Forms.ToolStripMenuItem();
            this.Video_Info = new System.Windows.Forms.ToolStripMenuItem();
            this.Video_Rental = new System.Windows.Forms.ToolStripMenuItem();
            this.Video_User = new System.Windows.Forms.ToolStripMenuItem();
            this.Video_View_Info = new System.Windows.Forms.ToolStripMenuItem();
            this.Setting = new System.Windows.Forms.ToolStripMenuItem();
            this.Video_Setting_Excel = new System.Windows.Forms.ToolStripMenuItem();
            this.Video_Rental_Setting = new System.Windows.Forms.ToolStripMenuItem();
            this.Help = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Video_Rental_T,
            this.toolStripSeparator1,
            this.Video_Info_T,
            this.Video_User_T,
            this.Video_View_Info_T,
            this.toolStripSeparator2,
            this.Setting_T});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1217, 54);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // Video_Rental_T
            // 
            this.Video_Rental_T.Image = ((System.Drawing.Image)(resources.GetObject("Video_Rental_T.Image")));
            this.Video_Rental_T.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Video_Rental_T.Name = "Video_Rental_T";
            this.Video_Rental_T.Size = new System.Drawing.Size(64, 51);
            this.Video_Rental_T.Text = "대여/반납";
            this.Video_Rental_T.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.Video_Rental_T.Click += new System.EventHandler(this.Video_Rental_T_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 54);
            // 
            // Video_Info_T
            // 
            this.Video_Info_T.Image = ((System.Drawing.Image)(resources.GetObject("Video_Info_T.Image")));
            this.Video_Info_T.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Video_Info_T.Name = "Video_Info_T";
            this.Video_Info_T.Size = new System.Drawing.Size(71, 51);
            this.Video_Info_T.Text = "비디오관리";
            this.Video_Info_T.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.Video_Info_T.Click += new System.EventHandler(this.Video_Info_T_Click);
            // 
            // Video_User_T
            // 
            this.Video_User_T.Image = ((System.Drawing.Image)(resources.GetObject("Video_User_T.Image")));
            this.Video_User_T.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Video_User_T.Name = "Video_User_T";
            this.Video_User_T.Size = new System.Drawing.Size(59, 51);
            this.Video_User_T.Text = "고객관리";
            this.Video_User_T.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.Video_User_T.Click += new System.EventHandler(this.Video_User_T_Click);
            // 
            // Video_View_Info_T
            // 
            this.Video_View_Info_T.Image = ((System.Drawing.Image)(resources.GetObject("Video_View_Info_T.Image")));
            this.Video_View_Info_T.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Video_View_Info_T.Name = "Video_View_Info_T";
            this.Video_View_Info_T.Size = new System.Drawing.Size(59, 51);
            this.Video_View_Info_T.Text = "정보조회";
            this.Video_View_Info_T.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.Video_View_Info_T.Click += new System.EventHandler(this.Video_View_Info_T_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 54);
            // 
            // Setting_T
            // 
            this.Setting_T.Image = ((System.Drawing.Image)(resources.GetObject("Setting_T.Image")));
            this.Setting_T.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Setting_T.Name = "Setting_T";
            this.Setting_T.Size = new System.Drawing.Size(59, 51);
            this.Setting_T.Text = "환경설정";
            this.Setting_T.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.Setting_T.Click += new System.EventHandler(this.Setting_T_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.File,
            this.Video_Info,
            this.Video_Rental,
            this.Video_User,
            this.Video_View_Info,
            this.Setting,
            this.Help});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1217, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // File
            // 
            this.File.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Close,
            this.All_Close});
            this.File.Name = "File";
            this.File.Size = new System.Drawing.Size(43, 20);
            this.File.Text = "파일";
            // 
            // Close
            // 
            this.Close.Name = "Close";
            this.Close.Size = new System.Drawing.Size(122, 22);
            this.Close.Text = "닫기";
            this.Close.Click += new System.EventHandler(this.Close_Click);
            // 
            // All_Close
            // 
            this.All_Close.Name = "All_Close";
            this.All_Close.Size = new System.Drawing.Size(122, 22);
            this.All_Close.Text = "모두닫기";
            this.All_Close.Click += new System.EventHandler(this.All_Close_Click);
            // 
            // Video_Info
            // 
            this.Video_Info.Name = "Video_Info";
            this.Video_Info.Size = new System.Drawing.Size(107, 20);
            this.Video_Info.Text = "비디오 정보관리";
            this.Video_Info.Click += new System.EventHandler(this.Video_Info_Click);
            // 
            // Video_Rental
            // 
            this.Video_Rental.Name = "Video_Rental";
            this.Video_Rental.Size = new System.Drawing.Size(107, 20);
            this.Video_Rental.Text = "비디오 대여관리";
            this.Video_Rental.Click += new System.EventHandler(this.Video_Rental_Click);
            // 
            // Video_User
            // 
            this.Video_User.Name = "Video_User";
            this.Video_User.Size = new System.Drawing.Size(71, 20);
            this.Video_User.Text = "고객 관리";
            this.Video_User.Click += new System.EventHandler(this.Video_User_Click);
            // 
            // Video_View_Info
            // 
            this.Video_View_Info.Name = "Video_View_Info";
            this.Video_View_Info.Size = new System.Drawing.Size(71, 20);
            this.Video_View_Info.Text = "정보 조회";
            this.Video_View_Info.Click += new System.EventHandler(this.Video_View_Info_Click);
            // 
            // Setting
            // 
            this.Setting.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Video_Setting_Excel,
            this.Video_Rental_Setting});
            this.Setting.Name = "Setting";
            this.Setting.Size = new System.Drawing.Size(67, 20);
            this.Setting.Text = "환경설정";
            // 
            // Video_Setting_Excel
            // 
            this.Video_Setting_Excel.Name = "Video_Setting_Excel";
            this.Video_Setting_Excel.Size = new System.Drawing.Size(180, 22);
            this.Video_Setting_Excel.Text = "비디오 정보";
            this.Video_Setting_Excel.Click += new System.EventHandler(this.Video_Setting_Excel_Click);
            // 
            // Video_Rental_Setting
            // 
            this.Video_Rental_Setting.Name = "Video_Rental_Setting";
            this.Video_Rental_Setting.Size = new System.Drawing.Size(180, 22);
            this.Video_Rental_Setting.Text = "비디오 대여 설정";
            this.Video_Rental_Setting.Click += new System.EventHandler(this.Video_Rental_Setting_Click);
            // 
            // Help
            // 
            this.Help.Name = "Help";
            this.Help.Size = new System.Drawing.Size(55, 20);
            this.Help.Text = "도움말";
            this.Help.Click += new System.EventHandler(this.Help_Click);
            // 
            // Video_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1217, 742);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Video_Main";
            this.Text = "비디오 관리 프로그램";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem File;
        private System.Windows.Forms.ToolStripMenuItem Close;
        private System.Windows.Forms.ToolStripMenuItem All_Close;
        private System.Windows.Forms.ToolStripMenuItem Video_Info;
        private System.Windows.Forms.ToolStripMenuItem Video_Rental;
        private System.Windows.Forms.ToolStripMenuItem Video_User;
        private System.Windows.Forms.ToolStripMenuItem Video_View_Info;
        private System.Windows.Forms.ToolStripMenuItem Setting;
        private System.Windows.Forms.ToolStripMenuItem Video_Setting_Excel;
        private System.Windows.Forms.ToolStripMenuItem Video_Rental_Setting;
        private System.Windows.Forms.ToolStripMenuItem Help;
        private System.Windows.Forms.ToolStripButton Video_Rental_T;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton Video_Info_T;
        private System.Windows.Forms.ToolStripButton Video_User_T;
        private System.Windows.Forms.ToolStripButton Video_View_Info_T;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton Setting_T;
    }
}

