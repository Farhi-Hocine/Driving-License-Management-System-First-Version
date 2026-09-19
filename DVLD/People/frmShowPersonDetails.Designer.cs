namespace DVLD.People
{
    partial class frmShowPersonDetails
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
            this.uctrlShowPersonDetails1 = new DVLD.Global.uctrlShowPersonDetails();
            this.SuspendLayout();
            // 
            // uctrlShowPersonDetails1
            // 
            this.uctrlShowPersonDetails1.BackColor = System.Drawing.Color.White;
            this.uctrlShowPersonDetails1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uctrlShowPersonDetails1.Location = new System.Drawing.Point(13, 14);
            this.uctrlShowPersonDetails1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uctrlShowPersonDetails1.Name = "uctrlShowPersonDetails1";
            this.uctrlShowPersonDetails1.Size = new System.Drawing.Size(1233, 588);
            this.uctrlShowPersonDetails1.TabIndex = 0;
            this.uctrlShowPersonDetails1.Load += new System.EventHandler(this.uctrlShowPersonDetails1_Load);
            // 
            // frmShowPersonDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1290, 630);
            this.Controls.Add(this.uctrlShowPersonDetails1);
            this.Name = "frmShowPersonDetails";
            this.Text = "frmShowPersonDetails";
            this.Load += new System.EventHandler(this.frmShowPersonDetails_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Global.uctrlShowPersonDetails uctrlShowPersonDetails1;
    }
}