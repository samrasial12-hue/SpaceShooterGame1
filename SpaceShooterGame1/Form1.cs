using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EZInput;

namespace SpaceShooterGame1
{
    public partial class frmGame : Form
    {
        List<PictureBox> fires = new List<PictureBox>();
        List<PictureBox> enemyFires = new List<PictureBox>();
        List<PictureBox> enemies = new List<PictureBox>();
        List<int> enemyDirections = new List<int>();

        PictureBox enemy2 = new PictureBox();
        PictureBox enemy3 = new PictureBox();
        PictureBox activeEnemy = null;

        int score = 0;
        int level = 1;
        int enemySpeed = 4;
        int level3Kills = 0;

        int enemyFireDelay = 0;
        Random random = new Random();

        bool spacePressed = false;

        PictureBox playerExplosion = new PictureBox();
        int explosionFrame = 0;
        bool isExploding = false;
        int explosionDelay = 0;

        
        PictureBox enemyExplosion = new PictureBox();
        int enemyExplosionFrame = 0;
        bool isEnemyExploding = false;
        int enemyExplosionDelay = 0;

        public frmGame()
        {
            InitializeComponent();

            
            enemy2.Image = picEnemy.Image;
            enemy2.Size = picEnemy.Size;
            enemy2.SizeMode = PictureBoxSizeMode.Zoom;
            enemy2.BackColor = Color.Transparent;
            enemy2.Visible = false;
            this.Controls.Add(enemy2);

            
            enemy3.Image = picEnemy.Image;
            enemy3.Size = picEnemy.Size;
            enemy3.SizeMode = PictureBoxSizeMode.Zoom;
            enemy3.BackColor = Color.Transparent;
            enemy3.Visible = false;
            this.Controls.Add(enemy3);

            enemies.Add(picEnemy);
            enemies.Add(enemy2);
            enemies.Add(enemy3);

            enemyDirections.Add(1);
            enemyDirections.Add(-1);
            enemyDirections.Add(1);
        }

