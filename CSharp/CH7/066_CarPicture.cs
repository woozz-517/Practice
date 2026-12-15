//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class CarPicture
//    {
//        private int car_width;          // CarPicture 클래스의 필드(멤버변수)
//        private int car_height;
//        public string car_name;
//        public Color color;

//        // 매개변수가 없는 생성자
//        public CarPicture()
//        {
//            car_width = 200;
//            car_height = 140;
//            car_name = "casper";
//            color = Color.DarkKhaki;
//        }

//        // 고정된 필드값을 사용하는 대신 새로운 필드값을 사용사기 위한 생성자
//        // CarPicture() 생성자에서 4개의 파라미터(매개변수)를 받아들여 필드에 각각 지정
//        public CarPicture(int car_width, int car_height, string car_name, Color color)
//        {
//            this.car_width = car_width;
//            this.car_height = car_height;
//            this.car_name = car_name;
//            this.color = color;
//            // 입력 파라미터와 필드의 이름이 다르다면 this를 사용하지 않아도 됨
//        }

//        public int Area
//        {
//            get { return car_width * car_height; }
//        }

//        // 외부에서 필드를 엑세스 할 수 있도록 속성(프로퍼티)를 지정함
//        // 게터는 반드시 return이 있어야함, get은 읽기전용
//        public int Width
//        {
//            // 현재 필드에 있느 값을 리턴해줌,
//            // car_width를 Width라는 이름으로 외부에서 사용할 수 있게 정의
//            get { return this.car_width; }
//            // value라는 키워드를 통해 car_width 필드에 어떤 값을 넣어주면 set이 완성
//            set
//            {
//                if (value > 0)
//                { this.car_width = value; }
//            }
//        }
//        public int Height
//        {
//            get { return this.car_height; }
//            set
//            {
//                if (value > 0)
//                { this.car_height = value; }
//            }
//        }

//        // 메서드 만들기
//        // MakeCar() 메서드 안에서 3개의 메서드를 호출
//        // MakeCar() 라는 메서드는 3가지 스탭을 통해 과정을 완성한다고 가정
//        public void MakeCar()
//        {

//            //Event Fire 한다고 함
//            if (ProcessStarted != null)
//            {
//                ProcessStarted(this, EventArgs.Empty);
//                // sender는 this, Args는 Empty, ProcessStarted를 호출
//            }

//            Step1();
//            Step2();
//            Step3();

//            if (ProcessEnded != null)
//            {
//                ProcessEnded(this, EventArgs.Empty);
//                // sender는 this, Args는 Empty, ProcessEnded를 호출
//            }
//        }

//        public void Step1()
//        {
//            Console.WriteLine("Step #1");
//        }
//        public void Step2()
//        {
//            Console.WriteLine("Step #2");
//        }
//        public void Step3()
//        {
//            Console.WriteLine("Step #3");
//        }

//        // 이벤트 선언
//        // EventHandler는 Delegate임
//        // Delegate임으로 여기에 연결된 함수들은 호출과 동시에 호출되게됨
//        public event EventHandler ProcessStarted;    // 이벤트 시작
//        public event EventHandler ProcessEnded;      // 이벤트 끝
//    }
//}
