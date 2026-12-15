//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _067_Box
//    {
//        class Box
//        {
//            private int width;
//            private int height;

//            public Box()
//            {
//                this.width = 0;
//                this.height = 0;
//            }

//            public Box(int width, int height)
//            {
//                // 속성을 사용해야 속성 안에 조건문이 실행된다
//                Width = width;
//                Height = height;
//            }

//            // 속성 하나에 필드 하나만 연결 가능!
//            // 속성은 뒤에 따라오는것이 있기 때문에 세미콜론을 쓰지 않는다
//            // 속성은 외부와 내부를 연결해주는것이기 때문에 접근제한자는 무조건 public
//            public int Width
//            {
//                get { return this.width; }
//                set
//                {
//                    if (value > 0)
//                        this.width = value;
//                    else
//                        Console.WriteLine("자연수를 입력하시오.");
//                }
//            }

//            public int Height
//            {
//                get { return this.height; }
//                set
//                {
//                    if (value > 0)
//                        this.height = value;
//                    else
//                        Console.WriteLine("자연수를 입력하시오.");
//                }
//            }

//            public int Area
//            {
//                get { return this.height * this.width; }
//            }
//        }
//        static void Main(string[] args)
//        {
//            Box box = new Box();
//            Console.Write("Box의 가로길이를 입력하시오: ");
//            int w = int.Parse(Console.ReadLine());
//            Console.Write("Box의 세로길이를 입력하시오: ");
//            int h = int.Parse(Console.ReadLine());

//            Box box2 = new Box(w, h);

//            Console.WriteLine($"박스 가로길이: {box2.Width}, 박스 세로길이: {box2.Height}, 박스 면적: {box2.Area}");
//        }
//    }
//}

