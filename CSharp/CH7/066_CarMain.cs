//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Drawing;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _066_CarMain
//    {
//        static void Main(string[] args)
//        {
//            // CarPicture의 객체 만들기
//            CarPicture carpicture = new CarPicture();

//            // carpicture.car_width // carpicture 인스턴스에 car_width 필드가 없는 이유는
//            // private 로 선언되었기 때문
//            // car_width의 속성을 지정해주게 되면 사용할 수 있음
//            Console.WriteLine("속성을 지정해 초기화되어 있는 첫번째 생성자에서의 출력");
//            Console.WriteLine("{0} : {1}", "자동차의 길이", carpicture.Width);
//            Console.WriteLine("자동차의 높이 : " + carpicture.Height);
//            Console.WriteLine("자동차의 이름 : " + carpicture.car_name);
//            Console.WriteLine("자동차의 색깔 : " + carpicture.color);

//            // 읽기전용이므로 할당할 수 없습니다.
//            // 현재 게터만 선언되어 있는 상태라 세터를 사용해야 가능
//            //carpicture.Width = 300;

//            Console.WriteLine();
//            Console.WriteLine("set을 통한 속성에 값 입력");
//            carpicture.Width = 300;
//            Console.WriteLine("{0} : {1}", "자동차의 길이2", carpicture.Width);
//            carpicture.Height = 250;
//            Console.WriteLine("자동차의 높이2 : " + carpicture.Height);

//            // 2가지의 생성자가 표시됨 ( +1 오버로드)
//            //CarPicture carpicture2 = new CarPicture();

//            Console.WriteLine();
//            Console.WriteLine("4개의 파라미터를 갖는 생성자의 필드 출력");
//            CarPicture carpicture2 = new CarPicture(210, 160, "Santape", Color.Brown);
//            Console.WriteLine("{0} : {1}", "파라미터를 갖는 생성자의 자동차의 길이", carpicture2.Width);
//            Console.WriteLine("파라미터를 갖는 생성자의 자동차의 높이 : " + carpicture2.Height);
//            Console.WriteLine("파라미터를 갖는 생성자의 자동차의 이름 : " + carpicture2.car_name);
//            Console.WriteLine("파라미터를 갖는 생성자의 자동차의 색깔 : " + carpicture2.color);

//            Console.WriteLine();
//            Console.WriteLine("계산하는 속성 추가");
//            // carpicture를 적고 .(점)을 찍으면 Area속성(스패너모양)이 나타는거 확인
//            Console.WriteLine("자동차의 면적: " + carpicture2.Area);

//            // 메서드 호출
//            Console.WriteLine();
//            Console.WriteLine("메서드 호출");
//            carpicture.MakeCar();

//            Console.WriteLine();
//            Console.WriteLine("이벤트 호출");
//            carpicture2.ProcessStarted += Carpicture2_ProcessStarted;
//            carpicture2.ProcessEnded += Carpicture2_ProcessEnded;
//            // +=을 입력하고 Tab을 누르면 자동으로 생성되고 이벤트 메서드가 자동으로 생성됨
//        }

//        // 이벤트 메서드가 자동적으로 생성됨, 이벤트 발생
//        private static void Carpicture2_ProcessEnded(object sender, EventArgs e)
//        {
//            Console.WriteLine("Process Ended");
//        }

//        private static void Carpicture2_ProcessStarted(object sender, EventArgs e)
//        {
//            Console.WriteLine("Process Started");
//        }
//        // 이벤트 메서드는 무조건 2개의 매개변수를 가진다
//        // 1. sender : 이벤트를 호출하는 객체
//        // 2. e      : 이벤트의 정보를 가지고 있음
//    }
//}

////  CarPicture 클래스에서 선언한 필드들이 프라이빗 접근제한자로 사용되어
////  CarPicture 클래스 내에서만 사용할 수 있기 때문

////  매개변수가 있는 생성자를 만들기 위해서는 매개변수가 없는 생성자도
////  반드시 추가해야 돼서 총 2개의 생성자를 만들어야 했지만,
////  현재 버전에서는 매개변수가 없는 생성자만 사용할 경우에는 컴파일러가 자동으로 만들어줌
////  따라서 현재 매개변수가 있는 생성자를 만들때도 생성자 하나만 만들어도 된다
////  하지만 꼭! 매개변수 없는 생성자도 같이 만들기