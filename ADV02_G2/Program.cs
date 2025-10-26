using System.Collections;

namespace ADV02_G2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* #region Q1
             int[] arr = { 5, 3, 8, 4, 2 };

             Console.WriteLine("Before sorting:");
             PrintArray(arr);

             OptimizedBubbleSort(arr);

             Console.WriteLine("After sorting:");
             PrintArray(arr);
         }

         static void OptimizedBubbleSort(int[] arr)
         {
             int n = arr.Length;

             for (int i = 0; i < n - 1; i++)
             {
                 bool swapped = false;

                 for (int j = 0; j < n - i - 1; j++)
                 {
                     if (arr[j] > arr[j + 1])
                     {
                         int temp = arr[j];
                         arr[j] = arr[j + 1];
                         arr[j + 1] = temp;
                         swapped = true;
                     }
                 }

                 if (!swapped)
                     break;
             }
         }

         static void PrintArray(int[] arr)
         {
             foreach (int num in arr)
                 Console.Write(num + " ");
             Console.WriteLine();
             #endregion*/
            /* #region Q2
             ArrayList list = new ArrayList() { 1, 2, 3, 4, 5 };

             Console.WriteLine("Before reverse:");
             foreach (var item in list)
                 Console.Write(item + " ");


             for (int i = 0, j = list.Count - 1; i < j; i++, j--)
             {
                 var temp = list[i];
                 list[i] = list[j];
                 list[j] = temp;
             }

             Console.WriteLine("\nAfter reverse:");
             foreach (var item in list)
                 Console.Write(item + " ");
             #endregion*/
            /* #region Q3
             int[] arr = { 11, 5, 3 };  // الأرقام
             int[] queries = { 1, 5, 13 }; // القيم اللي هنسأل عنها

             foreach (int x in queries)
             {
                 int count = 0;

                 // نحسب كام رقم أكبر من X
                 foreach (int num in arr)
                 {
                     if (num > x)
                         count++;
                 }

                 Console.WriteLine(count);
             }
             #endregion*/

            /* #region Q4
             int[] arr = { 1, 3, 2, 3, 1 };  // المصفوفة
             bool isPalindrome = true;

             for (int i = 0, j = arr.Length - 1; i < j; i++, j--)
             {
                 if (arr[i] != arr[j])
                 {
                     isPalindrome = false;
                     break;
                 }
             }

             if (isPalindrome)
                 Console.WriteLine("YES");
             else
                 Console.WriteLine("NO");
             #endregion*/

            /*  #region Q5
              Queue<int> q = new Queue<int>(new int[] { 1, 2, 3, 4 });
              Stack<int> s = new Stack<int>(q);

              q.Clear();
              foreach (var item in s)
                  q.Enqueue(item);

              foreach (var x in q)
                  Console.Write(x + " ");
              #endregion*/
            /*#region Q7
            int[] arr = { 1, 2, 3, 2, 4, 1, 5 };
            int[] unique = arr.Distinct().ToArray();

            Console.WriteLine("Array without duplicates:");
            foreach (var x in unique)
                Console.Write(x + " ");
            #endregion*/

            /* #region Q8
             ArrayList list = new ArrayList() { 1, 2, 3, 4, 5, 6 };

             for (int i = list.Count - 1; i >= 0; i--)
                 if ((int)list[i] % 2 != 0)
                     list.RemoveAt(i);

             Console.WriteLine("After removing odd numbers:");
             foreach (var x in list)
                 Console.Write(x + " ");
             #endregion*/

            #region Q9
            Queue q = new Queue();  
            q.Enqueue(1);
            q.Enqueue("Apple");
            q.Enqueue(5.28);

            Console.WriteLine("Queue elements:");
            foreach (var item in q)
                Console.WriteLine(item);
            #endregion
            #region Q10
            var s = new Stack<int>(new[] { 10, 20, 30, 40, 50 });
            Console.Write("Enter target: ");
            int t = int.Parse(Console.ReadLine());
            int c = 0; bool f = false;

            foreach (int x in s)
            {
                c++;
                if (x == t) { f = true; break; }
            }

            Console.WriteLine(f ? $"Target was found successfully and the count = {c}" : "Target was not found");
            #endregion
            #region Q11
            int[] arr1 = { 1, 2, 3, 4, 4 };
            int[] arr2 = { 10, 4, 4 };

            List<int> result = new List<int>();
            List<int> temp = new List<int>(arr2);

            foreach (int x in arr1)
            {
                if (temp.Contains(x))
                {
                    result.Add(x);
                    temp.Remove(x); // عشان ما يتحسبش مرتين
                }
            }

            Console.WriteLine("[" + string.Join(", ", result) + "]");
            #endregion

        }
    }
}
