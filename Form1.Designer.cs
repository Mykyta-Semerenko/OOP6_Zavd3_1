namespace WinFormsApp5
{
    partial class frmTV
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTV));
            label1 = new Label();
            rbtUT1 = new RadioButton();
            rbtInter = new RadioButton();
            rbt1p1 = new RadioButton();
            rbtSTB = new RadioButton();
            pctUT1 = new PictureBox();
            pctInter = new PictureBox();
            pctSTB = new PictureBox();
            pct1p1 = new PictureBox();
            lblCanal = new Label();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)pctUT1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctInter).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctSTB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pct1p1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(86, 33);
            label1.Name = "label1";
            label1.Size = new Size(212, 21);
            label1.TabIndex = 0;
            label1.Text = "Виберіть телевізійний канал";
            // 
            // rbtUT1
            // 
            rbtUT1.AutoSize = true;
            rbtUT1.Checked = true;
            rbtUT1.Location = new Point(86, 79);
            rbtUT1.Name = "rbtUT1";
            rbtUT1.Size = new Size(54, 25);
            rbtUT1.TabIndex = 1;
            rbtUT1.TabStop = true;
            rbtUT1.Text = "УТ1";
            rbtUT1.UseVisualStyleBackColor = true;
            rbtUT1.CheckedChanged += rbtUT1_CheckedChanged;
            // 
            // rbtInter
            // 
            rbtInter.AutoSize = true;
            rbtInter.Location = new Point(86, 110);
            rbtInter.Name = "rbtInter";
            rbtInter.Size = new Size(65, 25);
            rbtInter.TabIndex = 2;
            rbtInter.TabStop = true;
            rbtInter.Text = "Інтер";
            rbtInter.UseVisualStyleBackColor = true;
            rbtInter.CheckedChanged += rbtInter_CheckedChanged;
            // 
            // rbt1p1
            // 
            rbt1p1.AutoSize = true;
            rbt1p1.Location = new Point(86, 141);
            rbt1p1.Name = "rbt1p1";
            rbt1p1.Size = new Size(57, 25);
            rbt1p1.TabIndex = 3;
            rbt1p1.TabStop = true;
            rbt1p1.Text = "1+1";
            rbt1p1.UseVisualStyleBackColor = true;
            rbt1p1.CheckedChanged += rbt1p1_CheckedChanged;
            // 
            // rbtSTB
            // 
            rbtSTB.AutoSize = true;
            rbtSTB.Location = new Point(86, 172);
            rbtSTB.Name = "rbtSTB";
            rbtSTB.Size = new Size(55, 25);
            rbtSTB.TabIndex = 4;
            rbtSTB.TabStop = true;
            rbtSTB.Text = "СТБ";
            rbtSTB.UseVisualStyleBackColor = true;
            rbtSTB.CheckedChanged += rbtSTB_CheckedChanged;
            // 
            // pctUT1
            // 
            pctUT1.Location = new Point(211, 79);
            pctUT1.Name = "pctUT1";
            pctUT1.Size = new Size(150, 150);
            pctUT1.SizeMode = PictureBoxSizeMode.Zoom;
            pctUT1.TabIndex = 5;
            pctUT1.TabStop = false;
            // 
            // pctInter
            // 
            pctInter.Location = new Point(211, 79);
            pctInter.Name = "pctInter";
            pctInter.Size = new Size(150, 150);
            pctInter.SizeMode = PictureBoxSizeMode.Zoom;
            pctInter.TabIndex = 6;
            pctInter.TabStop = false;
            // 
            // pctSTB
            // 
            pctSTB.Location = new Point(211, 79);
            pctSTB.Name = "pctSTB";
            pctSTB.Size = new Size(150, 150);
            pctSTB.SizeMode = PictureBoxSizeMode.Zoom;
            pctSTB.TabIndex = 7;
            pctSTB.TabStop = false;
            // 
            // pct1p1
            // 
            pct1p1.Image = (Image)resources.GetObject("pct1p1.Image");
            pct1p1.Location = new Point(211, 79);
            pct1p1.Name = "pct1p1";
            pct1p1.Size = new Size(150, 150);
            pct1p1.SizeMode = PictureBoxSizeMode.Zoom;
            pct1p1.TabIndex = 8;
            pct1p1.TabStop = false;
            // 
            // lblCanal
            // 
            lblCanal.Location = new Point(54, 245);
            lblCanal.Name = "lblCanal";
            lblCanal.Size = new Size(409, 21);
            lblCanal.TabIndex = 9;
            lblCanal.Text = "_";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(388, 110);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 10;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // frmTV
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(488, 291);
            Controls.Add(btnExit);
            Controls.Add(lblCanal);
            Controls.Add(pct1p1);
            Controls.Add(pctSTB);
            Controls.Add(pctInter);
            Controls.Add(pctUT1);
            Controls.Add(rbtSTB);
            Controls.Add(rbt1p1);
            Controls.Add(rbtInter);
            Controls.Add(rbtUT1);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            Name = "frmTV";
            Text = "Телевізор";
            ((System.ComponentModel.ISupportInitialize)pctUT1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctInter).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctSTB).EndInit();
            ((System.ComponentModel.ISupportInitialize)pct1p1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RadioButton rbtUT1;
        private RadioButton rbtInter;
        private RadioButton rbt1p1;
        private RadioButton rbtSTB;
        private PictureBox pctUT1;
        private PictureBox pctInter;
        private PictureBox pctSTB;
        private PictureBox pct1p1;
        private Label lblCanal;
        private Button btnExit;
    }
}
