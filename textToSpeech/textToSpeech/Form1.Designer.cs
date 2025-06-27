namespace textToSpeech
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
            this.volumetrackBar = new System.Windows.Forms.TrackBar();
            this.gendercomboBox = new System.Windows.Forms.ComboBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.TrackBar = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.rateTrackBar = new System.Windows.Forms.TrackBar();
            ((System.ComponentModel.ISupportInitialize)(this.volumetrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rateTrackBar)).BeginInit();
            this.SuspendLayout();
            // 
            // volumetrackBar
            // 
            this.volumetrackBar.Location = new System.Drawing.Point(510, 350);
            this.volumetrackBar.Maximum = 100;
            this.volumetrackBar.Name = "volumetrackBar";
            this.volumetrackBar.Size = new System.Drawing.Size(104, 45);
            this.volumetrackBar.TabIndex = 0;
            // 
            // gendercomboBox
            // 
            this.gendercomboBox.FormattingEnabled = true;
            this.gendercomboBox.Items.AddRange(new object[] {
            "Male",
            "Female"});
            this.gendercomboBox.Location = new System.Drawing.Point(36, 401);
            this.gendercomboBox.Name = "gendercomboBox";
            this.gendercomboBox.Size = new System.Drawing.Size(121, 23);
            this.gendercomboBox.TabIndex = 1;
            this.gendercomboBox.Text = "Male";
            this.gendercomboBox.SelectedIndexChanged += new System.EventHandler(this.gendercomboBox_SelectedIndexChanged);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBox1.Location = new System.Drawing.Point(36, 31);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(596, 295);
            this.textBox1.TabIndex = 2;
            this.textBox1.Text = "Enter your text here";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.button1.Location = new System.Drawing.Point(36, 362);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(121, 33);
            this.button1.TabIndex = 3;
            this.button1.Text = "Speak";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // TrackBar
            // 
            this.TrackBar.AutoSize = true;
            this.TrackBar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.TrackBar.Location = new System.Drawing.Point(442, 350);
            this.TrackBar.Name = "TrackBar";
            this.TrackBar.Size = new System.Drawing.Size(62, 21);
            this.TrackBar.TabIndex = 4;
            this.TrackBar.Text = "volume";
            this.TrackBar.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(410, 393);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 21);
            this.label2.TabIndex = 6;
            this.label2.Text = "Voice Speed";
            // 
            // rateTrackBar
            // 
            this.rateTrackBar.Location = new System.Drawing.Point(510, 393);
            this.rateTrackBar.Minimum = -10;
            this.rateTrackBar.Name = "rateTrackBar";
            this.rateTrackBar.Size = new System.Drawing.Size(104, 45);
            this.rateTrackBar.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.rateTrackBar);
            this.Controls.Add(this.TrackBar);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.gendercomboBox);
            this.Controls.Add(this.volumetrackBar);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.volumetrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rateTrackBar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private TrackBar volumetrackBar;
        private ComboBox gendercomboBox;
        private TextBox textBox1;
        private Button button1;
        private Label TrackBar;
        private Label label2;
        private TrackBar rateTrackBar;
    }
}