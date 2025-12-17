namespace juegoNacional
{
    partial class Contenedor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Contenedor));
            pictureBox3 = new PictureBox();
            button12 = new Button();
            button1 = new Button();
            button2 = new Button();
            pictureBox17 = new PictureBox();
            pictureBox15 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox17).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox15).BeginInit();
            SuspendLayout();
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.LightBlue;
            pictureBox3.BackgroundImage = (Image)resources.GetObject("pictureBox3.BackgroundImage");
            pictureBox3.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox3.Location = new Point(277, 42);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(462, 222);
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // button12
            // 
            button12.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            button12.BackColor = Color.CornflowerBlue;
            button12.Cursor = Cursors.Hand;
            button12.FlatAppearance.BorderColor = Color.Purple;
            button12.FlatAppearance.MouseDownBackColor = Color.FromArgb(192, 0, 192);
            button12.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 0, 192);
            button12.FlatStyle = FlatStyle.Flat;
            button12.Font = new Font("OCR A Extended", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            button12.ForeColor = Color.Navy;
            button12.Location = new Point(277, 382);
            button12.Name = "button12";
            button12.Size = new Size(462, 40);
            button12.TabIndex = 127;
            button12.Text = "JUGAR";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button12_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            button1.BackColor = Color.CornflowerBlue;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.Purple;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(192, 0, 192);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 0, 192);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("OCR A Extended", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = Color.Navy;
            button1.Location = new Point(277, 430);
            button1.Name = "button1";
            button1.Size = new Size(462, 40);
            button1.TabIndex = 128;
            button1.Text = "INSTRUCCIONES";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            button2.BackColor = Color.CornflowerBlue;
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderColor = Color.Purple;
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(192, 0, 192);
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 0, 192);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("OCR A Extended", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            button2.ForeColor = Color.Navy;
            button2.Location = new Point(277, 478);
            button2.Name = "button2";
            button2.Size = new Size(462, 40);
            button2.TabIndex = 129;
            button2.Text = "CAMBIAR USUARIO";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // pictureBox17
            // 
            pictureBox17.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox17.BackColor = SystemColors.ActiveCaption;
            pictureBox17.BackgroundImage = (Image)resources.GetObject("pictureBox17.BackgroundImage");
            pictureBox17.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox17.Location = new Point(957, 12);
            pictureBox17.Name = "pictureBox17";
            pictureBox17.Size = new Size(32, 34);
            pictureBox17.TabIndex = 146;
            pictureBox17.TabStop = false;
            pictureBox17.Click += pictureBox17_Click;
            // 
            // pictureBox15
            // 
            pictureBox15.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox15.BackColor = SystemColors.ActiveCaption;
            pictureBox15.BackgroundImage = (Image)resources.GetObject("pictureBox15.BackgroundImage");
            pictureBox15.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox15.Location = new Point(924, 12);
            pictureBox15.Name = "pictureBox15";
            pictureBox15.Size = new Size(32, 34);
            pictureBox15.TabIndex = 145;
            pictureBox15.TabStop = false;
            pictureBox15.Click += pictureBox15_Click;
            // 
            // Contenedor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1000, 650);
            Controls.Add(pictureBox17);
            Controls.Add(pictureBox15);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(button12);
            Controls.Add(pictureBox3);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            IsMdiContainer = true;
            Name = "Contenedor";
            Text = "Contenedor";
            MouseDown += Contenedor_MouseDown;
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox17).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox15).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox pictureBox3;
        private Button button12;
        private Button button1;
        private Button button2;
        private PictureBox pictureBox17;
        private PictureBox pictureBox15;
    }
}