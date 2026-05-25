namespace MOPR8_SemicriteriaOfAViableTheory
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dataGridView1.RowCount = 3;
            dataGridView1.ColumnCount = 7;

            Random rnd = new Random();
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                for (int j = 0; j < dataGridView1.ColumnCount; j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value = rnd.Next(1, 200);
                }
            }
        }


        private void button_Exit_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение выхода", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button_MAUT_Click(object sender, EventArgs e)
        {
            int[,] matrix = new int[3, 7]; // матрица критериев
            double[,] matrix_U = new double[7, 3]; // матрица полезности
            double[,] matrix_U_transp = new double[3, 7]; // транспонированная матрица полезности
            double[] w = new double[7]; // матрица весов критериев
            double[] result = new double[3]; // результат
            string bestAlt; // лучшая альтернатива

            if (tBU11.Text == "" || tBU12.Text == "" || tBU13.Text == "" ||
                tBU21.Text == "" || tBU22.Text == "" || tBU23.Text == "" || 
                tBw1.Text == "" || tBw2.Text == "")
            {
                MessageBox.Show("Пожалуйста, заполните все поля для матрицы полезности и весов критериев.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 7; j++)
                    {
                        matrix[i, j] = Convert.ToInt32(dataGridView1.Rows[i].Cells[j].Value);
                    }
                }

                matrix_U[0, 0] = Convert.ToDouble(tBU11.Text);
                matrix_U[0, 1] = Convert.ToDouble(tBU12.Text);
                matrix_U[0, 2] = Convert.ToDouble(tBU13.Text);

                matrix_U[1, 0] = Convert.ToDouble(tBU21.Text);
                matrix_U[1, 1] = Convert.ToDouble(tBU22.Text);
                matrix_U[1, 2] = Convert.ToDouble(tBU23.Text);

                matrix_U[2, 0] = Convert.ToDouble(tBU31.Text);
                matrix_U[2, 1] = Convert.ToDouble(tBU32.Text);
                matrix_U[2, 2] = Convert.ToDouble(tBU33.Text);

                w[0] = Convert.ToDouble(tBw1.Text);
                w[1] = Convert.ToDouble(tBw2.Text);

                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 7; j++)
                    {
                        matrix_U_transp[i, j] = matrix_U[j, i];
                    }
                }
                for (int i = 0; i < 3; i++)
                {
                    double sum = 0;
                    for (int j = 0; j < 7; j++)
                    {
                        sum += matrix_U_transp[i, j] * w[j];
                    }
                    result[i] = sum;
                }
                labelU0.Text = "U0 = " + result[0].ToString();
                labelU1.Text = "U1 = " + result[1].ToString();
                labelU2.Text = "U2 = " + result[2].ToString();

                if((result[0] > result[1]) && (result[0] > result[2]))
                {
                    bestAlt = "A0";
                }
                else if (result[1] > result[2])
                {
                    bestAlt = "A1";
                }
                else
                {
                    bestAlt = "A2";
                }
                labelAlternative.Text = "Лучшая альтернатива: " + bestAlt;
            }
        }

        private void button_Clear_Click(object sender, EventArgs e)
        {
            tBU11.Clear();
            tBU12.Clear();
            tBU13.Clear();
            tBU21.Clear();
            tBU22.Clear();
            tBU23.Clear();
            tBU31.Clear();
            tBU32.Clear();
            tBU33.Clear();
            tBw1.Clear();
            tBw2.Clear();
            tBw3.Clear();
            tBw4.Clear();
            tBw5.Clear();
            tBw6.Clear();
                tBw7.Clear();
                labelU0.Text = "U0 = ";
                labelU1.Text = "U1 = ";
                labelU2.Text = "U2 = ";
                labelAlternative.Text = "Лучшая альтернатива: ";
        }
    }
}
