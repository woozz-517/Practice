//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Collections;

//namespace CH7
//{
//    internal class _109_ArrayList
//    {
//        static void ShowArrayList(ArrayList list)
//        {
//            foreach (object obj in list)
//                Console.Write(obj + " ");
//            Console.WriteLine();
//        }

//        static void Main(string[] args)
//        {
//            ArrayList list = new ArrayList();
//            for (int i = 0; i < 5; i++)
//                list.Add(i);

//            Console.WriteLine("list : ");
//            ShowArrayList(list);

//            // Remove는 값을 찾아서 삭제
//            // RemoveAt은 인덱스의 요소를 찾아서 삭제
//            list.RemoveAt(2);
//            ShowArrayList(list);

//            list.Insert(2, 7);
//            ShowArrayList(list);

//            list.Add("abc");
//            list.Add('A');
//            ShowArrayList(list);
//        }

//    }
//}
