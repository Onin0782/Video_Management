namespace Video_Management
{
    partial class Video_Info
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.VideoCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VideoTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VideoGenre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VideoActor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VideoSupervision = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VideoDistributor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VideoRelease = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.TXT_ReleaseDate = new System.Windows.Forms.TextBox();
            this.TXT_VideoCode = new System.Windows.Forms.TextBox();
            this.TXT_Production = new System.Windows.Forms.TextBox();
            this.TXT_Director = new System.Windows.Forms.TextBox();
            this.TXT_MainActor = new System.Windows.Forms.TextBox();
            this.TXT_VideoGenre = new System.Windows.Forms.TextBox();
            this.TXT_VideoTitle = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lb_Videocount = new System.Windows.Forms.Label();
            this.BTN_Add = new System.Windows.Forms.Button();
            this.BTN_Update = new System.Windows.Forms.Button();
            this.BTN_Delete = new System.Windows.Forms.Button();
            this.BTN_Cancel = new System.Windows.Forms.Button();
            this.BTN_Exit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.VideoCode,
            this.VideoTitle,
            this.VideoGenre,
            this.VideoActor,
            this.VideoSupervision,
            this.VideoDistributor,
            this.VideoRelease});
            this.dataGridView1.Location = new System.Drawing.Point(12, 305);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.Size = new System.Drawing.Size(776, 276);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // VideoCode
            // 
            this.VideoCode.DataPropertyName = "VideoCode";
            this.VideoCode.HeaderText = "코드";
            this.VideoCode.Name = "VideoCode";
            this.VideoCode.ReadOnly = true;
            // 
            // VideoTitle
            // 
            this.VideoTitle.DataPropertyName = "VideoTitle";
            this.VideoTitle.HeaderText = "제목";
            this.VideoTitle.Name = "VideoTitle";
            this.VideoTitle.ReadOnly = true;
            // 
            // VideoGenre
            // 
            this.VideoGenre.DataPropertyName = "VideoGenre";
            this.VideoGenre.HeaderText = "장르";
            this.VideoGenre.Name = "VideoGenre";
            this.VideoGenre.ReadOnly = true;
            // 
            // VideoActor
            // 
            this.VideoActor.DataPropertyName = "MainActor";
            this.VideoActor.HeaderText = "주연배우";
            this.VideoActor.Name = "VideoActor";
            this.VideoActor.ReadOnly = true;
            // 
            // VideoSupervision
            // 
            this.VideoSupervision.DataPropertyName = "Director";
            this.VideoSupervision.HeaderText = "감독";
            this.VideoSupervision.Name = "VideoSupervision";
            this.VideoSupervision.ReadOnly = true;
            // 
            // VideoDistributor
            // 
            this.VideoDistributor.DataPropertyName = "Production";
            this.VideoDistributor.HeaderText = "제작 및 배급";
            this.VideoDistributor.Name = "VideoDistributor";
            this.VideoDistributor.ReadOnly = true;
            // 
            // VideoRelease
            // 
            this.VideoRelease.DataPropertyName = "ReleaseDate";
            this.VideoRelease.HeaderText = "출시일";
            this.VideoRelease.Name = "VideoRelease";
            this.VideoRelease.ReadOnly = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.TXT_ReleaseDate);
            this.groupBox1.Controls.Add(this.TXT_VideoCode);
            this.groupBox1.Controls.Add(this.TXT_Production);
            this.groupBox1.Controls.Add(this.TXT_Director);
            this.groupBox1.Controls.Add(this.TXT_MainActor);
            this.groupBox1.Controls.Add(this.TXT_VideoGenre);
            this.groupBox1.Controls.Add(this.TXT_VideoTitle);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(776, 238);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "비디오 정보";
            // 
            // TXT_ReleaseDate
            // 
            this.TXT_ReleaseDate.Location = new System.Drawing.Point(126, 190);
            this.TXT_ReleaseDate.Name = "TXT_ReleaseDate";
            this.TXT_ReleaseDate.Size = new System.Drawing.Size(604, 21);
            this.TXT_ReleaseDate.TabIndex = 23;
            // 
            // TXT_VideoCode
            // 
            this.TXT_VideoCode.Location = new System.Drawing.Point(126, 31);
            this.TXT_VideoCode.Name = "TXT_VideoCode";
            this.TXT_VideoCode.Size = new System.Drawing.Size(604, 21);
            this.TXT_VideoCode.TabIndex = 22;
            // 
            // TXT_Production
            // 
            this.TXT_Production.Location = new System.Drawing.Point(126, 163);
            this.TXT_Production.Name = "TXT_Production";
            this.TXT_Production.Size = new System.Drawing.Size(604, 21);
            this.TXT_Production.TabIndex = 21;
            // 
            // TXT_Director
            // 
            this.TXT_Director.Location = new System.Drawing.Point(126, 136);
            this.TXT_Director.Name = "TXT_Director";
            this.TXT_Director.Size = new System.Drawing.Size(604, 21);
            this.TXT_Director.TabIndex = 20;
            // 
            // TXT_MainActor
            // 
            this.TXT_MainActor.Location = new System.Drawing.Point(126, 109);
            this.TXT_MainActor.Name = "TXT_MainActor";
            this.TXT_MainActor.Size = new System.Drawing.Size(604, 21);
            this.TXT_MainActor.TabIndex = 19;
            // 
            // TXT_VideoGenre
            // 
            this.TXT_VideoGenre.Location = new System.Drawing.Point(126, 82);
            this.TXT_VideoGenre.Name = "TXT_VideoGenre";
            this.TXT_VideoGenre.Size = new System.Drawing.Size(604, 21);
            this.TXT_VideoGenre.TabIndex = 18;
            // 
            // TXT_VideoTitle
            // 
            this.TXT_VideoTitle.Location = new System.Drawing.Point(126, 57);
            this.TXT_VideoTitle.Name = "TXT_VideoTitle";
            this.TXT_VideoTitle.Size = new System.Drawing.Size(604, 21);
            this.TXT_VideoTitle.TabIndex = 17;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(67, 193);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 12);
            this.label9.TabIndex = 16;
            this.label9.Text = "출시일 : ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(35, 166);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(85, 12);
            this.label8.TabIndex = 15;
            this.label8.Text = "제작 및 배급 : ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(79, 139);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 12);
            this.label7.TabIndex = 14;
            this.label7.Text = "감독 : ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(51, 112);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 12);
            this.label6.TabIndex = 13;
            this.label6.Text = "주연 배우 : ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(79, 85);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 12);
            this.label5.TabIndex = 12;
            this.label5.Text = "장르 : ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(79, 60);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 11;
            this.label4.Text = "제목 : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(39, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 12);
            this.label3.TabIndex = 10;
            this.label3.Text = "비디오 코드 : ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 286);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 12);
            this.label1.TabIndex = 3;
            this.label1.Text = "전체 비디오 수 : ";
            // 
            // lb_Videocount
            // 
            this.lb_Videocount.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lb_Videocount.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lb_Videocount.Location = new System.Drawing.Point(115, 282);
            this.lb_Videocount.Name = "lb_Videocount";
            this.lb_Videocount.Size = new System.Drawing.Size(42, 20);
            this.lb_Videocount.TabIndex = 4;
            this.lb_Videocount.Text = "0개";
            this.lb_Videocount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BTN_Add
            // 
            this.BTN_Add.Location = new System.Drawing.Point(12, 256);
            this.BTN_Add.Name = "BTN_Add";
            this.BTN_Add.Size = new System.Drawing.Size(75, 23);
            this.BTN_Add.TabIndex = 5;
            this.BTN_Add.Text = "추가";
            this.BTN_Add.UseVisualStyleBackColor = true;
            this.BTN_Add.Click += new System.EventHandler(this.BTN_Add_Click);
            // 
            // BTN_Update
            // 
            this.BTN_Update.Location = new System.Drawing.Point(93, 256);
            this.BTN_Update.Name = "BTN_Update";
            this.BTN_Update.Size = new System.Drawing.Size(75, 23);
            this.BTN_Update.TabIndex = 6;
            this.BTN_Update.Text = "수정";
            this.BTN_Update.UseVisualStyleBackColor = true;
            this.BTN_Update.Click += new System.EventHandler(this.BTN_Update_Click);
            // 
            // BTN_Delete
            // 
            this.BTN_Delete.Location = new System.Drawing.Point(174, 257);
            this.BTN_Delete.Name = "BTN_Delete";
            this.BTN_Delete.Size = new System.Drawing.Size(75, 23);
            this.BTN_Delete.TabIndex = 7;
            this.BTN_Delete.Text = "삭제";
            this.BTN_Delete.UseVisualStyleBackColor = true;
            this.BTN_Delete.Click += new System.EventHandler(this.BTN_Delete_Click);
            // 
            // BTN_Cancel
            // 
            this.BTN_Cancel.Location = new System.Drawing.Point(255, 257);
            this.BTN_Cancel.Name = "BTN_Cancel";
            this.BTN_Cancel.Size = new System.Drawing.Size(75, 23);
            this.BTN_Cancel.TabIndex = 8;
            this.BTN_Cancel.Text = "취소";
            this.BTN_Cancel.UseVisualStyleBackColor = true;
            this.BTN_Cancel.Click += new System.EventHandler(this.BTN_Cancel_Click);
            // 
            // BTN_Exit
            // 
            this.BTN_Exit.Location = new System.Drawing.Point(713, 256);
            this.BTN_Exit.Name = "BTN_Exit";
            this.BTN_Exit.Size = new System.Drawing.Size(75, 23);
            this.BTN_Exit.TabIndex = 9;
            this.BTN_Exit.Text = "나가기";
            this.BTN_Exit.UseVisualStyleBackColor = true;
            this.BTN_Exit.Click += new System.EventHandler(this.BTN_Exit_Click);
            // 
            // Video_Info
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 593);
            this.Controls.Add(this.BTN_Exit);
            this.Controls.Add(this.BTN_Cancel);
            this.Controls.Add(this.BTN_Delete);
            this.Controls.Add(this.BTN_Update);
            this.Controls.Add(this.BTN_Add);
            this.Controls.Add(this.lb_Videocount);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Video_Info";
            this.Text = "비디오 정보";
            this.Load += new System.EventHandler(this.Video_Info_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lb_Videocount;
        private System.Windows.Forms.Button BTN_Add;
        private System.Windows.Forms.Button BTN_Update;
        private System.Windows.Forms.Button BTN_Delete;
        private System.Windows.Forms.Button BTN_Cancel;
        private System.Windows.Forms.Button BTN_Exit;
        private System.Windows.Forms.TextBox TXT_VideoCode;
        private System.Windows.Forms.TextBox TXT_Production;
        private System.Windows.Forms.TextBox TXT_Director;
        private System.Windows.Forms.TextBox TXT_MainActor;
        private System.Windows.Forms.TextBox TXT_VideoGenre;
        private System.Windows.Forms.TextBox TXT_VideoTitle;
        private System.Windows.Forms.TextBox TXT_ReleaseDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoGenre;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoActor;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoSupervision;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoDistributor;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoRelease;
    }
}