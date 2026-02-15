using Lab2;

namespace lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double[,] Adata =
            {
        {2, -1, 5},
        {1, 1, -3},
        {2, 4, 1}
    };

            double[] Bdata = { 10, -2, 1 };

            Matrix A = new Matrix(Adata);

            double[] solution = CramerSolver.Solve(A, Bdata);

            string result = "";

            for (int i = 0; i < solution.Length; i++)
                result += $"x{i + 1} = {solution[i]}\n";

            MessageBox.Show(result);
        }

    }
}
