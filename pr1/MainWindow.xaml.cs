using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Libra11;
using Пример_таблицы_WPF;

namespace pr1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// 
    /// </summary>
    // Добавлен комментарий
    // Git
    
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        int[] mas;
        private void Button_Click( object sender, RoutedEventArgs e)
        {
            var send = sender as Button;
            int.TryParse(razmer.Text, out int razm);
            int.TryParse(diapazon.Text, out int diap);
            
               
           
            switch (send.Name)
            {
                case "init":
                    Massiv.InitMas(out mas, razm, diap);
                    dg.ItemsSource = VisualArray.ToDataTable(mas).DefaultView;
                    count.IsEnabled = true;

                    break;
                case "clear":
                    dg.ItemsSource = null;
                    Massiv.Clear(mas);
                    razmer.Clear();
                    diapazon.Clear();
                    count.IsEnabled = false;
                    
                    break;
                case "count":
                       
                    int diff = mas[0];
                    Massiv.Diff(mas, out diff);
                    MessageBox.Show($"Разница значений массива равна {diff}", "Ответ");
                    break;

            }
        }

        private void Menu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var send = sender as MenuItem;
                switch (send.Name)
                {
                    case "save":
                        Massiv.Save(mas);
                        break;
                    case "open":
                        try { Massiv.Open(ref mas);}
                        catch
                        {
                            MessageBox.Show("Битый массив");
                        }
                        

                        dg.ItemsSource = VisualArray.ToDataTable(mas).DefaultView;
                        break;
                    case "info":
                        MessageBox.Show("Храпова Александра Сергеевна. \r\nПрактическая работа №1. \r\nВариант 11. Ввести n целых чисел(>0 или <0). Найти разницу чисел. \r\nРезультат вывести на экран.");
                        break;
                    case "exit":
                        if (MessageBox.Show("Ты уверен, что хочешь выйти?",
                                "Предательство",
                                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                        {
                            this.Close();
                        }
                        break;

                }
            }
            catch
            {
                MessageBox.Show("Битый массив");
            }
        }

        private void PreviewKeyDown_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key >= Key.D0 && e.Key <= Key.D9 || e.Key==Key.Back)
            {
                e.Handled = false;
            }
            //else if((e.Key==Key.LeftShift || e.Key == Key.RightShift) && e.Key==Key.C || (e.Key == Key.LeftShift || e.Key == Key.RightShift) && e.Key == Key.V)
            //{
            //    e.Handled = true;
            //}
            else
            {
                e.Handled = true;
            }
            

        }

       
    }
}
