
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab12_Variant3
{
    public partial class Form1 : Form
    {
        const int INF = 999;

        int[,] graph =
        {
            {0, INF, INF, INF, 9, INF},
            {4, 0, INF, INF, 2, INF},
            {INF, INF, 0, INF, INF, 12},
            {INF, INF, INF, 0, 4, INF},
            {INF, INF, 3, INF, 0, 1},
            {INF, INF, INF, 4, INF, 0}
        };

        string[] V = { "a", "b", "c", "d", "e", "f" };

        public Form1()
        {
            InitializeComponent();
            InitGrid();
            pictureBox1.Image = Image.FromFile("graph_variant3.jpg");
        }

        void InitGrid()
        {
            dataGridView1.ColumnCount = 6;
            dataGridView1.RowCount = 6;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            for (int i = 0; i < 6; i++)
            {
                dataGridView1.Columns[i].HeaderText = V[i];
                dataGridView1.Rows[i].HeaderCell.Value = V[i];
            }

            for (int i = 0; i < 6; i++)
                for (int j = 0; j < 6; j++)
                    dataGridView1[j, i].Value = graph[i, j];
        }

        private void buttonDijkstra_Click(object sender, EventArgs e)
        {
            int n = 6;
            int start = 0;
            bool[] used = new bool[n];
            int[] dist = new int[n];

            for (int i = 0; i < n; i++) dist[i] = INF;
            dist[start] = 0;

            for (int i = 0; i < n; i++)
            {
                int v = -1;
                for (int j = 0; j < n; j++)
                    if (!used[j] && (v == -1 || dist[j] < dist[v]))
                        v = j;

                used[v] = true;

                for (int to = 0; to < n; to++)
                    if (graph[v, to] < INF)
                        dist[to] = Math.Min(dist[to], dist[v] + graph[v, to]);
            }

            textBoxResult.Text = "Алгоритм Дейкстри (джерело a):\r\n";
            for (int i = 0; i < n; i++)
                textBoxResult.Text += $"a → {V[i]} = {dist[i]}\r\n";
        }

        private void buttonFloyd_Click(object sender, EventArgs e)
        {
            int n = 6;
            int[,] d = (int[,])graph.Clone();

            for (int k = 0; k < n; k++)
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        if (d[i, k] + d[k, j] < d[i, j])
                            d[i, j] = d[i, k] + d[k, j];

            textBoxResult.Text = "Алгоритм Флойда (матриця):\r\n";
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    textBoxResult.Text += $"{d[i, j],4}";
                textBoxResult.Text += "\r\n";
            }
        }
    }
}
