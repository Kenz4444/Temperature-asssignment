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
            this.label1 = new System.Windows.Forms.Label();
            this.txtcelsius = new System.Windows.Forms.TextBox();
            this.btnimage = new System.Windows.Forms.Button();
            this.imgintro = new System.Windows.Forms.PictureBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.imgintro)).BeginInit();
            this.SuspendLayout();
            // 
            // lblinstructions
            // 
            this.lblinstructions.AutoSize = true;
            this.lblinstructions.Font = new System.Drawing.Font("Rockwell", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblinstructions.Location = new System.Drawing.Point(167, 69);
            this.lblinstructions.Name = "lblinstructions";
            this.lblinstructions.Size = new System.Drawing.Size(366, 33);
            this.lblinstructions.TabIndex = 0;
            this.lblinstructions.Text = "ENTER A TEMPERATURE!";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Rockwell", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(33, 181);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 23);
            this.label1.TabIndex = 3;
            this.label1.Text = "Temperature:";
            // 
            // txtcelsius
            // 
            this.txtcelsius.Location = new System.Drawing.Point(346, 181);
            this.txtcelsius.Name = "txtcelsius";
            this.txtcelsius.Size = new System.Drawing.Size(143, 20);
            this.txtcelsius.TabIndex = 4;
            // 
            // btnimage
            // 
            this.btnimage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnimage.Font = new System.Drawing.Font("Rockwell", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnimage.Location = new System.Drawing.Point(529, 181);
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
            this.imgintro.Location = new System.Drawing.Point(484, 277);
            this.imgintro.Name = "imgintro";
            this.imgintro.Size = new System.Drawing.Size(163, 143);
            this.imgintro.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgintro.TabIndex = 6;
            this.imgintro.TabStop = false;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(76, 216);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(72, 204);
            this.progressBar1.TabIndex = 7;
            // 
            // tempaturegauge
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.imgintro);
            this.Controls.Add(this.btnimage);
            this.Controls.Add(this.txtcelsius);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblinstructions);
            this.Name = "tempaturegauge";
            this.Text = "Temperature Gauge";
            ((System.ComponentModel.ISupportInitialize)(this.imgintro)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblinstructions;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtcelsius;
        private System.Windows.Forms.Button btnimage;
        private System.Windows.Forms.PictureBox imgintro;
        private System.Windows.Forms.ProgressBar progressBar1;
    }
}

