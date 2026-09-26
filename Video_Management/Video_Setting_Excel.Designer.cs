namespace Video_Management
{
    partial class Video_Setting_Excel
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
            this.label1 = new System.Windows.Forms.Label();
            this.CB_Genre = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.BTN_RentalStatus = new System.Windows.Forms.Button();
            this.BTN_VideoList = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "비디오 장르 : ";
            // 
            // CB_Genre
            // 
            this.CB_Genre.FormattingEnabled = true;
            this.CB_Genre.Location = new System.Drawing.Point(100, 12);
            this.CB_Genre.Name = "CB_Genre";
            this.CB_Genre.Size = new System.Drawing.Size(121, 20);
            this.CB_Genre.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BTN_RentalStatus);
            this.groupBox1.Controls.Add(this.BTN_VideoList);
            this.groupBox1.Location = new System.Drawing.Point(15, 40);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(206, 100);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "엑셀 출력";
            // 
            // BTN_RentalStatus
            // 
            this.BTN_RentalStatus.Location = new System.Drawing.Point(57, 59);
            this.BTN_RentalStatus.Name = "BTN_RentalStatus";
            this.BTN_RentalStatus.Size = new System.Drawing.Size(84, 23);
            this.BTN_RentalStatus.TabIndex = 1;
            this.BTN_RentalStatus.Text = "대여 현황";
            this.BTN_RentalStatus.UseVisualStyleBackColor = true;
            this.BTN_RentalStatus.Click += new System.EventHandler(this.BTN_RentalStatus_Click);
            // 
            // BTN_VideoList
            // 
            this.BTN_VideoList.Location = new System.Drawing.Point(57, 30);
            this.BTN_VideoList.Name = "BTN_VideoList";
            this.BTN_VideoList.Size = new System.Drawing.Size(84, 23);
            this.BTN_VideoList.TabIndex = 0;
            this.BTN_VideoList.Text = "비디오 목록";
            this.BTN_VideoList.UseVisualStyleBackColor = true;
            this.BTN_VideoList.Click += new System.EventHandler(this.BTN_VideoList_Click);
            // 
            // Video_Setting_Excel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(236, 152);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.CB_Genre);
            this.Controls.Add(this.label1);
            this.Name = "Video_Setting_Excel";
            this.Text = "Video_Setting_Excel";
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox CB_Genre;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button BTN_RentalStatus;
        private System.Windows.Forms.Button BTN_VideoList;
    }
}