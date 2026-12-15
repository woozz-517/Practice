//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _112_Hashtable
//    {
//        static void Main(string[] args)
//        {
//            Hashtable table = new Hashtable();
//            table.Add("사과", "apple");
//            table.Add("토마토", "tomato");
//            table["감자"] = "potato";
//            table["복숭아"] = "peach";
//            Console.WriteLine("table의 해시코드" + table.GetHashCode());
            
//            foreach (object obj in table.Keys)
//                Console.WriteLine("{0}: {1}", obj, table[obj]);

//            Hashtable table1 = new Hashtable();
//            table1.Add("사과", "apple");
//            table1.Add("토마토", "tomato");
//            table1["감자"] = "potato";
//            table1["복숭아"] = "peach";
//            Console.WriteLine("table1의 해시코드" + table1.GetHashCode());

//            foreach (object obj in table.Keys)
//                Console.WriteLine("{0}: {1}", obj, table1[obj]);
//        }
//    }
//}
////  객체의 메모리 번지를 이용해서 해시코드를 만들어 리턴하기 때문에,
////  같은 데이터여도 객체마다 다른 값을 가짐
