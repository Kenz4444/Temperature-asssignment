namespace Temperature_asssignment
{
    partial class tempaturegauge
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(tempaturegauge));
            this.lblinstructions = new System.Windows.Forms.Label();
            this.lbltemp = new System.Windows.Forms.Label();
            this.txtcelsius = new System.Windows.Forms.TextBox();
            this.btnimage = new System.Windows.Forms.Button();
            this.imgintro = new System.Windows.Forms.PictureBox();
            this.trckbar = new System.Windows.Forms.TrackBar();
            ((System.ComponentModel.ISupportInitialize)(this.imgintro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trckbar)).BeginInit();
            this.SuspendLayout();
            // 
            // lblinstructions
            // 
            this.lblinstructions.AutoSize = true;
            this.lblinstructions.Font = new System.Drawing.Font("Rockwell", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblinstructions.Location = new System.Drawing.Point(53, 59);
            this.lblinstructions.Name = "lblinstructions";
            this.lblinstructions.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblinstructions.Size = new System.Drawing.Size(594, 25);
            this.lblinstructions.TabIndex = 0;
            this.lblinstructions.Text = "ENTER A TEMPERATURE OR USE THE BAR TO SCROLL!";
            this.lblinstructions.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbltemp
            // 
            this.lbltemp.AutoSize = true;
            this.lbltemp.Font = new System.Drawing.Font("Rockwell", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltemp.Location = new System.Drawing.Point(67, 141);
            this.lbltemp.Name = "lbltemp";
            this.lbltemp.Size = new System.Drawing.Size(243, 23);
            this.lbltemp.TabIndex = 3;
            this.lbltemp.Text = "Temperature in Celsius:";
            // 
            // txtcelsius
            // 
            this.txtcelsius.Location = new System.Drawing.Point(328, 144);
            this.txtcelsius.Name = "txtcelsius";
            this.txtcelsius.Size = new System.Drawing.Size(143, 20);
            this.txtcelsius.TabIndex = 4;
            // 
            // btnimage
            // 
            this.btnimage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnimage.Font = new System.Drawing.Font("Rockwell", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnimage.Location = new System.Drawing.Point(495, 126);
            this.btnimage.Name = "btnimage";
            this.btnimage.Size = new System.Drawing.Size(131, 53);
            this.btnimage.TabIndex = 5;
            this.btnimage.Text = "IMAGE";
            this.btnimage.UseVisualStyleBackColor = false;
            this.btnimage.Click += new System.EventHandler(this.btnimage_Click);
            // 
            // imgintro
            // 
            this.imgintro.Image = ((System.Drawing.Image)(resources.GetObject("imgintro.Image")));
            this.imgintro.Location = new System.Drawing.Point(283, 271);
            this.imgintro.Name = "imgintro";
            this.imgintro.Size = new System.Drawing.Size(163, 143);
            this.imgintro.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgintro.TabIndex = 6;
            this.imgintro.TabStop = false;
            // 
            // trckbar
            // 
            this.trckbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.trckbar.Location = new System.Drawing.Point(119, 183);
            this.trckbar.Maximum = 100;
            this.trckbar.Name = "trckbar";
            this.trckbar.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.trckbar.Size = new System.Drawing.Size(45, 231);
            this.trckbar.TabIndex = 8;
            this.trckbar.Scroll += new System.EventHandler(this.trckbar_Scroll);
            // 
            // tempaturegauge
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.trckbar);
            this.Controls.Add(this.imgintro);
            this.Controls.Add(this.btnimage);
            this.Controls.Add(this.txtcelsius);
            this.Controls.Add(this.lbltemp);
            this.Controls.Add(this.lblinstructions);
            this.Name = "tempaturegauge";
            this.Text = "Temperature Gauge";
            ((System.ComponentModel.ISupportInitialize)(this.imgintro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trckbar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblinstructions;
        private System.Windows.Forms.Label lbltemp;
        private System.Windows.Forms.TextBox txtcelsius;
        private System.Windows.Forms.Button btnimage;
        private System.Windows.Forms.PictureBox imgintro;
        private System.Windows.Forms.TrackBar trckbar;
    }
}

