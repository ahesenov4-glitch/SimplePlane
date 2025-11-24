namespace SimplePlane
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            pictureLight = new PictureBox();
            picturePlane = new PictureBox();
            panel2 = new Panel();
            buttonRear = new Button();
            buttonSwitch = new Button();
            buttonBrake = new Button();
            buttonGas = new Button();
            buttonBeep = new Button();
            buttonThanks = new Button();
            buttonBelt = new Button();
            buttonTurbulence = new Button();
            buttonLanding = new Button();
            timerPlane = new System.Windows.Forms.Timer(components);
            timerRear = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureLight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picturePlane).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gray;
            panel1.Controls.Add(pictureLight);
            panel1.Controls.Add(picturePlane);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(256, 675);
            panel1.TabIndex = 0;
            // 
            // pictureLight
            // 
            pictureLight.Anchor = AnchorStyles.Bottom;
            pictureLight.Image = (Image)resources.GetObject("pictureLight.Image");
            pictureLight.Location = new Point(96, 403);
            pictureLight.Name = "pictureLight";
            pictureLight.Size = new Size(55, 46);
            pictureLight.SizeMode = PictureBoxSizeMode.Zoom;
            pictureLight.TabIndex = 1;
            pictureLight.TabStop = false;
            pictureLight.Visible = false;
            // 
            // picturePlane
            // 
            picturePlane.Anchor = AnchorStyles.Bottom;
            picturePlane.Image = (Image)resources.GetObject("picturePlane.Image");
            picturePlane.Location = new Point(46, 455);
            picturePlane.Name = "picturePlane";
            picturePlane.Size = new Size(156, 193);
            picturePlane.SizeMode = PictureBoxSizeMode.Zoom;
            picturePlane.TabIndex = 0;
            picturePlane.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(224, 224, 224);
            panel2.Controls.Add(buttonRear);
            panel2.Controls.Add(buttonSwitch);
            panel2.Controls.Add(buttonBrake);
            panel2.Controls.Add(buttonGas);
            panel2.Controls.Add(buttonBeep);
            panel2.Controls.Add(buttonThanks);
            panel2.Controls.Add(buttonBelt);
            panel2.Controls.Add(buttonTurbulence);
            panel2.Controls.Add(buttonLanding);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(255, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(427, 675);
            panel2.TabIndex = 1;
            // 
            // buttonRear
            // 
            buttonRear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonRear.BackColor = Color.Olive;
            buttonRear.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonRear.ForeColor = Color.White;
            buttonRear.Location = new Point(270, 432);
            buttonRear.Name = "buttonRear";
            buttonRear.Size = new Size(122, 85);
            buttonRear.TabIndex = 8;
            buttonRear.Text = "Rear";
            buttonRear.UseVisualStyleBackColor = false;
            buttonRear.Click += buttonRear_Click;
            // 
            // buttonSwitch
            // 
            buttonSwitch.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonSwitch.BackColor = Color.Navy;
            buttonSwitch.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSwitch.ForeColor = Color.White;
            buttonSwitch.Location = new Point(33, 584);
            buttonSwitch.Name = "buttonSwitch";
            buttonSwitch.Size = new Size(359, 64);
            buttonSwitch.TabIndex = 7;
            buttonSwitch.Text = "ON/OFF";
            buttonSwitch.UseVisualStyleBackColor = false;
            buttonSwitch.Click += buttonSwitch_Click;
            // 
            // buttonBrake
            // 
            buttonBrake.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonBrake.BackColor = Color.Maroon;
            buttonBrake.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBrake.ForeColor = Color.White;
            buttonBrake.Location = new Point(142, 432);
            buttonBrake.Name = "buttonBrake";
            buttonBrake.Size = new Size(122, 85);
            buttonBrake.TabIndex = 6;
            buttonBrake.Text = "Brake";
            buttonBrake.UseVisualStyleBackColor = false;
            buttonBrake.Click += buttonBrake_Click;
            // 
            // buttonGas
            // 
            buttonGas.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonGas.BackColor = Color.Green;
            buttonGas.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonGas.ForeColor = Color.White;
            buttonGas.Location = new Point(23, 432);
            buttonGas.Name = "buttonGas";
            buttonGas.Size = new Size(113, 85);
            buttonGas.TabIndex = 5;
            buttonGas.Text = "Gas";
            buttonGas.UseVisualStyleBackColor = false;
            buttonGas.Click += buttonGas_Click;
            // 
            // buttonBeep
            // 
            buttonBeep.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonBeep.BackColor = Color.FromArgb(255, 128, 0);
            buttonBeep.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBeep.Location = new Point(7, 340);
            buttonBeep.Name = "buttonBeep";
            buttonBeep.Size = new Size(417, 76);
            buttonBeep.TabIndex = 4;
            buttonBeep.Text = "Beep";
            buttonBeep.UseVisualStyleBackColor = false;
            buttonBeep.Click += buttonBeep_Click;
            // 
            // buttonThanks
            // 
            buttonThanks.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonThanks.BackColor = Color.FromArgb(255, 128, 0);
            buttonThanks.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonThanks.Location = new Point(7, 258);
            buttonThanks.Name = "buttonThanks";
            buttonThanks.Size = new Size(417, 76);
            buttonThanks.TabIndex = 3;
            buttonThanks.Text = "Təşəkkürlər";
            buttonThanks.UseVisualStyleBackColor = false;
            buttonThanks.Click += buttonThanks_Click;
            // 
            // buttonBelt
            // 
            buttonBelt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonBelt.BackColor = Color.FromArgb(255, 128, 0);
            buttonBelt.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBelt.Location = new Point(7, 176);
            buttonBelt.Name = "buttonBelt";
            buttonBelt.Size = new Size(417, 76);
            buttonBelt.TabIndex = 2;
            buttonBelt.Text = "Kəmərlər";
            buttonBelt.UseVisualStyleBackColor = false;
            buttonBelt.Click += buttonBelt_Click;
            // 
            // buttonTurbulence
            // 
            buttonTurbulence.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonTurbulence.BackColor = Color.FromArgb(255, 128, 0);
            buttonTurbulence.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonTurbulence.Location = new Point(7, 94);
            buttonTurbulence.Name = "buttonTurbulence";
            buttonTurbulence.Size = new Size(417, 76);
            buttonTurbulence.TabIndex = 1;
            buttonTurbulence.Text = "Turbulans";
            buttonTurbulence.UseVisualStyleBackColor = false;
            buttonTurbulence.Click += buttonTurbulence_Click;
            // 
            // buttonLanding
            // 
            buttonLanding.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonLanding.BackColor = Color.FromArgb(255, 128, 0);
            buttonLanding.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLanding.Location = new Point(7, 12);
            buttonLanding.Name = "buttonLanding";
            buttonLanding.Size = new Size(417, 76);
            buttonLanding.TabIndex = 0;
            buttonLanding.Text = "Eniş hazırlığı";
            buttonLanding.UseVisualStyleBackColor = false;
            buttonLanding.Click += buttonLanding_Click;
            // 
            // timerPlane
            // 
            timerPlane.Interval = 10;
            timerPlane.Tick += timerPlane_Tick;
            // 
            // timerRear
            // 
            timerRear.Interval = 10;
            timerRear.Tick += timerRear_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 675);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureLight).EndInit();
            ((System.ComponentModel.ISupportInitialize)picturePlane).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Button buttonLanding;
        private Button buttonTurbulence;
        private Button buttonBeep;
        private Button buttonThanks;
        private Button buttonBelt;
        private Button buttonSwitch;
        private Button buttonBrake;
        private Button buttonGas;
        private PictureBox pictureLight;
        private PictureBox picturePlane;
        private System.Windows.Forms.Timer timerPlane;
        private Button buttonRear;
        private System.Windows.Forms.Timer timerRear;
    }
}
