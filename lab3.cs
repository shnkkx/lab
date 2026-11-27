using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace HelloWorld
{
	class Program
	{
		static void Main(string[] args)
		{
			while (true)
			{
				bool startGame = false;
				while (!startGame)
				{
					Console.Write("Меню выбора:\n1.Отгадай ответ\n2.Об авторе\n3.Сортировка\n4.Выход\nСделайте свой выбор:");
					int choise = ValidateInt();
					switch (choise)
					{
						case 1:
							GuessGame();
							break;
						case 2:
							Information();
							break;
						case 3:
							MassiveSort();
							break;
						case 4:
							if (ExitMenu())
							{
								return;
							}
							break;
						default:
							Console.WriteLine("Ошибка диапазона");
							break;
					}
				}
			}

		}

		static void GuessGame()
		{
			Console.WriteLine("Вам необходимо задать числа a и b.");
			Console.Write("Введи число a: ");
			double a = ValidateDouble();
			while (!(Math.Cos(a * 2) >= 0))
			{
				Console.WriteLine("Ошибка диапазона");
				a = ValidateDouble();
			}
			Console.Write("Введи число b: ");
			double b = ValidateDouble();
			while (!(b > 0))
			{
				Console.WriteLine("Ошибка диапазона");
				b = ValidateDouble();
			}

			double correct = Formul(a, b);
			Console.WriteLine(correct);
			correct = Math.Round(correct, 2);
			GuessCheck(correct);

		}
		static void Information()
		{
			Console.WriteLine("Докучаев Андрей Александрович 6105-090301D");
		}
		static bool ExitMenu()
		{
			Console.WriteLine("Вы точно хотите выйти?(д/н)");
			string? choiseExit = Console.ReadLine();
			while (true)
			{
				if (choiseExit == "д")
				{
					return true;
				}
				else if (choiseExit == "н")
				{
					return false;
				}
				else
				{
					Console.Write("Неверный ввод. Повторите:");
					choiseExit = Console.ReadLine();
				}
			}
		}
		static int ValidateInt()
		{
			int intReturn;
			while (!int.TryParse(Console.ReadLine(), out intReturn))
			{
				Console.WriteLine("Ошибка ввода");
			}
			return intReturn;
		}
		static double ValidateDouble()
		{
			double doubleReturn;
			while (!double.TryParse(Console.ReadLine(), out doubleReturn))
			{
				Console.WriteLine("Ошибка ввода");
			}
			return doubleReturn;
		}
		static double Formul(double a, double b)
		{
			return Math.Pow(Math.Sin((Math.Log(b, 5)) / Math.Sqrt(Math.Cos(2 * a))), 2);
		}
		static void GuessCheck(double correct)
		{
			int count = 1;
			Console.WriteLine("Попробуй угадать число с точностью до сотых. У тебя будет 3 попытки");
			while (count <= 3)
			{
				Console.Write("Введи число: ");
				double chislo = ValidateDouble();
				if (chislo == correct)
				{
					Console.WriteLine("Вы угадали число!");
					count = 4;
				}
				else
				{
					Console.WriteLine($"К сожалению, вы не угадали. У вас осталось {3 - count} попытка(ки)");
					count++;
					if (count == 4)
					{
						Console.WriteLine($"Вы проиграли!!!\nЗагаданное число было равно: {correct}");
					}
				}
			}
		}
		static int LenghtMassive()
		{
			Console.Write("Введите длину массива:");
			int lenght = ValidateInt();
			while (lenght < 1)
			{
				Console.WriteLine("Ошибка диапазона");
				lenght = ValidateInt();
			}
			return lenght;

		}
		static int[] MassiveCreate(int lenght)
		{
			int[] massive = new int[lenght];
			for (int i = 0; i < lenght; i++)
			{
				massive[i] = Random.Shared.Next(0, 13);
			}
			return massive;
		}
		static int[] MassiveCopy(int[] massive)
		{
			return (int[])massive.Clone();
		}
		static void MassiveWrite(int[] massive, int[] massiveGnome)
		{
			if (massive.Length > 10)
			{
				Console.WriteLine("Массив не может быть, выведен на экран, так как длина массива больше 10");
			}
			else
			{
				Console.WriteLine($"Исходный массив: {string.Join(", ", massive)}");
				Console.WriteLine($"Массив после сортировки: {string.Join(", ", massiveGnome)}");
			}
		}
		static int[] GnomeSort(int[] massive)
		{
			int cursor = 0;
			int lenght = massive.Length;
			int cache;
			while (cursor < lenght)
			{
				if (cursor == 0 || massive[cursor] >= massive[cursor - 1])
				{
					cursor += 1;
				}
				else
				{
					cache = massive[cursor - 1];
					massive[cursor - 1] = massive[cursor];
					massive[cursor] = cache;
					cursor--;
				}
			}
			return massive;
		}
		static int[] InsertionSort(int[] massive)
		{
			int cursorRight = 1;
			int cursorLeft;
			int lenght = massive.Length;
			int cache;

			while (cursorRight < lenght)
			{
				cursorLeft = cursorRight;

				while (cursorLeft > 0 && massive[cursorLeft] > massive[cursorLeft - 1])
				{
					cache = massive[cursorLeft - 1];
					massive[cursorLeft - 1] = massive[cursorLeft];
					massive[cursorLeft] = cache;
					cursorLeft--;
				}
				cursorRight++;
			}
			return massive;
		}
		static void MassiveSort()
		{
			int[] massive = MassiveCreate(LenghtMassive());
			int[] massiveGnome = MassiveCopy(massive);
			int[] massiveInsertion = MassiveCopy(massive);

			Stopwatch timer = new Stopwatch();
			timer.Start();
			massiveGnome = GnomeSort(massiveGnome);
			timer.Stop();
			double gnomeTime = timer.Elapsed.TotalMicroseconds;

			timer.Reset();

			timer.Start();
			massiveInsertion = InsertionSort(massiveInsertion);
			timer.Stop();
			double insertionTime = timer.Elapsed.TotalMicroseconds;

			Console.WriteLine($"Гномья сортировка: {gnomeTime:F2} мкс\nСортировка вставками: {insertionTime:F2} мкс");
			MassiveWrite(massive, massiveGnome);


		}
	}
}