namespace Video_Management
{
    partial class Video_User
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
            this.BTN_Exit = new System.Windows.Forms.Button();
            this.BTN_Cancel = new System.Windows.Forms.Button();
            this.BTN_Delete = new System.Windows.Forms.Button();
            this.BTN_Save = new System.Windows.Forms.Button();
            this.BTN_Add = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.TXT_VideoCode = new System.Windows.Forms.TextBox();
            this.TXT_VideoDistributor = new System.Windows.Forms.TextBox();
            this.TXT_VideoSupervision = new System.Windows.Forms.TextBox();
            this.TXT_VideoActor = new System.Windows.Forms.TextBox();
            this.TXT_VideoGenre = new System.Windows.Forms.TextBox();
            this.TXT_VideoTitle = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.CB_VideoRelease = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.VideoCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VideoGenre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VideoTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VideoActor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VideoSupervision = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VideoDistributor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VideoRelease = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // BTN_Exit
            // 
            this.BTN_Exit.Location = new System.Drawing.Point(713, 302);
            this.BTN_Exit.Name = "BTN_Exit";
            this.BTN_Exit.Size = new System.Drawing.Size(75, 23);
            this.BTN_Exit.TabIndex = 18;
            this.BTN_Exit.Text = "나가기";
            this.BTN_Exit.UseVisualStyleBackColor = true;
            // 
            // BTN_Cancel
            // 
            this.BTN_Cancel.Location = new System.Drawing.Point(255, 303);
            this.BTN_Cancel.Name = "BTN_Cancel";
            this.BTN_Cancel.Size = new System.Drawing.Size(75, 23);
            this.BTN_Cancel.TabIndex = 17;
            this.BTN_Cancel.Text = "취소";
            this.BTN_Cancel.UseVisualStyleBackColor = true;
            // 
            // BTN_Delete
            // 
            this.BTN_Delete.Location = new System.Drawing.Point(174, 303);
            this.BTN_Delete.Name = "BTN_Delete";
            this.BTN_Delete.Size = new System.Drawing.Size(75, 23);
            this.BTN_Delete.TabIndex = 16;
            this.BTN_Delete.Text = "삭제";
            this.BTN_Delete.UseVisualStyleBackColor = true;
            // 
            // BTN_Save
            // 
            this.BTN_Save.Location = new System.Drawing.Point(93, 302);
            this.BTN_Save.Name = "BTN_Save";
            this.BTN_Save.Size = new System.Drawing.Size(75, 23);
            this.BTN_Save.TabIndex = 15;
            this.BTN_Save.Text = "저장";
            this.BTN_Save.UseVisualStyleBackColor = true;
            // 
            // BTN_Add
            // 
            this.BTN_Add.Location = new System.Drawing.Point(12, 302);
            this.BTN_Add.Name = "BTN_Add";
            this.BTN_Add.Size = new System.Drawing.Size(75, 23);
            this.BTN_Add.TabIndex = 14;
            this.BTN_Add.Text = "추가";
            this.BTN_Add.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(115, 328);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 20);
            this.label2.TabIndex = 13;
            this.label2.Text = "0개";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 332);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 12);
            this.label1.TabIndex = 12;
            this.label1.Text = "현재 고객 수  : ";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.comboBox2);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.TXT_VideoCode);
            this.groupBox1.Controls.Add(this.TXT_VideoDistributor);
            this.groupBox1.Controls.Add(this.TXT_VideoSupervision);
            this.groupBox1.Controls.Add(this.TXT_VideoActor);
            this.groupBox1.Controls.Add(this.TXT_VideoGenre);
            this.groupBox1.Controls.Add(this.TXT_VideoTitle);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.CB_VideoRelease);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(776, 285);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "고객 정보";
            // 
            // TXT_VideoCode
            // 
            this.TXT_VideoCode.Location = new System.Drawing.Point(126, 31);
            this.TXT_VideoCode.Name = "TXT_VideoCode";
            this.TXT_VideoCode.Size = new System.Drawing.Size(604, 21);
            this.TXT_VideoCode.TabIndex = 22;
            // 
            // TXT_VideoDistributor
            // 
            this.TXT_VideoDistributor.Location = new System.Drawing.Point(126, 163);
            this.TXT_VideoDistributor.Name = "TXT_VideoDistributor";
            this.TXT_VideoDistributor.Size = new System.Drawing.Size(604, 21);
            this.TXT_VideoDistributor.TabIndex = 21;
            // 
            // TXT_VideoSupervision
            // 
            this.TXT_VideoSupervision.Location = new System.Drawing.Point(126, 136);
            this.TXT_VideoSupervision.Name = "TXT_VideoSupervision";
            this.TXT_VideoSupervision.Size = new System.Drawing.Size(604, 21);
            this.TXT_VideoSupervision.TabIndex = 20;
            // 
            // TXT_VideoActor
            // 
            this.TXT_VideoActor.Location = new System.Drawing.Point(126, 109);
            this.TXT_VideoActor.Name = "TXT_VideoActor";
            this.TXT_VideoActor.Size = new System.Drawing.Size(604, 21);
            this.TXT_VideoActor.TabIndex = 19;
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
            this.label9.Text = "휴대폰 : ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(55, 166);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 12);
            this.label8.TabIndex = 15;
            this.label8.Text = "전화번호 : ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(55, 139);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 12);
            this.label7.TabIndex = 14;
            this.label7.Text = "고객신분 : ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(79, 112);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 12);
            this.label6.TabIndex = 13;
            this.label6.Text = "성별 : ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(55, 85);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 12);
            this.label5.TabIndex = 12;
            this.label5.Text = "주민번호 : ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(79, 60);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 11;
            this.label4.Text = "성명 : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(55, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 12);
            this.label3.TabIndex = 10;
            this.label3.Text = "고객코드 : ";
            // 
            // CB_VideoRelease
            // 
            this.CB_VideoRelease.FormattingEnabled = true;
            this.CB_VideoRelease.Location = new System.Drawing.Point(126, 190);
            this.CB_VideoRelease.Name = "CB_VideoRelease";
            this.CB_VideoRelease.Size = new System.Drawing.Size(604, 20);
            this.CB_VideoRelease.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.VideoCode,
            this.VideoGenre,
            this.VideoTitle,
            this.VideoActor,
            this.VideoSupervision,
            this.VideoDistributor,
            this.VideoRelease,
            this.Column1});
            this.dataGridView1.Location = new System.Drawing.Point(12, 355);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.Size = new System.Drawing.Size(776, 276);
            this.dataGridView1.TabIndex = 10;
            // 
            // VideoCode
            // 
            this.VideoCode.HeaderText = "코드";
            this.VideoCode.Name = "VideoCode";
            // 
            // VideoGenre
            // 
            this.VideoGenre.HeaderText = "성명";
            this.VideoGenre.Name = "VideoGenre";
            // 
            // VideoTitle
            // 
            this.VideoTitle.HeaderText = "주민번호";
            this.VideoTitle.Name = "VideoTitle";
            // 
            // VideoActor
            // 
            this.VideoActor.HeaderText = "신분";
            this.VideoActor.Name = "VideoActor";
            // 
            // VideoSupervision
            // 
            this.VideoSupervision.HeaderText = "성별";
            this.VideoSupervision.Name = "VideoSupervision";
            // 
            // VideoDistributor
            // 
            this.VideoDistributor.HeaderText = "연락처";
            this.VideoDistributor.Name = "VideoDistributor";
            // 
            // VideoRelease
            // 
            this.VideoRelease.HeaderText = "휴대폰";
            this.VideoRelease.Name = "VideoRelease";
            // 
            // Column1
            // 
            this.Column1.HeaderText = "주소";
            this.Column1.Name = "Column1";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(55, 245);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(65, 12);
            this.label10.TabIndex = 23;
            this.label10.Text = "우편번호 : ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(79, 219);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(41, 12);
            this.label11.TabIndex = 24;
            this.label11.Text = "주소 : ";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(126, 216);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(604, 20);
            this.comboBox1.TabIndex = 25;
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(126, 242);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(604, 20);
            this.comboBox2.TabIndex = 26;
            // 
            // Video_User
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 643);
            this.Controls.Add(this.BTN_Exit);
            this.Controls.Add(this.BTN_Cancel);
            this.Controls.Add(this.BTN_Delete);
            this.Controls.Add(this.BTN_Save);
            this.Controls.Add(this.BTN_Add);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Video_User";
            this.Text = "Video_User";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BTN_Exit;
        private System.Windows.Forms.Button BTN_Cancel;
        private System.Windows.Forms.Button BTN_Delete;
        private System.Windows.Forms.Button BTN_Save;
        private System.Windows.Forms.Button BTN_Add;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox TXT_VideoCode;
        private System.Windows.Forms.TextBox TXT_VideoDistributor;
        private System.Windows.Forms.TextBox TXT_VideoSupervision;
        private System.Windows.Forms.TextBox TXT_VideoActor;
        private System.Windows.Forms.TextBox TXT_VideoGenre;
        private System.Windows.Forms.TextBox TXT_VideoTitle;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox CB_VideoRelease;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoGenre;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoActor;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoSupervision;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoDistributor;
        private System.Windows.Forms.DataGridViewTextBoxColumn VideoRelease;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
    }
}