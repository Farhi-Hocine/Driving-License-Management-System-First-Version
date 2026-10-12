namespace DVLD.User
{
    partial class frmShowUserDetails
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
            this.uctrlShowUserDetails1 = new DVLD.User.uctrlShowUserDetails();
            this.SuspendLayout();
            // 
            // uctrlShowUserDetails1
            // 
            this.uctrlShowUserDetails1.AutoSize = true;
            this.uctrlShowUserDetails1.BackColor = System.Drawing.Color.White;
            this.uctrlShowUserDetails1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uctrlShowUserDetails1.Location = new System.Drawing.Point(9, 9);
            this.uctrlShowUserDetails1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uctrlShowUserDetails1.Name = "uctrlShowUserDetails1";
            this.uctrlShowUserDetails1.Size = new System.Drawing.Size(847, 404);
            this.uctrlShowUserDetails1.TabIndex = 0;
            // 
            // frmShowUserDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(857, 425);
            this.Controls.Add(this.uctrlShowUserDetails1);
            this.Name = "frmShowUserDetails";
            this.Text = "frmShowUserDetails";
            this.Load += new System.EventHandler(this.frmShowUserDetails_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private uctrlShowUserDetails uctrlShowUserDetails1;
    }
}