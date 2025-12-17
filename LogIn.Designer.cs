namespace juegoNacional
{
    partial class LogIn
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogIn));
            pictureBox1 = new PictureBox();
            textBox1 = new TextBox();
            txtpass = new TextBox();
            butacceder = new Button();
            txtuser = new TextBox();
            pictureBox17 = new PictureBox();
            pictureBox15 = new PictureBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox17).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox15).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Dock = DockStyle.Left;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(332, 330);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Thistle;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("OCR A Extended", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            textBox1.ForeColor = SystemColors.WindowFrame;
            textBox1.Location = new Point(356, 154);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(408, 31);
            textBox1.TabIndex = 3;
            textBox1.Text = "Usuario";
            // 
            // txtpass
            // 
            txtpass.BackColor = Color.Thistle;
            txtpass.BorderStyle = BorderStyle.None;
            txtpass.Cursor = Cursors.IBeam;
            txtpass.Font = new Font("OCR A Extended", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtpass.ForeColor = SystemColors.WindowFrame;
            txtpass.Location = new Point(352, 201);
            txtpass.Name = "txtpass";
            txtpass.Size = new Size(408, 31);
            txtpass.TabIndex = 4;
            txtpass.Text = "Contraseña";
            txtpass.Enter += txtpass_Enter;
            txtpass.Leave += txtpass_Leave;
            // 
            // butacceder
            // 
            butacceder.BackColor = Color.Linen;
            butacceder.Cursor = Cursors.Hand;
            butacceder.FlatAppearance.BorderColor = Color.FromArgb(255, 192, 128);
            butacceder.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 128);
            butacceder.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 192, 128);
            butacceder.FlatStyle = FlatStyle.Flat;
            butacceder.Font = new Font("Segoe UI", 18F, FontStyle.Italic, GraphicsUnit.Point);
            butacceder.Location = new Point(352, 255);
            butacceder.Name = "butacceder";
            butacceder.Size = new Size(408, 40);
            butacceder.TabIndex = 5;
            butacceder.Text = "ACCEDER";
            butacceder.UseVisualStyleBackColor = false;
            butacceder.Click += butacceder_Click;
            // 
            // txtuser
            // 
            txtuser.BackColor = Color.Thistle;
            txtuser.BorderStyle = BorderStyle.None;
            txtuser.Cursor = Cursors.IBeam;
            txtuser.Font = new Font("OCR A Extended", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtuser.ForeColor = SystemColors.WindowFrame;
            txtuser.Location = new Point(352, 154);
            txtuser.Name = "txtuser";
            txtuser.Size = new Size(408, 31);
            txtuser.TabIndex = 3;
            txtuser.Text = "Usuario";
            txtuser.TextChanged += txtuser_TextChanged;
            txtuser.Enter += txtuser_Enter;
            txtuser.Leave += txtuser_Leave;
            // 
            // pictureBox17
            // 
            pictureBox17.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox17.BackColor = Color.Transparent;
            pictureBox17.BackgroundImage = (Image)resources.GetObject("pictureBox17.BackgroundImage");
            pictureBox17.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox17.Cursor = Cursors.Hand;
            pictureBox17.Location = new Point(754, 0);
            pictureBox17.Name = "pictureBox17";
            pictureBox17.Size = new Size(25, 25);
            pictureBox17.TabIndex = 35;
            pictureBox17.TabStop = false;
            pictureBox17.Click += pictureBox17_Click;
            // 
            // pictureBox15
            // 
            pictureBox15.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox15.BackColor = Color.Transparent;
            pictureBox15.BackgroundImage = (Image)resources.GetObject("pictureBox15.BackgroundImage");
            pictureBox15.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox15.Cursor = Cursors.Hand;
            pictureBox15.Location = new Point(723, 0);
            pictureBox15.Name = "pictureBox15";
            pictureBox15.Size = new Size(25, 25);
            pictureBox15.TabIndex = 34;
            pictureBox15.TabStop = false;
            pictureBox15.BackColorChanged += pictureBox15_BackColorChanged;
            pictureBox15.Click += pictureBox15_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Location = new Point(442, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(244, 156);
            pictureBox2.TabIndex = 36;
            pictureBox2.TabStop = false;
            // 
            // LogIn
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(780, 330);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox17);
            Controls.Add(pictureBox15);
            Controls.Add(butacceder);
            Controls.Add(txtpass);
            Controls.Add(txtuser);
            Controls.Add(textBox1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "LogIn";
            Opacity = 0.9D;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            MouseDown += LogIn_MouseDown;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox17).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox15).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private TextBox textBox1;
        private TextBox txtpass;
        private Button butacceder;
        private TextBox txtuser;
        private PictureBox pictureBox17;
        private PictureBox pictureBox15;
        private PictureBox pictureBox2;
    }
}