        private void frmGame_Load(object sender, EventArgs e)
        {
            gameTimer.Stop();

            lblTitle.Text = "SPACE SHOOTER";
            lblTitle.Visible = true;
            lblTitle.BringToFront();

            btnStart.Text = "START GAME";
            btnStart.Visible = true;
            btnStart.BringToFront();

            picPlayer.Visible = false;

            foreach (PictureBox enemy in enemies)
                enemy.Visible = false;

            lblScore.Visible = false;
            lblLevel.Visible = false;
        }

        
        private void SetEnemyPositions()
        {
            if (level == 1)
            {
                picEnemy.Left =
                    (this.ClientSize.Width - picEnemy.Width) / 2;
                picEnemy.Top = 10;
            }
            else if (level == 2)
            {
                picEnemy.Left = 50;
                picEnemy.Top = 10;

                enemy2.Left =
                    this.ClientSize.Width - enemy2.Width - 50;
                enemy2.Top = 10;
            }
            else if (level == 3)
            {
                picEnemy.Left = 20;
                picEnemy.Top = 10;

                enemy2.Left =
                    (this.ClientSize.Width - enemy2.Width) / 2;
                enemy2.Top = 10;

                enemy3.Left =
                    this.ClientSize.Width - enemy3.Width - 20;
                enemy3.Top = 10;
            }
        }

        
        private void UpdateLevel()
        {
            int oldLevel = level;

            if (score >= 100)
            {
                level = 3;
                enemySpeed = 10;
            }
            else if (score >= 50)
            {
                level = 2;
                enemySpeed = 7;
            }
            else
            {
                level = 1;
                enemySpeed = 4;
            }

            lblLevel.Text = "Level: " + level;

            if (oldLevel != level)
            {
                SetEnemyPositions();

                picEnemy.Visible = true;
                enemy2.Visible = level >= 2;
                enemy3.Visible = level >= 3;

                if (level == 3)
                    level3Kills = 1;
            }
        }

        
        private void btnStart_Click(object sender, EventArgs e)
        {
            score = 0;
            level = 1;
            enemySpeed = 4;
            level3Kills = 0;
            enemyFireDelay = 0;

            lblScore.Text = "Score: 0";
            lblLevel.Text = "Level: 1";

            lblScore.Visible = true;
            lblLevel.Visible = true;

            lblScore.BringToFront();
            lblLevel.BringToFront();

            lblTitle.Visible = false;
            btnStart.Visible = false;

            picPlayer.Visible = true;

            picPlayer.Left =
                (this.ClientSize.Width - picPlayer.Width) / 2;

            picPlayer.Top =
                this.ClientSize.Height - picPlayer.Height - 20;

            picEnemy.Visible = true;
            enemy2.Visible = false;
            enemy3.Visible = false;

            SetEnemyPositions();

            enemyDirections[0] = 1;
            enemyDirections[1] = -1;
            enemyDirections[2] = 1;

            isExploding = false;
            explosionFrame = 0;
            explosionDelay = 0;

            isEnemyExploding = false;
            enemyExplosionFrame = 0;
            enemyExplosionDelay = 0;
            activeEnemy = null;

            spacePressed = false;

            if (playerExplosion.Parent == this)
                this.Controls.Remove(playerExplosion);

            if (enemyExplosion.Parent == this)
                this.Controls.Remove(enemyExplosion);

           
            foreach (PictureBox fire in fires)
            {
                this.Controls.Remove(fire);
                fire.Dispose();
            }

            fires.Clear();

            
            ClearEnemyFires();

            this.ActiveControl = null;

            gameTimer.Start();
        }

        
        private void StartPlayerExplosion()
        {
            if (isExploding)
                return;

            isExploding = true;
            explosionFrame = 0;
            explosionDelay = 0;

            playerExplosion.Left = picPlayer.Left;
            playerExplosion.Top = picPlayer.Top;
            playerExplosion.Width = picPlayer.Width;
            playerExplosion.Height = picPlayer.Height;

            playerExplosion.SizeMode = PictureBoxSizeMode.Zoom;
            playerExplosion.BackColor = Color.Transparent;
            playerExplosion.Image = Properties.Resources.explosion1;

            if (playerExplosion.Parent != this)
                this.Controls.Add(playerExplosion);

            playerExplosion.BringToFront();

            picPlayer.Visible = false;
        }

        
        private void ShowEndScreen(bool won)
        {
            gameTimer.Stop();

            lblTitle.Text = won ? "YOU WIN!" : "GAME OVER";
            lblTitle.Visible = true;
            lblTitle.BringToFront();

            btnStart.Text = "PLAY AGAIN";
            btnStart.Visible = true;
            btnStart.BringToFront();

            lblScore.Visible = true;
            lblLevel.Visible = true;

            if (!won)
            {
                new System.Media.SoundPlayer(
                    System.IO.Path.Combine(
                        Application.StartupPath,
                        @"sounds\mixkit-arcade-retro-game-over-213.wav"
                    )).Play();
            }
        }

        
        private bool AllEnemiesDestroyed()
        {
            foreach (PictureBox enemy in enemies)
            {
                if (enemy.Visible)
                    return false;
            }

            return true;
        }

        
        private void CreatePlayerFire()
        {
            PictureBox fire = new PictureBox();

            fire.Image = Properties.Resources.fire;
            fire.Width = 15;
            fire.Height = 15;

            fire.SizeMode = PictureBoxSizeMode.StretchImage;
            fire.BackColor = Color.Transparent;

            fire.Left = picPlayer.Left +
                (picPlayer.Width / 2) - 5;

            fire.Top = picPlayer.Top;

            this.Controls.Add(fire);
            fires.Add(fire);

            fire.BringToFront();
        }

        
        private void CreateEnemyFire(PictureBox enemy)
        {
            PictureBox fire = new PictureBox();

            fire.Image = (Image)Properties.Resources.fire.Clone();
            fire.Image.RotateFlip(RotateFlipType.Rotate180FlipNone);

            fire.Width = 20;
            fire.Height = 20;

            fire.SizeMode = PictureBoxSizeMode.StretchImage;
            fire.BackColor = Color.Transparent;

            fire.Left = enemy.Left + enemy.Width / 2 - 12;
            fire.Top = enemy.Bottom;

            this.Controls.Add(fire);
            enemyFires.Add(fire);

            fire.BringToFront();
        }

        
        private void EnemyFiring()
        {
            enemyFireDelay++;

            if (enemyFireDelay >= 45)
            {
                enemyFireDelay = 0;

                List<PictureBox> visibleEnemies =
                    enemies.FindAll(x => x.Visible);

                if (visibleEnemies.Count > 0)
                {
                    int index = random.Next(visibleEnemies.Count);
                    CreateEnemyFire(visibleEnemies[index]);
                }
            }
        }

        
        private void ClearEnemyFires()
        {
            foreach (PictureBox fire in enemyFires)
            {
                this.Controls.Remove(fire);
                fire.Image?.Dispose();
                fire.Dispose();
            }

            enemyFires.Clear();
        }

        
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            
            if (!isEnemyExploding)
            {
                for (int i = 0; i < enemies.Count; i++)
                {
                    PictureBox enemy = enemies[i];

                    if (enemy.Visible)
                    {
                        enemy.Left +=
                            enemySpeed * enemyDirections[i];

                        if (enemy.Right >= this.ClientSize.Width)
                            enemyDirections[i] = -1;

                        if (enemy.Left <= 0)
                            enemyDirections[i] = 1;
                    }
                }
            }

            
            if (isEnemyExploding)
            {
                enemyExplosionDelay++;

                if (enemyExplosionDelay >= 5)
                {
                    enemyExplosionDelay = 0;

                    if (enemyExplosionFrame == 1)
                    {
                        enemyExplosion.Image =
                            Properties.Resources.enemyExplosion2;

                        enemyExplosionFrame = 2;
                    }
                    else if (enemyExplosionFrame == 2)
                    {
                        enemyExplosion.Image =
                            Properties.Resources.enemyExplosion3;

                        enemyExplosionFrame = 3;
                    }
                    else
                    {
                        this.Controls.Remove(enemyExplosion);

                        isEnemyExploding = false;

                        if (activeEnemy != null && level < 3)
                        {
                            activeEnemy.Visible = true;
                            activeEnemy.Top = 10;
                        }

                        activeEnemy = null;

                        
                        if (level == 3 &&
                            level3Kills >= 3 &&
                            AllEnemiesDestroyed())
                        {
                            ShowEndScreen(true);
                            return;
                        }
                    }
                }
            }

           
            if (!isExploding)
            {
                foreach (PictureBox enemy in enemies)
                {
                    if (enemy.Visible &&
                        picPlayer.Bounds.IntersectsWith(enemy.Bounds))
                    {
                        StartPlayerExplosion();
                        break;
                    }
                }
            }

           
            if (isExploding)
            {
                explosionDelay++;

                if (explosionDelay >= 5)
                {
                    explosionDelay = 0;

                    if (explosionFrame == 0)
                    {
                        playerExplosion.Image =
                            Properties.Resources.explosion1;
                    }
                    else if (explosionFrame == 1)
                    {
                        playerExplosion.Image =
                            Properties.Resources.explosion2;
                    }
                    else if (explosionFrame == 2)
                    {
                        playerExplosion.Image =
                            Properties.Resources.explosion3;
                    }

                    explosionFrame++;

                    if (explosionFrame > 3)
                    {
                        this.Controls.Remove(playerExplosion);
                        ShowEndScreen(false);
                    }
                }

                return;
            }

           
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
                picPlayer.Left -= 10;

