namespace Shooting_game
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
            picPlayer = new PictureBox();
            picEnemy = new PictureBox();
            picBullet = new PictureBox();
            gameTimer = new System.Windows.Forms.Timer(components);
            lblScore = new Label();
            ((System.ComponentModel.ISupportInitialize)picPlayer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEnemy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBullet).BeginInit();
            SuspendLayout();
            // 
            // picPlayer
            // 
            picPlayer.BackColor = Color.Blue;
            picPlayer.Image = (Image)resources.GetObject("picPlayer.Image");
            picPlayer.Location = new Point(273, 471);
            picPlayer.Name = "picPlayer";
            picPlayer.Size = new Size(50, 50);
            picPlayer.SizeMode = PictureBoxSizeMode.StretchImage;
            picPlayer.TabIndex = 0;
            picPlayer.TabStop = false;
            // 
            // picEnemy
            // 
            picEnemy.BackColor = Color.Red;
            picEnemy.BackgroundImage = (Image)resources.GetObject("picEnemy.BackgroundImage");
            picEnemy.Image = (Image)resources.GetObject("picEnemy.Image");
            picEnemy.Location = new Point(273, 102);
            picEnemy.Name = "picEnemy";
            picEnemy.Size = new Size(50, 50);
            picEnemy.SizeMode = PictureBoxSizeMode.StretchImage;
            picEnemy.TabIndex = 0;
            picEnemy.TabStop = false;
            // 
            // picBullet
            // 
            picBullet.BackColor = Color.Transparent;
            picBullet.BackgroundImage = (Image)resources.GetObject("picBullet.BackgroundImage");
            picBullet.Image = (Image)resources.GetObject("picBullet.Image");
            picBullet.Location = new Point(273, 268);
            picBullet.Name = "picBullet";
            picBullet.Size = new Size(50, 50);
            picBullet.SizeMode = PictureBoxSizeMode.StretchImage;
            picBullet.TabIndex = 0;
            picBullet.TabStop = false;
            // 
            // gameTimer
            // 
            gameTimer.Interval = 20;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblScore.ForeColor = Color.White;
            lblScore.Location = new Point(47, 34);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(27, 31);
            lblScore.TabIndex = 1;
            lblScore.Text = "0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(814, 575);
            Controls.Add(lblScore);
            Controls.Add(picBullet);
            Controls.Add(picEnemy);
            Controls.Add(picPlayer);
            Name = "Form1";
            Text = "Shooting Game";
            ((System.ComponentModel.ISupportInitialize)picPlayer).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEnemy).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBullet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picPlayer;
        private PictureBox picEnemy;
        private PictureBox picBullet;
        private System.Windows.Forms.Timer gameTimer;
        private Label lblScore;
    }
}
