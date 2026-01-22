/*
 * Project: DrawingAnimation – Windows Forms
 * Author: Anita Dimitrova Nakeva
 * Faculty No: F113412
 */

using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace DrawingAnimation
{
    public partial class Form1 : Form
    {
        // Positions of the balls
        private int x1 = 50, y1 = 80;
        private int x2 = 200, y2 = 150;

        // Speed and direction of the balls
        private int dx1 = 4, dy1 = 3;
        private int dx2 = -3, dy2 = 4;

        // Ball size
        private const int BallSize = 30;

        // Margins (to avoid text area)
        private const int TopMargin = 50;
        private const int SideMargin = 10;

        private System.Windows.Forms.Timer animationTimer;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            InitializeTimer();
        }

        private void InitializeTimer()
        {
            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = 30;
            animationTimer.Tick += AnimationTimer_Tick;
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            // Move balls
            x1 += dx1;
            y1 += dy1;

            x2 += dx2;
            y2 += dy2;

            // Movement boundaries
            int left = SideMargin;
            int right = panelDraw.Width - BallSize - SideMargin;
            int top = TopMargin;
            int bottom = panelDraw.Height - BallSize - SideMargin;

            // Ball 1 wall collision
            if (x1 <= left || x1 >= right) dx1 = -dx1;
            if (y1 <= top || y1 >= bottom) dy1 = -dy1;

            // Ball 2 wall collision
            if (x2 <= left || x2 >= right) dx2 = -dx2;
            if (y2 <= top || y2 >= bottom) dy2 = -dy2;

            // Ball-to-ball collision
            CheckBallCollision();

            // Redraw
            panelDraw.Invalidate();
        }

        private void CheckBallCollision()
        {
            int dx = x1 - x2;
            int dy = y1 - y2;

            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance <= BallSize)
            {
                // Swap velocities
                int tempDx = dx1;
                int tempDy = dy1;

                dx1 = dx2;
                dy1 = dy2;

                dx2 = tempDx;
                dy2 = tempDy;
            }
        }

        private void panelDraw_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Title text from resources
            using (Font font = new Font("Arial", 14, FontStyle.Bold))
            {
                g.DrawString(
                    Properties.Resources.TitleText,
                    font,
                    Brushes.Purple,
                    SideMargin,
                    10);
            }

            // Draw balls
            g.FillEllipse(Brushes.Orange, x1, y1, BallSize, BallSize);
            g.FillEllipse(Brushes.Blue, x2, y2, BallSize, BallSize);
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            animationTimer.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            animationTimer.Stop();
        }

        private void ChangeLanguage(string culture)
        {
            System.Threading.Thread.CurrentThread.CurrentUICulture =
                new CultureInfo(culture);

            this.Text = Properties.Resources.TitleText;
            panelDraw.Invalidate();
        }

        private void bgToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangeLanguage("bg-BG");
        }

        private void enToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangeLanguage("en-US");
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Drawing Animation\n" +
                "Author: Anita Dimitrova Nakeva\n" +
                "Faculty No: F113412",
                "About",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
