namespace ATI.Loyalty.OfferImport.ApplicationMode
{
    partial class frmApplicationMode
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmApplicationMode));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.optStandard = new System.Windows.Forms.RadioButton();
            this.optBoyd = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.btnProcced = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(24, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Application Mode";
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Location = new System.Drawing.Point(13, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(484, 2);
            this.label2.TabIndex = 2;
            // 
            // optStandard
            // 
            this.optStandard.AutoSize = true;
            this.optStandard.Location = new System.Drawing.Point(28, 140);
            this.optStandard.Name = "optStandard";
            this.optStandard.Size = new System.Drawing.Size(68, 17);
            this.optStandard.TabIndex = 3;
            this.optStandard.TabStop = true;
            this.optStandard.Text = "Standard";
            this.optStandard.UseVisualStyleBackColor = true;
            // 
            // optBoyd
            // 
            this.optBoyd.AutoSize = true;
            this.optBoyd.Location = new System.Drawing.Point(28, 186);
            this.optBoyd.Name = "optBoyd";
            this.optBoyd.Size = new System.Drawing.Size(49, 17);
            this.optBoyd.TabIndex = 4;
            this.optBoyd.TabStop = true;
            this.optBoyd.Text = "Boyd";
            this.optBoyd.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 103);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Select any application mode";
            // 
            // btnProcced
            // 
            this.btnProcced.Location = new System.Drawing.Point(404, 341);
            this.btnProcced.Name = "btnProcced";
            this.btnProcced.Size = new System.Drawing.Size(84, 23);
            this.btnProcced.TabIndex = 6;
            this.btnProcced.Text = "Proceed";
            this.btnProcced.UseVisualStyleBackColor = true;
            this.btnProcced.Click += new System.EventHandler(this.btnProcced_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(404, 19);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(58, 50);
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // frmApplicationMode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(509, 376);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnProcced);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.optBoyd);
            this.Controls.Add(this.optStandard);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmApplicationMode";
            this.Text = "OfferUploadUtility";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton optStandard;
        private System.Windows.Forms.RadioButton optBoyd;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnProcced;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

