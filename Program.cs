

using Microsoft.VisualBasic;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

class Program
{
    static void Main()
    {
        //Задание № 1
        Console.WriteLine("\tЗадание № 1");
        //int[] A = new int[5];
        //int row = 3;
        //int cols = 4;
        //double[,] B = new double[row,cols];
        //Random random = new Random();
        //for (int i = 0; i < 5; i++)
        //{
        //    Console.Write("Введите элемент массива № " + (i+1) + ": ");
        //    if (int.TryParse(Console.ReadLine(), out int number))
        //    {
        //        A[i] = number;
        //    }
        //    else
        //    {
        //        Console.WriteLine("Ошибка ввода данных");       
        //    }
        //}

        //for (int i = 0;i < row;i++)
        //{
        //    for (int j = 0; j < cols; j++)
        //    {
        //        B[i, j] = Math.Round(random.NextDouble(), 2);               // от 0.0 до 1.0
        //    }
        //}
        //Console.WriteLine();
        //Console.WriteLine("Массив А");
        //foreach (int a in A)
        //{
        //    Console.Write(a + "\t");
        //}
        //Console.WriteLine("\n");
        //Console.WriteLine("Массив В");
        //for (int i = 0;i<row ; i++)
        //{
        //    for(int j = 0;j < cols ; j++)
        //    {
        //        Console.Write(B[i,j] + "\t");
        //    }
        //    Console.WriteLine();
        //}
        //Console.WriteLine();
        //double maxB=B[0,0];
        //double minB=B[0,0];
        //double sumB=0;
        //double compositionB = 1;
        //for (int i = 0; i < row; i++)
        //{
        //    for (int j = 0; j < cols; j++)
        //    {
        //        if (B[i, j] > maxB)
        //        {
        //            maxB = B[i, j];
        //        }

        //        if (B[i, j] < minB)
        //        {
        //            minB = B[i, j];
        //        }

        //        sumB += B[i, j];

        //        compositionB *= B[i, j];
        //    }
        //}

        //long compositionA = 1;
        //for (int i = 0; i<5; i++)
        //{
        //    compositionA *=A[i];
        //}

        //Console.WriteLine("Максимальное значение в массиве А: " + A.Max());
        //Console.WriteLine("Максимальное значение в массиве B: " + maxB);
        //Console.WriteLine("Максимальный общий элемент двух массивов: " + Math.Max(A.Max(), maxB));
        //Console.WriteLine("Минимальное значение в массиве А: " + A.Min());
        //Console.WriteLine("Минимальное значение в массиве B: " + minB);
        //Console.WriteLine("Минимальный общий элемент двух массивов: " + Math.Min(A.Max(), maxB));
        //Console.WriteLine("Общая сумма всех элементов двух массивов: " + (A.Sum() + Math.Round(sumB,2)));
        //Console.WriteLine("Общее произведение всех элементов двух массивов: " + (compositionA * Math.Round(compositionB, 4)));
        //var even = A.Where(x => x % 2 == 0);
        //if (even.Any())
        //{   
        //    Console.WriteLine("Сумма четных элементов массива А: " + even.Aggregate(0, (a, b) => a + b));
        //}
        //else
        //{
        //    Console.WriteLine("В массиве нет четных чисел");
        //}

        //double sumOddCols = 0;
        //for (int i = 0; i < row; i++)
        //{
        //    for (int j = 0; j < cols; j++)
        //    {
        //        sumOddCols += B[i, j];
        //        j++;
        //    }
        //}
        //Console.WriteLine("Сумма нечетных столбцов массива В: " + Math.Round(sumOddCols,2));


        //Задание № 2
        Console.WriteLine("\tЗадание № 2");
        //int row = 5;
        //int cols = 5;
        //int[,] Arr = new int[row, cols];
        //Random random = new Random();
        //for (int i = 0; i < row; i++)
        //{
        //    for (int j = 0; j < cols; j++)
        //    {
        //        Arr[i, j] = random.Next(-100,101);               
        //    }
        //}
        //int maxArr = Arr[0, 0];
        //int minArr=Arr[0,0];
        //int resultSum = 0;
        //for (int i = 0; i < row; i++)
        //{
        //    for (int j = 0; j < cols; j++)
        //    {
        //        if (Arr[i, j] > maxArr)
        //        {
        //            maxArr = Arr[i, j];
        //        }

        //        if (Arr[i, j] < minArr)
        //        {
        //            minArr = Arr[i, j];
        //        }        
        //    }
        //}
        //for (int i = 0; i < row; i++)
        //{
        //    for (int j = 0; j < cols; j++)
        //    {
        //        if (Arr[i, j] != maxArr || Arr[i, j] != minArr)
        //        {
        //           resultSum += Arr[i, j];
        //        }       
        //    }
        //}
        //Console.WriteLine("Заданный массив:");
        //for (int i = 0; i < row; i++)
        //{
        //    for (int j = 0; j < cols; j++)
        //    {
        //        Console.Write(Arr[i, j] + "\t");
        //    }
        //    Console.WriteLine();
        //}
        //Console.WriteLine("Минимальным элемент массива: " + minArr);
        //Console.WriteLine("Максимальным элементами массива: " + maxArr);
        //Console.WriteLine("Cумма элементов массива, расположенных между минимальным и максимальным элементами: " + resultSum);

        //Задание № 3
        Console.WriteLine("\tЗадание № 3");
        //Console.Write("Введите строку для шифрования: ");
        //string str = Console.ReadLine();       
        //Console.Write("Введите ключ шифрования (сдвиг): ");
        //if (int.TryParse(Console.ReadLine(), out int key))
        //{
        //    string encrypted = Caesar(str, key);
        //    string decrypted = Caesar(encrypted, -key);
        //    Console.WriteLine($"Зашифрованная строка: {encrypted}");
        //    Console.WriteLine($"Расшифрованная строка: {decrypted}");
        //}
        //else
        //{
        //    Console.WriteLine("Ошибка");
        //}


        //string Caesar(string str, int key)
        //{
        //    char[] result = new char[str.Length];
        //    for (int i = 0; i < str.Length; i++)
        //    {
        //        if (char.IsLetter(str[i]))
        //        {
        //            if ((str[i] >= 97 && str[i] <= 122) || (str[i] >= 65 && str[i] <= 90))
        //            {
        //                int code = str[i];
        //                code = str[i] + key;
        //                if (char.IsLower(str[i]))
        //                {
        //                    if (code < 97)
        //                    {
        //                        code = 122 - 96 % code;
        //                    }
        //                    if (code > 122)
        //                    {
        //                        code = code % 122 + 96;
        //                    }
        //                }
        //                if (char.IsUpper(str[i]))
        //                {
        //                    if (code < 65)
        //                    {
        //                        code = 90 - 64 % code;
        //                    }
        //                    if (code > 90)
        //                    {
        //                        code = code % 90 + 64;
        //                    }
        //                }
        //                result[i] = (char)code;
        //            }
        //        }
        //        else
        //        {
        //            result[i] = str[i];
        //        }               
        //    }
        //    return new string(result);
        //}


        //Задание № 4
        Console.WriteLine("\tЗадание № 4");
        //Random random = new Random(); 
        //Console.Write("Введите размер матрицы, количество строк: ");
        //if (int.TryParse(Console.ReadLine(), out int row))
        //{
        //    Console.Write("Введите размер матрицы, количество столбцов: ");
        //    if (int.TryParse(Console.ReadLine(), out int cols))
        //    {
        //        Console.WriteLine("Матрицы заполнятся автоматически произвольными числами от -10 до 10.");
        //        int[,] Arr1 = new int[row, cols];
        //        int[,] Arr2 = new int[row, cols];
        //        for (int i = 0; i < row; i++)
        //        {
        //            for (int j = 0; j < cols; j++)
        //            {
        //                Arr1[i, j] = random.Next(-10, 11);
        //                Arr2[i, j] = random.Next(-10, 11);
        //            }
        //        }
        //        Console.WriteLine();
        //        Console.WriteLine("Заданная матрица-1:");
        //        PrintArr(Arr1, row, cols);                          
        //        Console.WriteLine();
        //        Console.WriteLine("Заданная матрица-2:");
        //        PrintArr(Arr2, row, cols);
        //        Console.WriteLine("Введите число для умножения матрицы 1:");
        //        if (int.TryParse(Console.ReadLine(), out int num))
        //        {
        //            int[,] ArrCompositionNum = new int[row, cols];
        //            for (int i = 0; i < row; i++)
        //            {
        //                for (int j = 0; j < cols; j++)
        //                {
        //                   ArrCompositionNum[i,j] = Arr1[i, j] * num;
        //                }                        
        //            }
        //            Console.WriteLine($"Матрица-1 после умножения на число {num}: ");
        //            PrintArr(ArrCompositionNum, row, cols);
        //        }
        //        else
        //        {
        //            Console.WriteLine("Ошибка");
        //        }
        //        Console.WriteLine($"Сложение матрицы-1 и матрицы-2: ");
        //        int[,] ArrSum = new int[row, cols];
        //        for (int i = 0; i < row; i++)
        //        {
        //            for (int j = 0; j < cols; j++)
        //            {
        //                ArrSum[i, j] = Arr1[i, j] + Arr2[i, j];
        //            }
        //        }
        //        PrintArr(ArrSum, row, cols);                               
        //        if (row == cols)
        //        {
        //            int[,] ArrComposition = new int[row, cols];                    
        //            for (int i = 0; i < row; i++)
        //            {                        
        //                for (int j = 0; j < cols; j++)
        //                {
        //                    int sum = 0;
        //                    for (int k=0; k<cols; k++)
        //                    {
        //                        sum += Arr1[i, k] * Arr2[k, j];
        //                    }
        //                    ArrComposition[i, j] = sum;
        //                }                       
        //            }
        //            Console.WriteLine("Произведение матрицы-1 и матрицы-2: ");
        //            PrintArr(ArrComposition, row, cols);
        //        }
        //        else
        //        {
        //            Console.WriteLine("Ошибка! Матрицу-1 можно умножить на матрицу-2 только в том случае, если число столбцов матрицы-1 равняется числу строк матрицы-2");
        //        }
        //    }
        //    else
        //    {
        //        Console.WriteLine("Ошибка");
        //    }
        //}
        //else
        //{
        //    Console.WriteLine("Ошибка");
        //}


        //void PrintArr (int[,] arr, int row, int cols)
        //{
        //    for (int i = 0; i < row; i++)
        //    {
        //        for (int j = 0; j < cols; j++)
        //        {
        //            Console.Write(arr[i, j] + "\t");
        //        }
        //        Console.WriteLine();
        //    }
        //}

        //Задание № 5
        Console.WriteLine("\tЗадание № 5");
        //Console.Write("Введите арифметическое выражение (поддержавает только + и -): ");
        //string input = Console.ReadLine();
        //if (!(string.IsNullOrWhiteSpace(input)))
        //{
        //    input = input.Replace(" ", "");
        //    List<int> numbers = new List<int>();
        //    List<char> operators = new List<char>();
        //    string tmpNumber = "";
        //    for (int i = 0; i < input.Length; i++)
        //    {
        //        char c = input[i];

        //        if (char.IsDigit(c) || c == '.' || (c == '-' && (i == 0 || input[i - 1] == '+' || input[i - 1] == '-')))
        //        {
        //            tmpNumber += c;
        //        }
        //        else if (c == '+' || c == '-')
        //        {
        //            if (!string.IsNullOrEmpty(tmpNumber))
        //            {
        //                if (int.TryParse(tmpNumber, out int number))
        //                {
        //                    numbers.Add(number);
        //                    tmpNumber = "";
        //                }
        //                else
        //                {
        //                    Console.WriteLine($"Некорректное число: {tmpNumber}");
        //                    return;
        //                }
        //            }
        //            operators.Add(c);
        //        }
        //        else
        //        {
        //            Console.WriteLine($"Недопустимый символ: {c}");
        //            return;
        //        }
        //    }
        //    if (!string.IsNullOrEmpty(tmpNumber))
        //    {
        //        if (int.TryParse(tmpNumber, out int number))
        //        {
        //            numbers.Add(number);
        //        }
        //        else
        //        {
        //            Console.WriteLine($"Некорректное число: {tmpNumber}");
        //            return ;
        //        }
        //    }
        //    if (numbers.Count == 0)
        //    {
        //        Console.WriteLine("Выражение не содержит чисел");
        //        return;
        //    }
        //    if (numbers.Count != operators.Count + 1)
        //    {
        //        Console.WriteLine("Некорректное выражение: количество операторов не соответствует количеству чисел");
        //        return;
        //    }
        //    int result = numbers[0];
        //    for (int i = 0; i < operators.Count; i++)
        //    {
        //        char op = operators[i];
        //        int nextNumber = numbers[i + 1];
        //        switch (op)
        //        {
        //            case '+':
        //                result += nextNumber;
        //                break;
        //            case '-':
        //                result -= nextNumber;
        //                break;
        //        }
        //    }
        //    Console.WriteLine($"Результат: {result}");
        //}
        //else
        //{
        //    Console.WriteLine("Выражение не может быть пустым");
        //}       



        //Задание № 6
        Console.WriteLine("\tЗадание № 6");
        //Console.WriteLine("Введите текст:");
        //string input = Console.ReadLine();        
        //if (!(string.IsNullOrWhiteSpace(input)))
        //{            
        //    string[] offers = Regex.Split(input, @"(?<=[.!?])");            // разделение введенной строки на массив строк по разделителю . или ! или ? с сохранением раздлителя                      
        //    for (int i = 0; i < offers.Length; i++)                 // убираем пробелы в начале и в конце каждой строки массива
        //    {
        //        offers[i] = offers[i].Trim();
        //    }
        //    for (int i = 0; i < offers.Length; i++)         // делает заглавный первый символ каждой строки массива
        //    {
        //        if (!(string.IsNullOrWhiteSpace(offers[i])))
        //        { 
        //            offers[i] = char.ToUpper(offers[i][0]) + offers[i].Substring(1);
        //        }
        //    }
        //    string result = string.Join(" ", offers);       // собираем строку из массива строк в одну с разделителем между ними " "
        //    Console.WriteLine(result);           
        //}
        //else
        //{
        //    Console.WriteLine("Строка не может быть пустой");
        //}

        //Задание № 7
        Console.WriteLine("\tЗадание № 7");
        //Console.WriteLine("Введите текст:");
        //string input = Console.ReadLine();
        //if (!(string.IsNullOrWhiteSpace(input)))
        //{
        //    Console.WriteLine("Введите недопустимое слово:");
        //    string unacceptableWord = Console.ReadLine();
        //    if (!(string.IsNullOrWhiteSpace(unacceptableWord)))
        //    {                
        //        int count = 0;
        //        string result = Regex.Replace(input, @"\b" + Regex.Escape(unacceptableWord) + @"\b", match => { count++; return "***"; }, RegexOptions.IgnoreCase);                
        //        Console.WriteLine($"Результат: {result}");
        //        Console.WriteLine($"Статистика замен слова {unacceptableWord} : {count}");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Слово не может быть пустом");
        //    }
        //}
        //else
        //{
        //    Console.WriteLine("Строка не может быть пустой");
        //}
    }
}