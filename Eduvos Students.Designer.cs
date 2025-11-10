namespace ITPCA_Project_Q2
{
    partial class Eduvos_Students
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblList = new System.Windows.Forms.Label();
            this.lblPageNum = new System.Windows.Forms.Label();
            this.btPageRight = new System.Windows.Forms.Button();
            this.btPageLeft = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblSponsorName = new System.Windows.Forms.Label();
            this.lblDOB = new System.Windows.Forms.Label();
            this.lblJoinDate = new System.Windows.Forms.Label();
            this.lblNationality = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtSponsorName = new System.Windows.Forms.TextBox();
            this.txtDOB = new System.Windows.Forms.TextBox();
            this.txtJoinDate = new System.Windows.Forms.TextBox();
            this.txtNationality = new System.Windows.Forms.TextBox();
            this.btBack = new System.Windows.Forms.Button();
            this.btDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ITPCA_Project_Q2.Properties.Resources.image_2024_04_05_213103153_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(194, 130);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // lblList
            // 
            this.lblList.AutoSize = true;
            this.lblList.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblList.Location = new System.Drawing.Point(180, 124);
            this.lblList.Name = "lblList";
            this.lblList.Size = new System.Drawing.Size(328, 29);
            this.lblList.TabIndex = 3;
            this.lblList.Text = "List of Registered Students";
            // 
            // lblPageNum
            // 
            this.lblPageNum.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPageNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageNum.Location = new System.Drawing.Point(313, 192);
            this.lblPageNum.Name = "lblPageNum";
            this.lblPageNum.Size = new System.Drawing.Size(50, 30);
            this.lblPageNum.TabIndex = 4;
            this.lblPageNum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btPageRight
            // 
            this.btPageRight.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btPageRight.Location = new System.Drawing.Point(533, 192);
            this.btPageRight.Name = "btPageRight";
            this.btPageRight.Size = new System.Drawing.Size(50, 39);
            this.btPageRight.TabIndex = 5;
            this.btPageRight.Text = "=>";
            this.btPageRight.UseVisualStyleBackColor = true;
            this.btPageRight.Click += new System.EventHandler(this.btPageRight_Click);
            // 
            // btPageLeft
            // 
            this.btPageLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btPageLeft.Location = new System.Drawing.Point(87, 188);
            this.btPageLeft.Name = "btPageLeft";
            this.btPageLeft.Size = new System.Drawing.Size(50, 39);
            this.btPageLeft.TabIndex = 6;
            this.btPageLeft.Text = "<=";
            this.btPageLeft.UseVisualStyleBackColor = true;
            this.btPageLeft.Click += new System.EventHandler(this.btPageLeft_Click);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(83, 266);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(60, 20);
            this.lblName.TabIndex = 7;
            this.lblName.Text = "Name:";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastName.Location = new System.Drawing.Point(83, 330);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(100, 20);
            this.lblLastName.TabIndex = 8;
            this.lblLastName.Text = "Last Name:";
            // 
            // lblSponsorName
            // 
            this.lblSponsorName.AutoSize = true;
            this.lblSponsorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSponsorName.Location = new System.Drawing.Point(83, 399);
            this.lblSponsorName.Name = "lblSponsorName";
            this.lblSponsorName.Size = new System.Drawing.Size(132, 20);
            this.lblSponsorName.TabIndex = 9;
            this.lblSponsorName.Text = "Sponsor Name:";
            // 
            // lblDOB
            // 
            this.lblDOB.AutoSize = true;
            this.lblDOB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDOB.Location = new System.Drawing.Point(83, 466);
            this.lblDOB.Name = "lblDOB";
            this.lblDOB.Size = new System.Drawing.Size(120, 20);
            this.lblDOB.TabIndex = 10;
            this.lblDOB.Text = "Date Of Birth:";
            // 
            // lblJoinDate
            // 
            this.lblJoinDate.AutoSize = true;
            this.lblJoinDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJoinDate.Location = new System.Drawing.Point(83, 536);
            this.lblJoinDate.Name = "lblJoinDate";
            this.lblJoinDate.Size = new System.Drawing.Size(91, 20);
            this.lblJoinDate.TabIndex = 11;
            this.lblJoinDate.Text = "Join Date:";
            // 
            // lblNationality
            // 
            this.lblNationality.AutoSize = true;
            this.lblNationality.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNationality.Location = new System.Drawing.Point(85, 598);
            this.lblNationality.Name = "lblNationality";
            this.lblNationality.Size = new System.Drawing.Size(98, 20);
            this.lblNationality.TabIndex = 12;
            this.lblNationality.Text = "Nationality:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(232, 266);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(351, 20);
            this.txtName.TabIndex = 13;
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(232, 330);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(351, 20);
            this.txtLastName.TabIndex = 14;
            // 
            // txtSponsorName
            // 
            this.txtSponsorName.Location = new System.Drawing.Point(232, 401);
            this.txtSponsorName.Name = "txtSponsorName";
            this.txtSponsorName.Size = new System.Drawing.Size(351, 20);
            this.txtSponsorName.TabIndex = 15;
            // 
            // txtDOB
            // 
            this.txtDOB.Location = new System.Drawing.Point(232, 468);
            this.txtDOB.Name = "txtDOB";
            this.txtDOB.Size = new System.Drawing.Size(351, 20);
            this.txtDOB.TabIndex = 16;
            // 
            // txtJoinDate
            // 
            this.txtJoinDate.Location = new System.Drawing.Point(232, 538);
            this.txtJoinDate.Name = "txtJoinDate";
            this.txtJoinDate.Size = new System.Drawing.Size(351, 20);
            this.txtJoinDate.TabIndex = 17;
            // 
            // txtNationality
            // 
            this.txtNationality.Location = new System.Drawing.Point(232, 600);
            this.txtNationality.Name = "txtNationality";
            this.txtNationality.Size = new System.Drawing.Size(351, 20);
            this.txtNationality.TabIndex = 18;
            // 
            // btBack
            // 
            this.btBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btBack.Location = new System.Drawing.Point(89, 651);
            this.btBack.Name = "btBack";
            this.btBack.Size = new System.Drawing.Size(126, 42);
            this.btBack.TabIndex = 19;
            this.btBack.Text = "Back";
            this.btBack.UseVisualStyleBackColor = true;
            this.btBack.Click += new System.EventHandler(this.btBack_Click);
            // 
            // btDelete
            // 
            this.btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelete.Location = new System.Drawing.Point(457, 651);
            this.btDelete.Name = "btDelete";
            this.btDelete.Size = new System.Drawing.Size(126, 42);
            this.btDelete.TabIndex = 20;
            this.btDelete.Text = "Delete";
            this.btDelete.UseVisualStyleBackColor = true;
            this.btDelete.Click += new System.EventHandler(this.btDelete_Click);
            // 
            // Eduvos_Students
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(725, 718);
            this.Controls.Add(this.btDelete);
            this.Controls.Add(this.btBack);
            this.Controls.Add(this.txtNationality);
            this.Controls.Add(this.txtJoinDate);
            this.Controls.Add(this.txtDOB);
            this.Controls.Add(this.txtSponsorName);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblNationality);
            this.Controls.Add(this.lblJoinDate);
            this.Controls.Add(this.lblDOB);
            this.Controls.Add(this.lblSponsorName);
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.btPageLeft);
            this.Controls.Add(this.btPageRight);
            this.Controls.Add(this.lblPageNum);
            this.Controls.Add(this.lblList);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Eduvos_Students";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Eduvos_Students";
            this.Load += new System.EventHandler(this.Eduvos_Students_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblList;
        private System.Windows.Forms.Label lblPageNum;
        private System.Windows.Forms.Button btPageRight;
        private System.Windows.Forms.Button btPageLeft;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblSponsorName;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.Label lblJoinDate;
        private System.Windows.Forms.Label lblNationality;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtSponsorName;
        private System.Windows.Forms.TextBox txtDOB;
        private System.Windows.Forms.TextBox txtJoinDate;
        private System.Windows.Forms.TextBox txtNationality;
        private System.Windows.Forms.Button btBack;
        private System.Windows.Forms.Button btDelete;
    }
}