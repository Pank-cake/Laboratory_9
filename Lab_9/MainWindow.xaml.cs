using System;
using System.Windows;
using MyPoint = Lab_9.Point;

namespace Lab_9
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private MyPoint TryGetPoint(string xText, string yText, string pointName)
        {
            if (!double.TryParse(xText, out double x))
                throw new Exception($"Ошибка в {pointName}: координата X должна быть числом!");
            if (!double.TryParse(yText, out double y))
                throw new Exception($"Ошибка в {pointName}: координата Y должна быть числом!");

            return new MyPoint(x, y);
        }

        private void OnOriginDist(object sender, RoutedEventArgs e)
        {
            try
            {
                MyPoint p = TryGetPoint(TxtX1.Text, TxtY1.Text, "Точке А");
                TxtStatus.Text = $"Расстояние до начала координат: {p.CalculateDistance():F4}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода");
            }
        }

        private void OnInc(object sender, RoutedEventArgs e)
        {
            try
            {
                MyPoint p = TryGetPoint(TxtX1.Text, TxtY1.Text, "Точке А");
                p++;
                TxtX1.Text = p.ToString().Split('(', ';')[1];
                TxtStatus.Text = p.ToString().Replace("Точка", "А++ (увеличили х): Точка");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void OnDec(object sender, RoutedEventArgs e)
        {
            try
            {
                MyPoint p = TryGetPoint(TxtX1.Text, TxtY1.Text, "Точке А");
                p--;
                TxtX1.Text = p.ToString().Split('(', ';')[1];
                TxtStatus.Text = p.ToString().Replace("Точка", "А-- (уменьшили х): Точка");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void OnCast(object sender, RoutedEventArgs e)
        {
            try
            {
                MyPoint p = TryGetPoint(TxtX1.Text, TxtY1.Text, "Точке А");
                TxtStatus.Text = $"Явный (int)(целое х): {(int)p}\nНеявный (double)(координата y): {(double)p}";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void OnDistAB(object sender, RoutedEventArgs e)
        {
            try
            {
                MyPoint a = TryGetPoint(TxtX1.Text, TxtY1.Text, "Точке А");
                MyPoint b = TryGetPoint(TxtX2.Text, TxtY2.Text, "Точке B");
                TxtStatus.Text = $"Расстояние между А и В: {a + b:F4}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка вычисления расстояния");
            }
        }

        private void OnRightOp(object sender, RoutedEventArgs e)
        {
            try
            {
                MyPoint a = TryGetPoint(TxtX1.Text, TxtY1.Text, "Точке А");

                if (!int.TryParse(TxtNumber.Text, out int val))
                    throw new Exception("Введите целое число для операции!");

                MyPoint res = a + val;
                TxtStatus.Text = $"Правосторонняя (p1 + {val}): {res}";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void OnLeftOp(object sender, RoutedEventArgs e)
        {
            try
            {
                MyPoint a = TryGetPoint(TxtX1.Text, TxtY1.Text, "Точке А");

                if (!int.TryParse(TxtNumber.Text, out int val))
                    throw new Exception("Введите целое число для операции!");

                MyPoint res = val + a;
                TxtStatus.Text = $"Левосторонняя ({val} + p1): {res}";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}