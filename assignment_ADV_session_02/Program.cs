using System.Collections;

namespace assignment_ADV_session_02
{
    internal class Program
    {
        #region fun Q-10
        public static void Search(Queue<int> ints, int target)

        {
            int count = 0;
            foreach (int i in ints)
            {
                if (i == target)
                {
                    Console.WriteLine($"Target was found successfully and the count={count + 1}");
                    break;
                }
                else { Console.WriteLine("Target was not found"); }


                count++;
            }

        } 
        #endregion
        #region  funQ-1
        public static void Bubblesort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int temp;

                for (int j = 0; j < arr.Length - i - 1; j++)
                {

                    if (arr[j] > arr[j + 1])
                    {
                        temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;

                    }

                }


            }


        } 
        #endregion
        static void Main(string[] args)
        {
            #region Q-1
            //int [] arr = { 1, 6,20,11,99, 10, 11, 12, 13, 14, 15 };
            //Bubblesort(arr);
            //foreach (int i in arr) { Console.WriteLine(i); }


            #endregion

            #region Q-2
            //ArrayList array = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            //Console.WriteLine($"count {array.Count} Capacity {array.Capacity}");
            //foreach (int i in array) { Console.Write($"   {i}   "); }
            //Console.WriteLine("\nAFter Reverse");
            //for (int i = array.Count - 1; i >= 0; i--)
            //{
            //    Console.Write($"  {array[i]}  ");
            //}



            #endregion

            #region Q-3
            //int[] array = {11,5,3 }; 
            //ArrayList arrayList = new ArrayList() {1,5,13 };
            //int count = 0;
            //for (int i = 0; i < array.Length; i++)
            //{
            //    Console.WriteLine($"number in Query={arrayList[i]}< number in array = ");
            //    for (int j = 0; j < array.Length; j++)
            //    {
            //        if ((int)arrayList[i] < array[j])
            //        {
            //            Console.WriteLine($" Number = {array[j]}");
            //            count++;

            //        }
            //        else { Console.WriteLine(""); }

            //    }
            //    Console.WriteLine($"\tCount Number = {count}");
            //    count = 0;
            //    Console.WriteLine("=========");
            //}

            #endregion

            #region Q-4

            //ArrayList array = new ArrayList() { 1, 3, 5, 3, 1 };
            //bool check = true;
            //for (int i = 0; i < (array.Count + 1) / 2; i++)
            //{
            //    if ((int)array[array.Count - i - 1] != (int)array[i])
            //    {
            //        check = false;
            //        break;
            //    }

            //}

            //if (check) { Console.WriteLine("YES"); }
            //else { Console.WriteLine("No"); }

            #endregion

            #region Q-5
            //Queue<int> Q = new Queue<int>() ;
            //Q.Enqueue(1) ;
            //Q.Enqueue(2) ;
            //Q.Enqueue(3) ;
            //Q.Enqueue(4) ;
            //Q.Enqueue(5) ;
            //Q.Enqueue(6) ;

            //Stack <int> s = new Stack <int>() ;
            //foreach (int i in Q) { Console.WriteLine(i);
            //    s.Push(i);
            //}
            //Console.WriteLine("============after trasfor to stack===========");
            //foreach (int i in s) { Console.WriteLine(i); }




            #endregion

            #region Q-6

            //Queue<string> queue = new Queue<string>();
            //queue.Enqueue("[");
            //queue.Enqueue("(");
            //queue.Enqueue(")");
            //queue.Enqueue("]");
            //queue.Enqueue("{");
            //queue.Enqueue("}");
            //foreach (var item in queue) { Console.Write(item); }
            //// مش عارف ايه مطلوب ؟






            #endregion

            #region Q-7
            //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 1, 2, 3, 4 };
            //for (int i = 0; i < arr.Length; i++) {
            //    for (int j = i+1; j < arr.Length; j++) {
            //        if (arr[i] == arr[j]) {
            //            arr[j]=0;
            //            break;
            //        }


            //    }

            //}
            //foreach (int i in arr) { Console.WriteLine(i); }



            #endregion

            #region Q-8
            //ArrayList arrayList = new ArrayList() {1,2,3,4,5,6,7,8,9,10,11,12,13,14 };
            //for (int i = 0; i < arrayList.Count; i++) {
            //    if ((int)arrayList[i]%2 !=0) {
            //        arrayList.Remove(arrayList[i]);

            //    }

            //}
            //foreach (int i in arrayList) { Console.WriteLine(i); }

            #endregion

            #region Q-9
            //Queue sd= new Queue();
            //sd.Enqueue(1);
            //sd.Enqueue("APPle");
            //sd.Enqueue(5.28);
            //foreach (object i in sd) { Console.WriteLine(i); }

            #endregion

            #region Q-10
            //Queue<int> number = new Queue<int>();
            //number.Enqueue(1);
            //number.Enqueue(2);
            //number.Enqueue(3);
            //number.Enqueue(30);
            //number.Enqueue(5);
            //number.Enqueue(9);
            //number.Enqueue(7);
            //number.Enqueue(8);
            //number.Enqueue(25);
            //number.Enqueue(10);
            //number.Enqueue(11);
            //Console.WriteLine("Enter Number for check");
            //int.TryParse(Console.ReadLine(),out int result);
            //Search(number, result);



            #endregion

            #region Q-11
            //int[] arr1 = {1,2,3,4,4 };
            //int[] arr2 = { 10, 4, 4 };
            //ArrayList arrayList = new ArrayList();
            //for (int i = 0; i < arr1.Length; i++) {
            //    for (int j = 0; j < arr2.Length; j++) {
            //        if (arr1[i] == arr2[j]) { 
            //            arrayList.Add((int)arr2[j]);

            //        }

            //    }


            //}
            //Console.WriteLine("====================");
            //arrayList.Remove(arrayList[1]);
            //arrayList.RemoveAt(arrayList.Count - 1);
            //foreach (int i in arrayList)
            //{

            //    Console.Write($" {i} "); 
            //}

            #endregion

            #region Q-12
            //int[] ints = { 1, 2, 3, 7, 5 };
            //int target = 12;
            //for (int i = 0; i < ints.Length; i++) 
            //{
            //    for (int j = 0; j < ints.Length; j++) 
            //    {
            //        for (int k = 0; k < ints.Length; k++) 
            //        {
            //            if ((ints[i]+ ints[j] + ints[k])==target  ) 
            //            {

            //                Console.WriteLine($"number1 = {ints[i]} |number2 = {ints[j]} | number3 = {ints[k]} = {target} ");
            //                Console.WriteLine("===============");
            //                break;
            //            }
                    
                    
                    
                    
            //        }
                
                
                
                
            //    }
            
            
            
            //}




            #endregion

            #region Q-13
            //Queue<int> Q = new Queue<int>();
            //Console.WriteLine("Enter number");
            //int.TryParse(Console.ReadLine(), out int j);
            //Q.Enqueue(1);
            //Q.Enqueue(2);
            //Q.Enqueue(3);
            //Q.Enqueue(4);
            //Q.Enqueue(5);

            //foreach (int i in Q) { if (i==j) 
            //    {
            //        Console.WriteLine($"[{i},{i-1},{i-2},{i+1},{i+2} ] "); 
            //    }
            //}

            





            #endregion
        }
    }
}
