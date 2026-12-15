//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Hello
//{
//    internal class _064_WaterHeater
//    {
//        static void Main(string[] args)
//        {
//            // 생성자를 통해 클래스 인스턴스(변수) 생성
//            WaterHeater heater = new WaterHeater();
//            heater.setTemperature(20);
//            heater.trunOnWater();

//            // 필드가 protected 로 선언되어 있어 접근 불가능(상속관계가 아니기 때문)
//            //heater.temperature = 10;

//            heater.setTemperature(10);
//            heater.trunOnWater();

//            heater.setTemperature(50);
//            heater.trunOnWater();
//        }

//    }
//    class WaterHeater
//    {
//        protected int temperature;

//        // 매개변수는 있고 반환형은 없는 메서드
//        public void setTemperature(int temperature)
//        {
//            if (temperature < 10 || 42 < temperature)
//            {
//                Console.WriteLine("10 ~ 42도 사이의 온도값을 입력하세요.");
//                Console.WriteLine("물의 온도는 15도로 리셋됩니다.");
//                this.temperature = 15;
//            }
//            // this가 붙으면 클래스 내의 필드(멤버변수를 의미)
//            this.temperature = temperature;
//        }

//        public void trunOnWater()
//        {
//            Console.WriteLine($"Trun on water : {temperature}");
//        }
//    }
//}

//// this. 필드에 있는 지칭