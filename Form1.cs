namespace Shooting_game
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

  
        public partial class Form1 : Form
        {
            // =========================
            // PLAYER MOVEMENT
            // =========================

            bool moveLeft = false;
            bool moveRight = false;
            bool moveUp = false;
            bool moveDown = false;

            int playerSpeed = 8;

            // =========================
            // BULLET
            // =========================

            bool bulletActive = false;

            double bulletX = 0;
            double bulletY = 0;

            double bulletSpeedX = 0;
            double bulletSpeedY = 0;

            int bulletSpeed = 12;

            // =========================
            // ENEMY
            // =========================

            int enemySpeed = 3;

            // =========================
            // SCORE
            // =========================

            int score = 0;

            Random rand = new Random();


            // =========================
            // FORM CONSTRUCTOR
            // =========================

            public Form1()
            {
                InitializeComponent();

                // Allow form to receive keyboard input
                KeyPreview = true;

                // Connect keyboard events
                KeyDown += Form1_KeyDown;
                KeyUp += Form1_KeyUp;

                // Connect mouse event
                MouseClick += Form1_MouseClick;

                // Connect timer event
                gameTimer.Tick += gameTimer_Tick;

                // Timer speed
                gameTimer.Interval = 20;

                // Hide bullet at the beginning
                picBullet.Visible = false;

                // Initial score
                lblScore.Text = "Score: 0";

                // Start game
                gameTimer.Start();
            }


            // =========================
            // KEY DOWN
            // =========================

            private void Form1_KeyDown(object? sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Left ||
                    e.KeyCode == Keys.A)
                {
                    moveLeft = true;
                }

                if (e.KeyCode == Keys.Right ||
                    e.KeyCode == Keys.D)
                {
                    moveRight = true;
                }

                if (e.KeyCode == Keys.Up ||
                    e.KeyCode == Keys.W)
                {
                    moveUp = true;
                }

                if (e.KeyCode == Keys.Down ||
                    e.KeyCode == Keys.S)
                {
                    moveDown = true;
                }
            }


            // =========================
            // KEY UP
            // =========================

            private void Form1_KeyUp(object? sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Left ||
                    e.KeyCode == Keys.A)
                {
                    moveLeft = false;
                }

                if (e.KeyCode == Keys.Right ||
                    e.KeyCode == Keys.D)
                {
                    moveRight = false;
                }

                if (e.KeyCode == Keys.Up ||
                    e.KeyCode == Keys.W)
                {
                    moveUp = false;
                }

                if (e.KeyCode == Keys.Down ||
                    e.KeyCode == Keys.S)
                {
                    moveDown = false;
                }
            }


            // =========================
            // MOUSE CLICK
            // =========================

            private void Form1_MouseClick(object? sender,
                                          MouseEventArgs e)
            {
                // Only allow one bullet at a time
                if (!bulletActive)
                {
                    FireBullet(e.X, e.Y);
                }
            }


            // =========================
            // GAME LOOP
            // =========================

            private void gameTimer_Tick(object? sender,
                                        EventArgs e)
            {
                MovePlayer();

                MoveEnemy();

                MoveBullet();

                CheckBulletCollision();
            }


            // =========================
            // MOVE PLAYER
            // =========================

            private void MovePlayer()
            {
                if (moveLeft && picPlayer.Left > 0)
                {
                    picPlayer.Left -= playerSpeed;
                }

                if (moveRight &&
                    picPlayer.Right < ClientSize.Width)
                {
                    picPlayer.Left += playerSpeed;
                }

                if (moveUp && picPlayer.Top > 0)
                {
                    picPlayer.Top -= playerSpeed;
                }

                if (moveDown &&
                    picPlayer.Bottom < ClientSize.Height)
                {
                    picPlayer.Top += playerSpeed;
                }
            }


            // =========================
            // FIRE BULLET
            // =========================

            private void FireBullet(int targetX,
                                    int targetY)
            {
                bulletActive = true;

                picBullet.Visible = true;

                // Start bullet from center of player
                bulletX =
                    picPlayer.Left +
                    picPlayer.Width / 2.0 -
                    picBullet.Width / 2.0;

                bulletY =
                    picPlayer.Top +
                    picPlayer.Height / 2.0 -
                    picBullet.Height / 2.0;

                picBullet.Left = (int)bulletX;
                picBullet.Top = (int)bulletY;


                // Find center of player
                double playerCenterX =
                    picPlayer.Left +
                    picPlayer.Width / 2.0;

                double playerCenterY =
                    picPlayer.Top +
                    picPlayer.Height / 2.0;


                // Direction from player to mouse
                double dx =
                    targetX - playerCenterX;

                double dy =
                    targetY - playerCenterY;


                // Calculate distance
                double distance =
                    Math.Sqrt(dx * dx + dy * dy);


                // Prevent division by zero
                if (distance > 0)
                {
                    bulletSpeedX =
                        dx / distance * bulletSpeed;

                    bulletSpeedY =
                        dy / distance * bulletSpeed;
                }
            }


            // =========================
            // MOVE BULLET
            // =========================

            private void MoveBullet()
            {
                if (!bulletActive)
                {
                    return;
                }


                bulletX += bulletSpeedX;
                bulletY += bulletSpeedY;


                picBullet.Left =
                    (int)bulletX;

                picBullet.Top =
                    (int)bulletY;


                // Remove bullet if it leaves screen
                if (picBullet.Right < 0 ||
                    picBullet.Left > ClientSize.Width ||
                    picBullet.Bottom < 0 ||
                    picBullet.Top > ClientSize.Height)
                {
                    bulletActive = false;

                    picBullet.Visible = false;
                }
            }


            // =========================
            // MOVE ENEMY
            // =========================

            private void MoveEnemy()
            {
                // Enemy moves toward the player

                int playerCenterX =
                    picPlayer.Left +
                    picPlayer.Width / 2;

                int playerCenterY =
                    picPlayer.Top +
                    picPlayer.Height / 2;


                int enemyCenterX =
                    picEnemy.Left +
                    picEnemy.Width / 2;

                int enemyCenterY =
                    picEnemy.Top +
                    picEnemy.Height / 2;


                // Horizontal movement
                if (enemyCenterX < playerCenterX)
                {
                    picEnemy.Left += enemySpeed;
                }
                else if (enemyCenterX > playerCenterX)
                {
                    picEnemy.Left -= enemySpeed;
                }


                // Vertical movement
                if (enemyCenterY < playerCenterY)
                {
                    picEnemy.Top += enemySpeed;
                }
                else if (enemyCenterY > playerCenterY)
                {
                    picEnemy.Top -= enemySpeed;
                }
            }


            // =========================
            // BULLET COLLISION
            // =========================

            private void CheckBulletCollision()
            {
                if (bulletActive &&
                    picBullet.Bounds.IntersectsWith(
                        picEnemy.Bounds))
                {
                    // Add score
                    score += 10;

                    lblScore.Text =
                        "Score: " + score;


                    // Remove bullet
                    bulletActive = false;

                    picBullet.Visible = false;


                    // Move enemy somewhere else
                    ResetEnemy();
                }
            }


            // =========================
            // RESET ENEMY
            // =========================

            private void ResetEnemy()
            {
                int maxX =
                    ClientSize.Width -
                    picEnemy.Width;

                int maxY =
                    ClientSize.Height -
                    picEnemy.Height;


                // Safety check
                if (maxX <= 0 || maxY <= 50)
                {
                    return;
                }


                picEnemy.Left =
                    rand.Next(0, maxX);

                picEnemy.Top =
                    rand.Next(50, maxY);
            }
        }
    }

