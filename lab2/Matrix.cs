using System;

namespace Lab2
{
    /// <summary>
    /// Конструктор створення матриці з двовимірного масиву.
    /// </summary>
    /// <param name="input">Вхідний масив даних</param>

    public class Matrix
    {
        private double[,] data;
        public int Size { get; }

        public Matrix(double[,] input)
        {
            Size = input.GetLength(0);
            data = new double[Size, Size];

            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    data[i, j] = input[i, j];
        }

        public Matrix(Matrix other)
        {
            Size = other.Size;
            data = new double[Size, Size];

            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    data[i, j] = other.data[i, j];
        }

        ~Matrix() { }

        public double Get(int i, int j)
        {
            return data[i, j];
        }

        public void Set(int i, int j, double value)
        {
            data[i, j] = value;
        }

        public Matrix ReplaceColumn(int col, double[] vector)
        {
            Matrix result = new Matrix(this);

            for (int i = 0; i < Size; i++)
                result.data[i, col] = vector[i];

            return result;
        }

        private Matrix Minor(int row, int col)
        {
            Matrix result = new Matrix(Size - 1);
            int r = 0;

            for (int i = 0; i < Size; i++)
            {
                if (i == row) continue;
                int c = 0;

                for (int j = 0; j < Size; j++)
                {
                    if (j == col) continue;
                    result.data[r, c] = data[i, j];
                    c++;
                }
                r++;
            }

            return result;
        }

        public Matrix(int n)
        {
            Size = n;
            data = new double[n, n];
        }
        /// <summary>
        /// Обчислює визначник матриці методом розкладу за мінором.
        /// </summary>
        /// <returns>Значення визначника</returns>

        public double Determinant()
        {
            if (Size == 1)
                return data[0, 0];

            if (Size == 2)
                return data[0, 0] * data[1, 1] -
                       data[0, 1] * data[1, 0];

            double det = 0;

            for (int j = 0; j < Size; j++)
            {
                det += Math.Pow(-1, j)
                    * data[0, j]
                    * Minor(0, j).Determinant();
            }

            return det;
        }

        public static Matrix Add(Matrix A, Matrix B)
        {
            Matrix result = new Matrix(A.Size);

            for (int i = 0; i < A.Size; i++)
                for (int j = 0; j < A.Size; j++)
                    result.data[i, j] = A.data[i, j] + B.data[i, j];

            return result;
        }

        public static Matrix Multiply(Matrix A, Matrix B)
        {
            Matrix result = new Matrix(A.Size);

            for (int i = 0; i < A.Size; i++)
                for (int j = 0; j < A.Size; j++)
                    for (int k = 0; k < A.Size; k++)
                        result.data[i, j] += A.data[i, k] * B.data[k, j];

            return result;
        }

        public Matrix Transpose()
        {
            Matrix result = new Matrix(Size);

            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    result.data[j, i] = data[i, j];

            return result;
        }
    }
}
