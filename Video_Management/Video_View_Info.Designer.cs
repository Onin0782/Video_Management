namespace Video_Management
{
    partial class Video_View_Info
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.BTN_Exit = new System.Windows.Forms.Button();
            this.BTN_Search = new System.Windows.Forms.Button();
            this.CB_CustomerStatus = new System.Windows.Forms.ComboBox();
            this.CB_Genre = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.RB_CustomerRank = new System.Windows.Forms.RadioButton();
            this.RB_RentingVideo = new System.Windows.Forms.RadioButton();
            this.RB_VideoRank = new System.Windows.Forms.RadioButton();
            this.DGV_View = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_View)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BTN_Exit);
            this.groupBox1.Controls.Add(this.BTN_Search);
            this.groupBox1.Controls.Add(this.CB_CustomerStatus);
            this.groupBox1.Controls.Add(this.CB_Genre);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.RB_CustomerRank);
            this.groupBox1.Controls.Add(this.RB_RentingVideo);
            this.groupBox1.Controls.Add(this.RB_VideoRank);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(776, 100);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "조회 정보";
            // 
            // BTN_Exit
            // 
            this.BTN_Exit.Location = new System.Drawing.Point(532, 56);
            this.BTN_Exit.Name = "BTN_Exit";
            this.BTN_Exit.Size = new System.Drawing.Size(75, 23);
            this.BTN_Exit.TabIndex = 10;
            this.BTN_Exit.Text = "나가기";
            this.BTN_Exit.UseVisualStyleBackColor = true;
            this.BTN_Exit.Click += new System.EventHandler(this.BTN_Exit_Click);
            // 
            // BTN_Search
            // 
            this.BTN_Search.Location = new System.Drawing.Point(532, 27);
            this.BTN_Search.Name = "BTN_Search";
            this.BTN_Search.Size = new System.Drawing.Size(75, 23);
            this.BTN_Search.TabIndex = 9;
            this.BTN_Search.Text = "검색";
            this.BTN_Search.UseVisualStyleBackColor = true;
            this.BTN_Search.Click += new System.EventHandler(this.BTN_Search_Click);
            // 
            // CB_CustomerStatus
            // 
            this.CB_CustomerStatus.FormattingEnabled = true;
            this.CB_CustomerStatus.Location = new System.Drawing.Point(391, 52);
            this.CB_CustomerStatus.Name = "CB_CustomerStatus";
            this.CB_CustomerStatus.Size = new System.Drawing.Size(121, 20);
            this.CB_CustomerStatus.TabIndex = 8;
            // 
            // CB_Genre
            // 
            this.CB_Genre.FormattingEnabled = true;
            this.CB_Genre.Location = new System.Drawing.Point(191, 52);
            this.CB_Genre.Name = "CB_Genre";
            this.CB_Genre.Size = new System.Drawing.Size(121, 20);
            this.CB_Genre.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(318, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 12);
            this.label2.TabIndex = 4;
            this.label2.Text = "고객 신분 : ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(151, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 3;
            this.label1.Text = "장르 : ";
            // 
            // RB_CustomerRank
            // 
            this.RB_CustomerRank.AutoSize = true;
            this.RB_CustomerRank.Location = new System.Drawing.Point(391, 30);
            this.RB_CustomerRank.Name = "RB_CustomerRank";
            this.RB_CustomerRank.Size = new System.Drawing.Size(103, 16);
            this.RB_CustomerRank.TabIndex = 2;
            this.RB_CustomerRank.TabStop = true;
            this.RB_CustomerRank.Text = "고객 대여 순위";
            this.RB_CustomerRank.UseVisualStyleBackColor = true;
            // 
            // RB_RentingVideo
            // 
            this.RB_RentingVideo.AutoSize = true;
            this.RB_RentingVideo.Location = new System.Drawing.Point(274, 30);
            this.RB_RentingVideo.Name = "RB_RentingVideo";
            this.RB_RentingVideo.Size = new System.Drawing.Size(111, 16);
            this.RB_RentingVideo.TabIndex = 1;
            this.RB_RentingVideo.TabStop = true;
            this.RB_RentingVideo.Text = "대여중인 비디오";
            this.RB_RentingVideo.UseVisualStyleBackColor = true;
            // 
            // RB_VideoRank
            // 
            this.RB_VideoRank.AutoSize = true;
            this.RB_VideoRank.Location = new System.Drawing.Point(153, 30);
            this.RB_VideoRank.Name = "RB_VideoRank";
            this.RB_VideoRank.Size = new System.Drawing.Size(115, 16);
            this.RB_VideoRank.TabIndex = 0;
            this.RB_VideoRank.TabStop = true;
            this.RB_VideoRank.Text = "비디오 대여 순위";
            this.RB_VideoRank.UseVisualStyleBackColor = true;
            // 
            // DGV_View
            // 
            this.DGV_View.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_View.Location = new System.Drawing.Point(12, 118);
            this.DGV_View.Name = "DGV_View";
            this.DGV_View.RowTemplate.Height = 23;
            this.DGV_View.Size = new System.Drawing.Size(776, 320);
            this.DGV_View.TabIndex = 1;
            // 
            // Video_View_Info
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.DGV_View);
            this.Controls.Add(this.groupBox1);
            this.Name = "Video_View_Info";
            this.Text = "Video_View";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_View)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button BTN_Exit;
        private System.Windows.Forms.Button BTN_Search;
        private System.Windows.Forms.ComboBox CB_CustomerStatus;
        private System.Windows.Forms.ComboBox CB_Genre;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton RB_CustomerRank;
        private System.Windows.Forms.RadioButton RB_RentingVideo;
        private System.Windows.Forms.RadioButton RB_VideoRank;
        private System.Windows.Forms.DataGridView DGV_View;
    }
}