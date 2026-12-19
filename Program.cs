// task 1
// int[] arr = { 3, 6, 9, 12, 15 };

// for (int i = 0; i < arr.Length; i++)
// {
//     Console.WriteLine(arr[i]);
// }

// task 2
// int[] arr = { 4, 8, 15, 16, 23, 42 };
// int sum = 0;

// for (int i = 0; i < arr.Length; i++)
// {
//     sum = sum + arr[i];
// }
// Console.WriteLine($"Sum = {sum}");

// task 3

// task 4
// int[] arr = { 4, 12, 7, 20, 3, 15 };
// int count = 0;

// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] > 10)
//     {
//         count++;
//     }
// }
// Console.WriteLine($"Count = {count}");

// task 5
// int[] arr = new int[5];

// for (int i = 0; i < 5; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// Console.WriteLine(arr[4]);
// Console.WriteLine(arr[3]);
// Console.WriteLine(arr[2]);
// Console.WriteLine(arr[1]);
// Console.WriteLine(arr[0]);

// task 6

// int[] arr = { 7, -3, 0, 12, -8, 0, 5 };
// int Positive = 0;
// int Negative = 0;
// int Zero = 0;

// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] > 0)
//     {
//         Positive++;
//     }
//     else if (arr[i] < 0)
//     {
//         Negative++;
//     }
//     else
//     {
//         Zero++;
//     }
// }
// Console.WriteLine($"Positive: {Positive}");
// Console.WriteLine($"Negative: {Negative}");
// Console.WriteLine($"Zero: {Zero}");

// task 7
// int[] arr = { 10, 20, 30, 40, 50 };
// int a = Convert.ToInt32(Console.ReadLine());

// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] == a)
//     {
//         Console.WriteLine("Found at index " + i);
//         break;
//     }
//     else if (i == arr.Length - 1)
//     {
//         Console.WriteLine("Not found");
//     }
// }

// task 8

// int[] arr = { 5, -2, 8, -7, 3, -1 };
// for (int i = 0; i < arr.Length; i++)
// {
//     if (arr[i] < 0)
//     {
//         arr[i] = 0;
//     }
// }
// for (int i = 0; i < arr.Length; i++)
// {
//     Console.Write(arr[i] + " ");
// }

// Qismi 2 For 
// task 1

// for (int i = 1; i <= 10; i++)
// {
//     Console.WriteLine(i);
// }

// task 2
// for (int i = 2; i <= 20; i += 2)
// {
//     Console.WriteLine(i);
// }

// task 3
// int n = Convert.ToInt32(Console.ReadLine());
// int sum = 0;

// for (int i = 1; i <= n; i++)
// {
//     sum = sum + i;
// }
// Console.WriteLine($"Sum = {sum}");

// task 4
// int n = Convert.ToInt32(Console.ReadLine());

// for (int i = 1; i <= 10; i++)
// {
//     Console.WriteLine(n + " * " + i + " = " + (n * i));
// }

// task 5

// task 6
// int n = Convert.ToInt32(Console.ReadLine());

// for (int i = 1; i <= n; i++)
// {
//     for (int j = 1; j <= i; j++)
//     {
//         Console.Write("*");
//     }
//     Console.WriteLine();
// }

// Qismi 3 While
// task 1
// int i = 1;

// while (i <= 5)
// {
//     Console.WriteLine(i);
//     i++;
// }

// task 2
// int i = 10;

// while (i >= 1)
// {
//     Console.WriteLine(i);
//     i--;
// }

// task 3
// int sum = 0;
// int n = Convert.ToInt32(Console.ReadLine());

// while (n != 0)
// {
//     sum = sum + n;
//     n = Convert.ToInt32(Console.ReadLine());
// }

// Console.WriteLine($"Sum = {sum}");

// task 4
// int n = Convert.ToInt32(Console.ReadLine());
// int count = 0;

// while (n != 0)
// {
//     n = n / 10;
//     count++;
// }
// Console.WriteLine(count);

// task 5