            if (Keyboard.IsKeyPressed(Key.RightArrow))
                picPlayer.Left += 10;

            if (Keyboard.IsKeyPressed(Key.UpArrow))
                picPlayer.Top -= 10;

            if (Keyboard.IsKeyPressed(Key.DownArrow))
                picPlayer.Top += 10;

           
            if (picPlayer.Left < 0)
                picPlayer.Left = 0;

            if (picPlayer.Right > this.ClientSize.Width)
                picPlayer.Left =
                    this.ClientSize.Width - picPlayer.Width;

            if (picPlayer.Top < 0)
                picPlayer.Top = 0;

            if (picPlayer.Bottom > this.ClientSize.Height)
                picPlayer.Top =
                    this.ClientSize.Height - picPlayer.Height;

           
            if (Keyboard.IsKeyPressed(Key.Space))
            {
                if (!spacePressed && !isExploding)
                {
                    CreatePlayerFire();
                    spacePressed = true;
                }
            }
            else
            {
                spacePressed = false;
            }

           
            EnemyFiring();

           
            for (int i = 0; i < fires.Count; i++)
            {
                fires[i].Top -= 7;
                fires[i].BringToFront();
            }

            
            for (int i = 0; i < enemyFires.Count; i++)
            {
                enemyFires[i].Top += 6;
                enemyFires[i].BringToFront();
            }

            
            for (int i = fires.Count - 1; i >= 0; i--)
            {
                if (isEnemyExploding)
                    break;

                foreach (PictureBox enemy in enemies)
                {
                    if (enemy.Visible &&
                        fires[i].Bounds.IntersectsWith(enemy.Bounds))
                    {
                        isEnemyExploding = true;
                        activeEnemy = enemy;

                        enemyExplosionFrame = 1;
                        enemyExplosionDelay = 0;

                        enemyExplosion.Left = enemy.Left;
                        enemyExplosion.Top = enemy.Top;
                        enemyExplosion.Width = enemy.Width;
                        enemyExplosion.Height = enemy.Height;

                        enemyExplosion.SizeMode =
                            PictureBoxSizeMode.Zoom;

                        enemyExplosion.BackColor = Color.Transparent;

                        enemyExplosion.Image =
                            Properties.Resources.enemyExplosion1;

                        enemyExplosion.Visible = true;

                        this.Controls.Add(enemyExplosion);
                        enemyExplosion.BringToFront();

                        enemy.Visible = false;

                        
                        var hitSound =
                            new WMPLib.WindowsMediaPlayer();

                        hitSound.URL = System.IO.Path.Combine(
                            Application.StartupPath,
                            @"sounds\mixkit-game-gun-shot-1662.mp3"
                        );

                        hitSound.controls.play();

                        
                        score += 10;

                        lblScore.Text = "Score: " + score;
                        lblScore.Visible = true;
                        lblScore.BringToFront();

                        int previousLevel = level;

                        UpdateLevel();

                        
                        if (level == 3)
                        {
                            if (previousLevel < 3)
                                level3Kills = 1;
                            else
                                level3Kills++;
                        }

                        enemy.Visible = false;

                        this.Controls.Remove(fires[i]);
                        fires[i].Dispose();
                        fires.RemoveAt(i);

                        break;
                    }
                }
            }

            
            for (int i = enemyFires.Count - 1; i >= 0; i--)
            {
                if (enemyFires[i].Bounds.IntersectsWith(picPlayer.Bounds))
                {
                    RemoveEnemyFireAt(i);
                    StartPlayerExplosion();
                    break;
                }
            }

            
            for (int i = fires.Count - 1; i >= 0; i--)
            {
                if (fires[i].Bottom < 0)
                {
                    this.Controls.Remove(fires[i]);
                    fires[i].Dispose();
                    fires.RemoveAt(i);
                }
            }

            
            for (int i = enemyFires.Count - 1; i >= 0; i--)
            {
                if (enemyFires[i].Top > this.ClientSize.Height)
                {
                    RemoveEnemyFireAt(i);
                }
            }
        }

        
        private void RemoveEnemyFireAt(int index)
        {
            PictureBox fire = enemyFires[index];

            this.Controls.Remove(fire);

            fire.Image?.Dispose();
            fire.Dispose();

            enemyFires.RemoveAt(index);
        }

        private void picPlayer_Click(object sender, EventArgs e)
        {
        }

        private void picPlayer_Click_1(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void picPlayer_Click_2(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
