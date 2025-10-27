namespace Svetofor
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.panelRed = new System.Windows.Forms.Panel();
            this.panelYlw = new System.Windows.Forms.Panel();
            this.panelgreen = new System.Windows.Forms.Panel();
            this.buttonstart = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // panelRed
            // 
            this.panelRed.Location = new System.Drawing.Point(257, 38);
            this.panelRed.Name = "panelRed";
            this.panelRed.Size = new System.Drawing.Size(171, 76);
            this.panelRed.TabIndex = 0;
            // 
            // panelYlw
            // 
            this.panelYlw.Location = new System.Drawing.Point(257, 120);
            this.panelYlw.Name = "panelYlw";
            this.panelYlw.Size = new System.Drawing.Size(171, 76);
            this.panelYlw.TabIndex = 1;
            this.panelYlw.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // panelgreen
            // 
            this.panelgreen.Location = new System.Drawing.Point(257, 202);
            this.panelgreen.Name = "panelgreen";
            this.panelgreen.Size = new System.Drawing.Size(171, 76);
            this.panelgreen.TabIndex = 2;
            // 
            // buttonstart
            // 
            this.buttonstart.Location = new System.Drawing.Point(305, 284);
            this.buttonstart.Name = "buttonstart";
            this.buttonstart.Size = new System.Drawing.Size(75, 23);
            this.buttonstart.TabIndex = 3;
            this.buttonstart.Text = "button1";
            this.buttonstart.UseVisualStyleBackColor = true;
            this.buttonstart.Click += new System.EventHandler(this.buttonstart_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonstart);
            this.Controls.Add(this.panelgreen);
            this.Controls.Add(this.panelYlw);
            this.Controls.Add(this.panelRed);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelRed;
        private System.Windows.Forms.Panel panelYlw;
        private System.Windows.Forms.Panel panelgreen;
        private System.Windows.Forms.Button buttonstart;
        private System.Windows.Forms.Timer timer1;
    }
}

