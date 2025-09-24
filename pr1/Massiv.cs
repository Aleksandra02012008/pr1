using Microsoft.Win32;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using Пример_таблицы_WPF;

namespace Libra11
{

    public class Massiv
    {
        int[] mas;
        /// <summary>
        /// Заполнение массива случайными значениями
        /// </summary>
        /// <param name="mas">Массив</param>
        /// <param name="razmer">Количество ячеек</param>
        /// <param name="rand">Диапазон случайных значений (-rand)-(rand)</param>
        public static void InitMas(out int[] mas, int razmer, int rand)
        {
            Random Rnd; Rnd = new Random();
            mas = new int[razmer];
            
            if ( rand<=0 || razmer<=0)
            {
                MessageBox.Show("Не заданы параметры.", "Error");  
            }
            
            else
            {
               
                for (int i = 0; i < mas.Length; i++)

                {
                    mas[i] = Rnd.Next(-rand, rand);
                    while (mas[i] == 0)
                    {
                        mas[i] = Rnd.Next(-rand, rand);
                    }
                }
            }


        }
        /// <summary>
        /// Сохранение массива в тектсовый файл
        /// </summary>
        /// <param name="mas">Массив</param>
        public static void Save(int[] mas)
        {
            SaveFileDialog svf = new SaveFileDialog();
            svf.DefaultExt = "*.txt";
            svf.Filter = "Все файлы (*.*) | *.* | Текстовые файлы | *.txt";
            svf.FilterIndex = 2;
            svf.Title = "Сохранение таблицы";
           
                if (svf.ShowDialog() == true)
            {
                StreamWriter file = new StreamWriter(svf.FileName);
                file.WriteLine(mas.Length);
                if (mas.Length == 0)
                {
                    MessageBox.Show("Массива не существует", "Error");
                    file.Close();
                }
                else
                {
                    for (int i = 0; i < mas.Length; i++)
                    {
                        file.WriteLine(mas[i]);
                    }
                    file.Close();
                }
            }
            
          
        }
        /// <summary>
        /// Открытие файла с массивом
        /// </summary>
        /// <param name="mas">Массив</param>
        public static void Open(ref int[] mas)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.DefaultExt = "*.txt";
            ofd.Filter = "Все файлы (*.*) | *.* | Текстовые файлы | *.txt";
            ofd.FilterIndex = 2;
            ofd.Title = "Открытие таблицы";

            if (ofd.ShowDialog() == true)
            {
                    StreamReader file = new StreamReader(ofd.FileName);
                    int length = Convert.ToInt32(file.ReadLine());
                    mas = new int[length];
                    for (int i = 0; i < mas.Length; i++)
                    {
                        mas[i] = Convert.ToInt32(file.ReadLine());
                    }
                    file.Close();   
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mas">Массив</param>
        /// <param name="dif">Разность элементов массива</param>
        /// <returns>Возвращаемое значение - разность элементов массива</returns>
        public static int Diff(int[] mas, out int dif)
        {
            
            dif = mas[0];
            for (int i = 1; i < mas.Length; i++)
            { 
                dif -= mas[i];
            }
            return dif;
        }
        public static void Clear(int[]mas)
            {
            mas = null;
            }
            
            
    }
}
