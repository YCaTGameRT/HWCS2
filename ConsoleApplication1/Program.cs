using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS2 {
    class Program {
        static void Main(string[] args) {
            Console.Write("Введите массив через пробел\n>>: ");
            string[] elements = Console.ReadLine().Split();
            int[] a = new int[elements.Length];
            for (int i = 0; i < a.Length; i++) {
                a[i] = int.Parse(elements[i]);
            }

            Console.Write("\n№1\n");
            CompressArray(a);

            Console.Write("\n№2\n");
            ReorderArray(a);

            Console.Write("\n№3\n");
            CountOccurrences(a);
            
            Console.Write("\n№4");
            Console.Write("\nВведите количество строк и столбцов матрицы через пробел\n>>: ");
            string[] size = Console.ReadLine().Split();
            int M = int.Parse(size[0]);
            int N = int.Parse(size[1]);
            int[,] matrix = new int[M, N];

            for (int i = 0; i < M; i++) {
                Console.Write($"Введите элементы строки {i + 1} через пробел\n>>: ");
                string[] row = Console.ReadLine().Split();
                for (int j = 0; j < N; j++) {
                    matrix[i, j] = int.Parse(row[j]);
                }
            }

            Console.Write("Введите номера столбцов для обмена через пробел\n>>: ");
            string[] cols = Console.ReadLine().Split();
            SwapColumns(matrix, int.Parse(cols[0]), int.Parse(cols[1]));

            Console.ReadKey();
        }
        
        static void CompressArray(int[] arr)
        {
            int[] res = new int[arr.Length];
            int p = 0;
            foreach (int x in arr) {
                if (x != 0) {
                    res[p++] = x;
                }
            }

            for (int i = p; i < res.Length; i++) {
                res[i] = -1;
            }

            foreach (int x in res) {
                Console.Write(x + " ");
            }

            Console.Write("\n");
        }

        static void ReorderArray(int[] arr) {
            foreach (int x in arr) {
                if (x < 0) {
                    Console.Write(x + " ");
                }
            }

            foreach (int x in arr) {
                if (x >= 0) {
                    Console.Write(x + " ");
                }
            }

            Console.WriteLine();
        }

        static void CountOccurrences(int[] arr) {
            Console.Write("Введите число для поиска\n>>: ");
            int target = int.Parse(Console.ReadLine());
            int count = 0;
            foreach (int x in arr) {
                if (x == target) {
                    count++;
                }
            }

            Console.WriteLine("Найдено: " + count);
        }

        static void SwapColumns(int[,] m, int c1, int c2) {
            for (int i = 0; i < m.GetLength(0); i++) {
                int t = m[i, c1 - 1];
                m[i, c1 - 1] = m[i, c2 - 1];
                m[i, c2 - 1] = t;
            }

            for (int i = 0; i < m.GetLength(0); i++) {
                for (int j = 0; j < m.GetLength(1); j++) {
                    Console.Write(m[i, j] + "\t");
                }
                Console.Write("\n");
            }
        }
    }
}
