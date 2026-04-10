namespace Neochi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            alert = new RadioButton();
            SuspendLayout();
            // 
            // alert
            // 
            alert.Location = new Point(235, 227);
            alert.Name = "alert";
            alert.Size = new Size(221, 57);
            alert.BackColor = Color.Black;
            alert.TabIndex = 1;
            alert.Text = "alert";
            alert.Checked = false;
            alert.UseVisualStyleBackColor = true;
            alert.Click += sound.Alert_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(alert);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private RadioButton alert;
        SoundPlayer sound = new SoundPlayer();
    }
}
