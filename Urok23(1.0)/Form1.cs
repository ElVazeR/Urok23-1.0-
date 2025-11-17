using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace HomeworkAW2._0
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Все фильтры в одном месте
        private bool[] Filters(int num)
        {
            return new bool[]
            {
                num % 2 == 0 && num % 3 == 0,  // 1. Чётные и делятся на 3
                num % 2 != 0 && Math.Abs(num).ToString().StartsWith("3"), // 2. Нечётные и начинаются на 3
                num % 2 == 0 && num % 7 == 0,  // 3. Чётные и делятся на 7
                num % 2 != 0 && num < -1,      // 4. Нечётные и меньше -1
                num % 2 != 0 && num % 11 == 0  // 5. Нечётные и делятся на 11
            };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Получаем числа из текстового поля
                int[] numbers = textBox1.Text.Split(' ')
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(int.Parse)
                    .ToArray();

                // Применяем выбранный фильтр
                int filterIndex = comboBox1.SelectedIndex;
                var filteredNumbers = numbers.Where(n => Filters(n)[filterIndex]).ToArray();
                int sum = filteredNumbers.Sum();

                // Сохраняем результаты
                string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                File.WriteAllText(docs + "\\summ.txt", sum.ToString());
                File.WriteAllLines(docs + "\\numbers.txt", filteredNumbers.Select(x => x.ToString()));

                MessageBox.Show($"Готово! Сумма: {sum}\nНайдено чисел: {filteredNumbers.Length}");
            }
            catch
            {
                MessageBox.Show("Ошибка! Проверьте ввод чисел");
            }
        }
    }
}