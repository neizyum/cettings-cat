namespace settings_app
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button1 = new Button();
            labelA = new Label();
            TBA = new TextBox();
            TBC = new TextBox();
            labelC = new Label();
            TBB = new TextBox();
            labelB = new Label();
            Ansver = new Label();
            label1 = new Label();
            info = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.LavenderBlush;
            button1.Font = new Font("Sitka Heading", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(582, 134);
            button1.Name = "button1";
            button1.Size = new Size(140, 45);
            button1.TabIndex = 0;
            button1.Text = "Let`s Go!";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // labelA
            // 
            labelA.AutoSize = true;
            labelA.BackColor = Color.Transparent;
            labelA.Font = new Font("NSimSun", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelA.ForeColor = Color.Azure;
            labelA.Location = new Point(55, 84);
            labelA.Name = "labelA";
            labelA.Size = new Size(34, 21);
            labelA.TabIndex = 1;
            labelA.Text = "A:";
            // 
            // TBA
            // 
            TBA.BackColor = Color.Azure;
            TBA.Location = new Point(106, 84);
            TBA.Name = "TBA";
            TBA.Size = new Size(86, 23);
            TBA.TabIndex = 2;
            TBA.TextChanged += TBA_TextChanged;
            // 
            // TBC
            // 
            TBC.BackColor = Color.Azure;
            TBC.Location = new Point(448, 84);
            TBC.Name = "TBC";
            TBC.Size = new Size(86, 23);
            TBC.TabIndex = 4;
            TBC.TextChanged += TBA_TextChanged;
            // 
            // labelC
            // 
            labelC.AutoSize = true;
            labelC.BackColor = Color.Transparent;
            labelC.Font = new Font("NSimSun", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelC.ForeColor = Color.Azure;
            labelC.Location = new Point(397, 84);
            labelC.Name = "labelC";
            labelC.Size = new Size(34, 21);
            labelC.TabIndex = 3;
            labelC.Text = "C:";
            // 
            // TBB
            // 
            TBB.BackColor = Color.Azure;
            TBB.Location = new Point(277, 84);
            TBB.Name = "TBB";
            TBB.Size = new Size(86, 23);
            TBB.TabIndex = 6;
            TBB.TextChanged += TBA_TextChanged;
            // 
            // labelB
            // 
            labelB.AutoSize = true;
            labelB.BackColor = Color.Transparent;
            labelB.Font = new Font("NSimSun", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelB.ForeColor = Color.Azure;
            labelB.Location = new Point(226, 84);
            labelB.Name = "labelB";
            labelB.Size = new Size(34, 21);
            labelB.TabIndex = 5;
            labelB.Text = "B:";
            // 
            // Ansver
            // 
            Ansver.AutoSize = true;
            Ansver.BackColor = Color.Transparent;
            Ansver.Font = new Font("Sitka Text", 20.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Ansver.ForeColor = Color.LavenderBlush;
            Ansver.Location = new Point(55, 222);
            Ansver.Name = "Ansver";
            Ansver.Size = new Size(267, 39);
            Ansver.TabIndex = 7;
            Ansver.Text = "Enter numbers . . .";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Sitka Heading", 14.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.LavenderBlush;
            label1.Location = new Point(30, 25);
            label1.Name = "label1";
            label1.Size = new Size(114, 28);
            label1.TabIndex = 8;
            label1.Text = "ax²+bx+c=0";
            // 
            // info
            // 
            info.AutoSize = true;
            info.BackColor = Color.Transparent;
            info.Font = new Font("Sitka Display", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            info.ForeColor = Color.LavenderBlush;
            info.Location = new Point(55, 333);
            info.Name = "info";
            info.Size = new Size(31, 35);
            info.TabIndex = 9;
            info.Text = "D";
            info.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1184, 661);
            Controls.Add(info);
            Controls.Add(label1);
            Controls.Add(Ansver);
            Controls.Add(TBB);
            Controls.Add(labelB);
            Controls.Add(TBC);
            Controls.Add(labelC);
            Controls.Add(TBA);
            Controls.Add(labelA);
            Controls.Add(button1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            Text = "No settings";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelA;
        private TextBox TBA;
        private TextBox TBC;
        private Label labelC;
        private TextBox TBB;
        private Label labelB;
        private Label Ansver;
        private Label label1;
        private Label info;
        internal Button button1;
    }
}
