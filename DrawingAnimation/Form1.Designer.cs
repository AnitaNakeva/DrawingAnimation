namespace DrawingAnimation
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelDraw;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem languageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bgToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem enToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelDraw = new System.Windows.Forms.Panel();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.languageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bgToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.enToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.languageToolStripMenuItem,
                this.helpToolStripMenuItem});

            this.languageToolStripMenuItem.Text = "Language";
            this.languageToolStripMenuItem.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
                    this.bgToolStripMenuItem,
                    this.enToolStripMenuItem});

            this.bgToolStripMenuItem.Text = "Български";
            this.enToolStripMenuItem.Text = "English";
            this.bgToolStripMenuItem.Click += bgToolStripMenuItem_Click;
            this.enToolStripMenuItem.Click += enToolStripMenuItem_Click;

            this.helpToolStripMenuItem.Text = "Help";
            this.helpToolStripMenuItem.DropDownItems.Add(this.aboutToolStripMenuItem);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;

            this.panelDraw.Location = new System.Drawing.Point(12, 40);
            this.panelDraw.Size = new System.Drawing.Size(500, 300);
            this.panelDraw.Paint += panelDraw_Paint;

            this.btnStart.Text = "Start";
            this.btnStart.Location = new System.Drawing.Point(12, 350);
            this.btnStart.Click += btnStart_Click;

            this.btnStop.Text = "Stop";
            this.btnStop.Location = new System.Drawing.Point(100, 350);
            this.btnStop.Click += btnStop_Click;

            this.Controls.Add(this.panelDraw);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;

            this.Text = "Drawing Animation";
            this.ClientSize = new System.Drawing.Size(530, 400);
        }
    }
}
