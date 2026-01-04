
namespace Lab12_Variant3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button buttonDijkstra;
        private System.Windows.Forms.Button buttonFloyd;
        private System.Windows.Forms.TextBox textBoxResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.buttonDijkstra = new System.Windows.Forms.Button();
            this.buttonFloyd = new System.Windows.Forms.Button();
            this.textBoxResult = new System.Windows.Forms.TextBox();

            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();

            // splitContainer1
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Top;
            this.splitContainer1.Height = 260;
            this.splitContainer1.SplitterDistance = 620;

            // dataGridView1
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Panel1.Controls.Add(this.dataGridView1);

            // pictureBox1
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.splitContainer1.Panel2.Controls.Add(this.pictureBox1);

            // buttonDijkstra
            this.buttonDijkstra.Location = new System.Drawing.Point(12, 270);
            this.buttonDijkstra.Size = new System.Drawing.Size(150, 40);
            this.buttonDijkstra.Text = "Dijkstra";
            this.buttonDijkstra.Click += new System.EventHandler(this.buttonDijkstra_Click);

            // buttonFloyd
            this.buttonFloyd.Location = new System.Drawing.Point(180, 270);
            this.buttonFloyd.Size = new System.Drawing.Size(150, 40);
            this.buttonFloyd.Text = "Floyd";
            this.buttonFloyd.Click += new System.EventHandler(this.buttonFloyd_Click);

            // textBoxResult
            this.textBoxResult.Location = new System.Drawing.Point(12, 320);
            this.textBoxResult.Size = new System.Drawing.Size(876, 220);
            this.textBoxResult.Multiline = true;
            this.textBoxResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            // Form1
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.buttonDijkstra);
            this.Controls.Add(this.buttonFloyd);
            this.Controls.Add(this.textBoxResult);
            this.Text = "Lab 12 – Variant 3 (Final)";

            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
