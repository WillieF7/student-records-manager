namespace ITPCA_Project_Q2
{
    partial class Main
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
            this.lblSDM = new System.Windows.Forms.Label();
            this.btAddStudents = new System.Windows.Forms.Button();
            this.btShowStudents = new System.Windows.Forms.Button();
            this.btExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ITPCA_Project_Q2.Properties.Resources.image_2024_04_05_213103153_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(1, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(205, 130);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblSDM
            // 
            this.lblSDM.AutoSize = true;
            this.lblSDM.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSDM.Location = new System.Drawing.Point(133, 167);
            this.lblSDM.Name = "lblSDM";
            this.lblSDM.Size = new System.Drawing.Size(318, 29);
            this.lblSDM.TabIndex = 1;
            this.lblSDM.Text = "Students Data Mangement";
            // 
            // btAddStudents
            // 
            this.btAddStudents.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAddStudents.Location = new System.Drawing.Point(172, 247);
            this.btAddStudents.Name = "btAddStudents";
            this.btAddStudents.Size = new System.Drawing.Size(211, 61);
            this.btAddStudents.TabIndex = 2;
            this.btAddStudents.Text = "Add Students";
            this.btAddStudents.UseVisualStyleBackColor = true;
            this.btAddStudents.Click += new System.EventHandler(this.btAddStudents_Click);
            // 
            // btShowStudents
            // 
            this.btShowStudents.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btShowStudents.Location = new System.Drawing.Point(172, 380);
            this.btShowStudents.Name = "btShowStudents";
            this.btShowStudents.Size = new System.Drawing.Size(211, 61);
            this.btShowStudents.TabIndex = 3;
            this.btShowStudents.Text = "Show Students";
            this.btShowStudents.UseVisualStyleBackColor = true;
            this.btShowStudents.Click += new System.EventHandler(this.btShowStudents_Click);
            // 
            // btExit
            // 
            this.btExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btExit.Location = new System.Drawing.Point(172, 530);
            this.btExit.Name = "btExit";
            this.btExit.Size = new System.Drawing.Size(211, 61);
            this.btExit.TabIndex = 4;
            this.btExit.Text = "Exit";
            this.btExit.UseVisualStyleBackColor = true;
            this.btExit.Click += new System.EventHandler(this.btExit_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(568, 650);
            this.Controls.Add(this.btExit);
            this.Controls.Add(this.btShowStudents);
            this.Controls.Add(this.btAddStudents);
            this.Controls.Add(this.lblSDM);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Main_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblSDM;
        private System.Windows.Forms.Button btAddStudents;
        private System.Windows.Forms.Button btShowStudents;
        private System.Windows.Forms.Button btExit;
    }
}

