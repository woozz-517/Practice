//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Threading;

//namespace CH7
//{
//    internal class _119_Thread
//    {
//        static void Main(string[] args)
//        {
//            // thread 생성, 매개변수는 스레드가 실행할 메서드
//            Thread t = new Thread(WrlteY);

//            t.Start(10);      // 스레드 실행, 시작

//            //t.Join();       // 스레드를 블록
//            for (int i = 0; i < 3;  i++)
//            {
//                Console.WriteLine("메인 스레드 : " + (i + 1));
//                Thread.Sleep(100);
//            }
//            Console.WriteLine("메인 스레드 종료");
//        }
//        private static void WrlteY(object obj)
//        {
//            int num = (int)obj;
//            for (int i = 0; i < num; i++)
//            {
//                Console.WriteLine("스레드 : " + (i + 1));
//                Thread.Sleep(100);
//            }
//        }
//    }
//}

////  .join() 을 사용하지 않으면 실행 흐름이 2개가 된다

////  Start()
////  스레드 실행, 스레드가 메모리에 적재되는 시점, 
////  CLR은 스레드를 실제로 생성하여 WriteY()메서드를 호출
////  Join()
////  스레드를 블록(blocked)시키므로 해당 시간동안 블록(블락)된 스레드는 
////  CPU자원을 소모하지 않음, 해당 스레드가 끝날때 까지 대기

//// main 위에서 아래로 코드를 실행하다가 메서드를 만나면 메서드를 처리하고
//// 다시 아래로 내려가지만

//// 스레드 메서드를 만나면 메인도 아래로 계속해서 코드를 처리하고,
//// 스레드로 선언된 메서드도 동시에 코드를 처리한다
////      -> 멀티스레드