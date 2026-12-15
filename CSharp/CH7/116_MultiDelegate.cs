//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    // 델리게이트 선언, 클래스 외부에 선언할 수 있음
//    delegate void ThereIsAFire(string location);

//    class Firestation
//    {
//        public void Call119(string location)
//        {
//            Console.WriteLine($"소방서죠? 불이났어요! 주소는 {location}");
//        }
//        public void ShotOut(string location)
//        {
//            Console.WriteLine($"피하세요! {location}에 불이 났어요!");
//        }
//        public void Escape(string location)
//        {
//            Console.WriteLine($"{location}에서 나갑시다!");
//        }
//    }
//    internal class _116_MultiDelegate
//    {
//        static void Main(string[] args)
//        {
//            // 클래스 객체 생성
//            Firestation fs = new Firestation();

//            // 델리게이트 인스턴스 호출 및 인스턴스 fs의 Call119 호출
//            ThereIsAFire fire = new ThereIsAFire(fs.Call119);
//            fire += fs.ShotOut;
//            fire += fs.Escape;
//            fire("우리집");
//        }
//    }
//}
