/////////////////////    task 1 /////////////////////
// int Even(int n)
// {   
//     int cnt = 0;
//     for(int i = n; i > 0; i /= 10)
//     {
//         if((i % 10) % 2 == 0)
//         {
//           cnt++;
//         }
//     } return cnt;
// }
// int odd(int n)
// {
//     int cnt = 0;
//     for(int i = n; i > 0; i /= 10)
//     {
//         if((i % 10) % 2 != 0)
//         {
//             cnt++;
//         }
//     }return cnt;
// }
// int digit(int n)
// {
//     int cnt = 0;
//     for (int i = n; i > 0; i/=10)
//     {
//         cnt ++;
//     }
//     return cnt;
// }

// int sum(int n)
// {
//     int cnt = 0;
//     for(int i = n; i > 0; i /= 10)
//     {
//         cnt += i % 10;
//     }
//     return cnt;
// }

// int n = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("Even:" + Even(n));
// Console.WriteLine("odd:" + odd(n));
// Console.WriteLine("digit:" + digit(n));
// Console.WriteLine("Sum:" + sum(n));

//////////////////////// task 2   ////////////////////////
// int Add(int a, int b)
// {
//     return a + b;
// }
// int Subtract(int a, int b)
// {
//     return a - b;
// }

// int Multiply(int a, int b)
// {
//     return a * b;
// }

// int Division(int a, int b)
// {
//     return a / b;
// } 

// string[] input = Console.ReadLine().Split(' ');
// int a = Convert.ToInt32(input[0]);
// int b = Convert.ToInt32(input[1]);

// Console.WriteLine("Add:" + Add(a, b));
// Console.WriteLine("Subtract:" + Subtract(a, b));
// Console.WriteLine("Multiply:" + Multiply(a, b));
// Console.WriteLine("Division:" + Division(a, b));

///////////////////////////   task 3 ////////////////////////
// int MinDigit(int num)
// {
//     int minDigit = 9; 
//     for (int i = num; i > 0; i /= 10)
//     {
//         int k = i % 10;
//         if (k < minDigit)
//         {
//             minDigit = k;
//         }
//     }
//     return minDigit;
// }
// int MaxDigit(int num)
// {
//     int max = 0; 
//     for (int i = num; i > 0; i /= 10)
//     {
//         int k = i % 10;
//         if (k > max)
//         {
//             max = k;
//         }
//     }
//     return max;
// }

// int n = Convert.ToInt32(Console.ReadLine());
// int min = MinDigit(n);
// int max = MaxDigit(n);
// int sum = min + max;
// Console.WriteLine(min + " + " + max + " = " + sum);
///////////////////////////// Task 4 ///////////////////
// int Swap( int x,int y)
// {
//     int cnt = 1;
//     for (int i = 0; i < y; i++)
//     {
//         cnt *= x;
//     }
//     return cnt;
// }
// string[] s = Console.ReadLine().Split(' ');
// int x = Convert.ToInt32(s[0]);
// int y = Convert.ToInt32(s[1]);

// Swap( x, y);

// Console.WriteLine(Swap(x, y));

//////////////////////  task 5 /////////////////////////
// void swap(ref int a, ref int b)
// {
//     int temp = a;
//     a = b;
//     b = temp;
// }

// string[] s = Console.ReadLine().Split(' ');
// int x = Convert.ToInt32(s[0]);
// int y = Convert.ToInt32(s[1]);

// swap(ref x, ref y);
// Console.WriteLine($"x = {x}");
// Console.WriteLine($"y = {y}");

//////////////////////// Task 6 \\\\\\\\\\\\\\\\\\\\\
// int Divisors(int x)
// {
//     for (int i = 1; i <= x; i++)
//     {
//         if (x % i == 0)
//         {
//             Console.Write(i + " ");
//         }
//     }
//     return 0; 
// }

// int n = Convert.ToInt32(Console.ReadLine());
// Divisors(n);


///////////////////////// Task 7 ///////////////////
// nafahmidam

///////////////////////// Task 8 \\\\\\\\\\\\\\\\\\\\\
// int MinNumber(int a, int b, int c, int d)
// {
//     int min = a;

//     if (b < min)
//     {
//         min = b;
//     }
//     if (c < min)
//     {
//         min = c;
//     }
//     if (d < min)
//     {
//         min = d;
//     }
//     return min; 
// }

// string[] s = Console.ReadLine().Split(' ');
// int a = Convert.ToInt32(s[0]);
// int b = Convert.ToInt32(s[1]);
// int c = Convert.ToInt32(s[2]);
// int d = Convert.ToInt32(s[3]);

// Console.WriteLine(MinNumber(a, b, c, d));

/////////////////////// task 9 \\\\\\\\\\\\\\\\
// int Min(int val1, int val2)
// {
//     if (val1 < val2)
//     {
//         return val1;
//     }
//     else
//     {
//         return val2;
//     }
// }

// string[] s = Console.ReadLine().Split(' ');
// int val1 = Convert.ToInt32(s[0]);
// int val2 = Convert.ToInt32(s[1]);
// Console.WriteLine(Min(val1, val2));

/////////////////////////    Task 10 //////////////////////////
// int Max(int val1, int val2)
// {
//     if (val1 > val2)
//     {
//         return val1;
//     }
//     else
//     {
//         return val2;
//     }
// }

// string[] s = Console.ReadLine().Split(' ');
// int val1 = Convert.ToInt32(s[0]);
// int val2 = Convert.ToInt32(s[1]);
// Console.WriteLine(Max(val1, val2));

