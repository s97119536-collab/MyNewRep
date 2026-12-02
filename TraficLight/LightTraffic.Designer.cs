namespace TraficLight
{
    partial class LightTraffic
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
            this.tmrLight = new System.Windows.Forms.Timer(this.components);
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.GreenLight = new System.Windows.Forms.Button();
            this.OrangeLight = new System.Windows.Forms.Button();
            this.RedLight = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tmrLight
            // 
            this.tmrLight.Tick += new System.EventHandler(this.tmrLight_Tick);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(0, 0);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(0, 29);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // GreenLight
            // 
            this.GreenLight.BackColor = System.Drawing.Color.LightGreen;
            this.GreenLight.Location = new System.Drawing.Point(323, 29);
            this.GreenLight.Name = "GreenLight";
            this.GreenLight.Size = new System.Drawing.Size(170, 120);
            this.GreenLight.TabIndex = 2;
            this.GreenLight.UseVisualStyleBackColor = false;
            this.GreenLight.Click += new System.EventHandler(this.GreenLight_Click);
            // 
            // OrangeLight
            // 
            this.OrangeLight.BackColor = System.Drawing.Color.DarkOrange;
            this.OrangeLight.Location = new System.Drawing.Point(323, 165);
            this.OrangeLight.Name = "OrangeLight";
            this.OrangeLight.Size = new System.Drawing.Size(170, 120);
            this.OrangeLight.TabIndex = 3;
            this.OrangeLight.UseVisualStyleBackColor = false;
            this.OrangeLight.Click += new System.EventHandler(this.OrangeLight_Click);
            // 
            // RedLight
            // 
            this.RedLight.BackColor = System.Drawing.Color.DarkRed;
            this.RedLight.Location = new System.Drawing.Point(323, 306);
            this.RedLight.Name = "RedLight";
            this.RedLight.Size = new System.Drawing.Size(170, 120);
            this.RedLight.TabIndex = 4;
            this.RedLight.UseVisualStyleBackColor = false;
            this.RedLight.Click += new System.EventHandler(this.RedLight_Click);
            // 
            // LightTraffic
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.RedLight);
            this.Controls.Add(this.OrangeLight);
            this.Controls.Add(this.GreenLight);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStart);
            this.Name = "LightTraffic";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer tmrLight;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button GreenLight;
        private System.Windows.Forms.Button OrangeLight;
        private System.Windows.Forms.Button RedLight;
    }
}

