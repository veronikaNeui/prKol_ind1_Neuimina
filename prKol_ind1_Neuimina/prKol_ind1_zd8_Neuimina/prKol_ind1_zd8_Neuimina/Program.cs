using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace prKol_ind1_zd8_Neuimina
{
    internal class Program
    {
        private static bool errorOccurred;
        private static string errorMessage;
        static void Main(string[] args)
        {
            errorMessage = "";
            errorOccurred = false;

            if (!File.Exists("formula.txt"))
            {
                Console.WriteLine("Ошибка, файл не найден");
                return;
            }

            string formula = File.ReadAllText("formula.txt");

            if (string.IsNullOrEmpty(formula))
            {
                Console.WriteLine("Ошибка, файл пустой");
                return;
            }

            Console.WriteLine($"Формула: {formula}");

            int result = EvaluateFormula(formula);

            if (!errorOccurred)
            {
                Console.WriteLine($"Результат: {result}");
            }
            else
            {
                Console.WriteLine($"Ошибка при вычислении: {errorMessage}");
            }

        }
        static int EvaluateFormula(string formula)
        {
            Stack<int> values= new Stack<int>();
            Stack<char> operators= new Stack<char>();
            Stack<int> argsCount= new Stack<int>();

            for (int i=0;i<formula.Length;i++)
            {
                if (errorOccurred)
                {
                    return 0;
                }

                char c= formula[i];

                if (char.IsDigit(c))
                {
                    values.Push(c - '0');
                }
                else if (c=='M' || c=='m')
                {
                    operators.Push(c);
                    argsCount.Push(0);

                    // Проверяем, что следующий символ - '('
                    if (i + 1 < formula.Length && formula[i + 1] == '(')
                    {
                        i++; // пропускаем '(' при следующей итерации
                    }
                    else
                    {
                        errorOccurred = true;
                        errorMessage = $"После {c} ожидается '('";
                        return 0;
                    }

                }
                else if (c == '(')
                {
                    //Открывающую скобку просто пропускаем
                    continue;
                }
                else if (c==',')
                {
                    if (argsCount.Count>0)
                    {
                        int current=argsCount.Pop();
                        argsCount.Push(current+1);
                    }
                    else
                    {
                        errorOccurred = true;
                        errorMessage = "Неверная позиция запятой";
                        return 0;
                    }
                }
                else if (c==')')
                {
                    if (operators.Count == 0 || argsCount.Count == 0)
                    {
                        errorOccurred = true;
                        errorMessage = "Неверный формат формулы: несоответствие скобок";
                        return 0;
                    }

                    char op = operators.Pop();
                    int argCount = argsCount.Pop() + 1;

                    //Проверяем достаточно ли аргументов в стеке
                    if (values.Count < argCount)
                    {
                        errorOccurred = true;
                        errorMessage = $"Недостаточно аргументов для операции {op}";
                        return 0;
                    }

                    //Извлекаем аргументы
                    int[] arguments = new int[argCount];
                    for (int j = argCount - 1; j >= 0; j--)
                    {
                        arguments[j] = values.Pop();
                    }

                    int result = arguments[0];
                    if (op == 'M')
                    {
                        for (int j = 1; j < argCount; j++)
                        {
                            if (arguments[j] > result)
                                result = arguments[j];
                        }
                    }
                    else
                    {
                        for (int j = 1; j < argCount; j++)
                        {
                            if (arguments[j] < result)
                                result = arguments[j];
                        }
                    }

                    values.Push(result);

                }
                else if (!char.IsWhiteSpace(c))
                {
                    errorOccurred = true;
                    errorMessage = $"Неизвестный символ: {c}";
                    return 0;
                }
            }

            if (!errorOccurred && values.Count != 1)
            {
                errorOccurred = true;
                errorMessage = "Неверный формат формулы: лишние значения в стеке";
                return 0;
            }

            return errorOccurred ? 0 : values.Pop();

        }
    }
}
