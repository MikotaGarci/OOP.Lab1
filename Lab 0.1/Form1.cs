using System;
using System.Linq;
using System.Windows.Forms;

namespace Lab_0_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Тільки цифри, кома, мінус.
        private void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0') && (e.KeyChar <= '9')) return;

            if (e.KeyChar == '.') e.KeyChar = ',';

            if (e.KeyChar == ',')
            {
                System.Windows.Forms.TextBox txt = sender as System.Windows.Forms.TextBox;
                if (txt != null && txt.Text.IndexOf(',') != -1) e.Handled = true; 
                return;
            }

            if (e.KeyChar == '-')
            {
                System.Windows.Forms.TextBox txt = sender as System.Windows.Forms.TextBox;
                if (txt != null && (txt.Text.IndexOf('-') != -1 || txt.SelectionStart != 0)) e.Handled = true;
                return;
            }

            if (Char.IsControl(e.KeyChar)) return;

            e.Handled = true;
        }

        // ЗАВДАННЯ 1: Обчислення складної формули
        private void buttonCalc_Click(object sender, EventArgs e)
        {
            try
            {
                double x = Convert.ToDouble(textBox1.Text);
                double y = Convert.ToDouble(textBox2.Text);

                double tgX = Math.Tan(x);
                double ctgX = 1.0 / tgX;

                double result = Math.Pow(1 - tgX, ctgX) + Math.Cos(x - y);

                label3.Text = "Результат: " + result.ToString("F4");
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, заповніть усі поля правильними числами!", "Помилка введення");
                textBox1.Focus(); 
            }
        }

        // ЗАВДАННЯ 2: Знайти a^8 та a^10 за мінімум операцій
        private void buttonTask2_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(textBoxA.Text);

                // Знаходимо степені, використовуючи лише множення
                double a2 = a * a;       
                double a4 = a2 * a2;     
                double a8 = a4 * a4;    
                double a10 = a8 * a2;    

                labelResultTask2.Text = $"a^8 = {a8}\na^10 = {a10}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректне число a!", "Помилка введення");
            }
        }

        // ЗАВДАННЯ 3: Перевірка на взаємно протилежні числа
        private void buttonTask3_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(textBoxTask3_A.Text);
                double b = Convert.ToDouble(textBoxTask3_B.Text);
                double c = Convert.ToDouble(textBoxTask3_C.Text);

                bool result = (a == -b) || (a == -c) || (b == -c);

                labelResultTask3.Text = "Результат: " + result.ToString().ToLower();
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректні числа!", "Помилка введення");
            }
        }

        // ЗАВДАННЯ 4: Знайти номер відмінного числа серед рівних
        private void buttonTask4_Click(object sender, EventArgs e)
        {
            try
            {
                double a1 = Convert.ToDouble(textBoxTask4_1.Text);
                double a2 = Convert.ToDouble(textBoxTask4_2.Text);
                double a3 = Convert.ToDouble(textBoxTask4_3.Text);
                double a4 = Convert.ToDouble(textBoxTask4_4.Text);
                int n = 0;

                // Визначаємо, яке число відрізняється від трьох інших
                if (a1 == a2 && a1 == a3) n = 4;
                else if (a1 == a2 && a1 == a4) n = 3;
                else if (a1 == a3 && a1 == a4) n = 2;
                else if (a2 == a3 && a2 == a4) n = 1;
                else
                {
                    MessageBox.Show("Має бути 3 однакових числа і 1 відмінне!", "Помилка логіки");
                    return;
                }

                labelResultTask4.Text = "Номер відмінного числа (n): " + n.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Введіть коректні числа!", "Помилка формату");
            }
        }

        // ЗАВДАННЯ 5: За номером дня у році вивести число і місяць
        private void buttonTask5_Click(object sender, EventArgs e)
        {
            try
            {
                int dayOfYear = Convert.ToInt32(textBoxTask5.Text);

                // Перевіряємо, чи введений день знаходиться в межах одного року
                if (dayOfYear >= 1 && dayOfYear <= 365)
                {
                    DateTime date = new DateTime(2023, 1, 1).AddDays(dayOfYear - 1);
                    // Формат "d MMMM" виведе дату у вигляді 
                    labelResultTask5.Text = "Результат: " + date.ToString("d MMMM");
                }
                else
                {
                    labelResultTask5.Text = "Введіть число від 1 до 365!";
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Введіть ціле число!", "Помилка введення");
            }
        }

        // ЗАВДАННЯ 6: Робота з масивом (множення на квадрати)
        private void buttonTask6_Click(object sender, EventArgs e)
        {
            try
            {
                // Отримуємо рядок і розбиваємо його на окремі текстові значення 
                string input = textBoxArray.Text.Trim();
                string[] stringNumbers = input.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

                if (stringNumbers.Length == 0)
                {
                    labelResultTask6.Text = "Результат: Масив порожній.";
                    return;
                }

                // Створюємо масив дійсних чисел та заповнюємо його
                double[] arr = new double[stringNumbers.Length];
                for (int i = 0; i < stringNumbers.Length; i++)
                {
                    arr[i] = Convert.ToDouble(stringNumbers[i]);
                }

                // Знаходимо квадрати найменшого та найбільшого елементів масиву
                double minSq = Math.Pow(arr.Min(), 2);
                double maxSq = Math.Pow(arr.Max(), 2);

                // Змінюємо елементи масиву
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i] >= 0) arr[i] *= minSq; 
                    else arr[i] *= maxSq;             
                }

                labelResultTask6.Text = "Результат: " + string.Join(" ", arr);
            }
            catch (FormatException)
            {
                MessageBox.Show("Масив повинен містити числа через пробіл.", "Помилка формату");
            }
        } 

        // ЗАВДАННЯ 7: Видалити зірочки, а інші символи повторити двічі
        private void buttonTask7_Click(object sender, EventArgs e)
        {
            try
            {
                string inputText = textBoxText.Text;
                string result = "";

                foreach (char c in inputText)
                {
                    // Якщо символ не є зірочкою, додаємо його до результату два рази
                    if (c != '*')
                    {
                        result += c.ToString() + c.ToString();
                    }
                }

                // Перевірка на порожній рядок після обробки
                if (string.IsNullOrEmpty(result))
                {
                    labelResultTask7.Text = "Результат: Рядок порожній.";
                }
                else
                {
                    labelResultTask7.Text = "Результат: " + result;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Виникла помилка: " + ex.Message, "Помилка");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxTask4_1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}