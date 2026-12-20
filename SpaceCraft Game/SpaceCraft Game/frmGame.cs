using System.Media;

namespace SpaceCraft_Game
{
    

    public partial class frmGame : Form
    {
        int speed = 8;
        bool left, right;
        List<PictureBox> bullets = new List<PictureBox>();
        List<PictureBox> enemies = new List<PictureBox>();
        List<Explosion> explosions = new List<Explosion>();
        Random rnd = new Random();
        Image[] enemyImgs = new Image[3];
        Label lblLevel;

        int score = 0;
        int lives = 3;
        int level = 1;
        int spawnTimer = 0;
        int spawnLimit = 40;
        int enemySpeed = 3;
        bool goingToEnd = false;
        string assets = Path.Combine(Application.StartupPath, "Assets");

        void PlaySound(string file)
        {
            new SoundPlayer(Path.Combine(assets, file)).Play();
        }

        public frmGame()
        {
            InitializeComponent();
            ClientSize = new Size(800, 600);
            KeyPreview = true;
            DoubleBuffered = true;

            KeyDown += frmGame_KeyDown;
            KeyUp += frmGame_KeyUp;
            gameTimer.Tick += gameTimer_Tick;
            FormClosed += (s, e) => { if (!goingToEnd) Application.Exit(); };

            player.Image = Image.FromFile(Path.Combine(assets, "player.png"));
            player.Top = ClientSize.Height - player.Height - 20;
            player.Left = ClientSize.Width / 2 - player.Width / 2;

            for (int i = 0; i < 3; i++)
                enemyImgs[i] = Image.FromFile(Path.Combine(assets, "enemy" + (i + 1) + ".png"));

            lblLevel = new Label();
            lblLevel.AutoSize = true;
            lblLevel.ForeColor = Color.White;
            lblLevel.BackColor = Color.Transparent;
            lblLevel.Font = lblScore.Font;
            lblLevel.Location = new Point(ClientSize.Width / 2 - 40, lblScore.Top);
            Controls.Add(lblLevel);

            lblScore.Text = "Score: 0";
            lblLives.Text = "Lives: 3";
            ApplyLevel();

            gameTimer.Start();
        }

        void ApplyLevel()
        {
            lblLevel.Text = "Level: " + level;
            if (level == 1) { enemySpeed = 3; spawnLimit = 40; }
            if (level == 2) { enemySpeed = 5; spawnLimit = 30; }
            if (level == 3) { enemySpeed = 7; spawnLimit = 22; }
        }

        private void frmGame_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) left = true;
            if (e.KeyCode == Keys.Right) right = true;
            if (e.KeyCode == Keys.Space) Fire();
        }

        private void frmGame_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) left = false;
            if (e.KeyCode == Keys.Right) right = false;
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            // Player movement
            if (left && player.Left > 0) player.Left -= speed;
            if (right && player.Right < ClientSize.Width) player.Left += speed;

            // Bullets
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].Top -= 15;
                if (bullets[i].Bottom < 0)
                    RemoveBox(bullets, i);
            }

            // Enemy spawn
            spawnTimer++;
            if (spawnTimer >= spawnLimit)
            {
                spawnTimer = 0;
                SpawnEnemy();
            }

            // Enemies
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                var en = enemies[i];
                en.Top += enemySpeed;

                // Bullet hits enemy
                bool hit = false;
                for (int j = bullets.Count - 1; j >= 0; j--)
                {
                    if (bullets[j].Bounds.IntersectsWith(en.Bounds))
                    {
                        RemoveBox(bullets, j);
                        hit = true;
                        break;
                    }
                }

                if (hit)
                {
                    AddExplosion(en);
                    RemoveBox(enemies, i);
                    score += 10;
                    lblScore.Text = "Score: " + score;
                    PlaySound("explosion.wav");
                    CheckLevel();
                    if (goingToEnd) return;
                    continue;
                }

                // Enemy hits player
                if (en.Bounds.IntersectsWith(player.Bounds))
                {
                    AddExplosion(en);
                    RemoveBox(enemies, i);
                    lives--;
                    lblLives.Text = "Lives: " + lives;
                    PlaySound("explosion.wav");
                    if (lives <= 0)
                    {
                        Finish(false);
                        return;
                    }
                    continue;
                }

                // Enemy left the screen
                if (en.Top > ClientSize.Height)
                    RemoveBox(enemies, i);
            }

            // Explosion animation
            for (int i = explosions.Count - 1; i >= 0; i--)
            {
                explosions[i].Frame++;
                if (explosions[i].Frame > 12)
                    explosions.RemoveAt(i);
            }
            Invalidate();
        }

        void CheckLevel()
        {
            if (score >= 300)
            {
                Finish(true);
                return;
            }

            int newLevel = score >= 200 ? 3 : (score >= 100 ? 2 : 1);
            if (newLevel != level)
            {
                level = newLevel;
                ApplyLevel();
            }
        }

        void AddExplosion(PictureBox en)
        {
            explosions.Add(new Explosion
            {
                X = en.Left + en.Width / 2,
                Y = en.Top + en.Height / 2,
                Frame = 0
            });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            foreach (var ex in explosions)
            {
                int r = ex.Frame * 5;
                int alpha = Math.Max(0, 255 - ex.Frame * 20);

                using (var outer = new SolidBrush(Color.FromArgb(alpha, 255, 120, 0)))
                    e.Graphics.FillEllipse(outer, ex.X - r, ex.Y - r, r * 2, r * 2);

                int r2 = r / 2;
                using (var inner = new SolidBrush(Color.FromArgb(alpha, 255, 240, 120)))
                    e.Graphics.FillEllipse(inner, ex.X - r2, ex.Y - r2, r2 * 2, r2 * 2);
            }
        }

        private void Fire()
        {
            var b = new PictureBox();
            b.Size = new Size(14, 34);
            b.SizeMode = PictureBoxSizeMode.StretchImage;
            b.BackColor = Color.Transparent;
            b.Image = Image.FromFile(Path.Combine(assets, "Bullet.png"));
            b.Left = player.Left + player.Width / 2 - b.Width / 2;
            b.Top = player.Top - b.Height;
            Controls.Add(b);
            bullets.Add(b);
            PlaySound("shoot.wav");
        }

        private void SpawnEnemy()
        {
            var en = new PictureBox();
            en.Size = new Size(60, 60);
            en.SizeMode = PictureBoxSizeMode.StretchImage;
            en.BackColor = Color.Transparent;
            en.Image = enemyImgs[level - 1];
            en.Left = rnd.Next(0, ClientSize.Width - en.Width);
            en.Top = -en.Height;
            Controls.Add(en);
            enemies.Add(en);
        }

        private void RemoveBox(List<PictureBox> list, int index)
        {
            Controls.Remove(list[index]);
            list[index].Dispose();
            list.RemoveAt(index);
        }

        private void Finish(bool won)
        {
            gameTimer.Stop();
            goingToEnd = true;
            PlaySound(won ? "explosion.wav" : "gameover.wav");
            new frmEnd(won, score).Show();
            Close();
        }
    }
    class Explosion
    {
        public int X, Y, Frame;
    }
}