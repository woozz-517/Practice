//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CH7
//{
//    internal class _082_Gugudan
//    {
//        static int[] CreateArray1(int nSize)
//        {
//            // 1차원 배열 생성 및 초기화
//            int[] arr1 = new int[nSize];
//            for (int i = 0; i < arr1.Length; i++)
//                arr1[i] = i;

//            return arr1;    // 배열의 주소를 리턴, 참조형식
//        }
//        static int[,] CreateArray2(int nRow, int nCol)
//        {
//            // 2행 3열의 2차원 초기화

//            int index = 0;
//            int[,] arr2 = new int[nRow, nCol];
//            for (int i = 0; i < nRow; i++)
//            {
//                for (int j = 0; j < nCol; j++)
//                    arr2[i, j] = index++;
//            }
//            return arr2;
//        }
//        static void Main(string[] args)
//        {
//            int[] nArr1;
//            int[,] nArr2;
//            // 리턴 받은 배열의 주소를
//            nArr1 = CreateArray1(5);
//            nArr2 = CreateArray2(2, 3);

//            // 1차원 배열의 길이만큼 출력
//            Console.WriteLine("nArr1의 1차원 배열의 출력");
//            for (int i = 0; i < nArr1.Length; i++)
//                Console.Write(nArr1[i] + " ");
//            Console.WriteLine();

//            // 2차원 배열의 길이만큼 출력
//            for (int i = 0; i < nArr2.GetLength(0); i++)   // GetLength(0) : 행의 길이
//            {
//                Console.WriteLine($"nArr2의 2차원 배열의 {i}행 출력");
//                for (int j = 0; j < nArr2.GetLength(1); j++)
//                    Console.Write(nArr2[i, j] + " ");  // GetLength(0) : 열의 길이
//                Console.WriteLine();
//            }

//        }

//    }
//}

////  return 값이 아무것도 없을 때는 함수가 호출된 곳으로 되돌아가라 ( return; )

////  int[] nArr1 = CreateArray1(5);
////  int[] nArr1 = {1, 2, 3, 4, 5};
////  nArr1 = CreateArray1(5)
////  3개 다 같은 의미 배열 선언과 동시체 초기화
////  반환 타입이 배열, 배열의 이름도 return 할 수 있다.
////  같은 클래스 내에 있어서

////  배열의 길이를 명시하면 콜바이레퍼런스로 리턴을 안하는 방식으로 쓸수 있다 ?
////  위 예제는 콜바이 밸류타입으로 retrun 반환하는 방법
////  예제는 반환형이 정수형 배열이다

////  int[] nArr1 = new int[5]
////  Create(nArr1); 이렇게 호출하면 메서드가 호출될 때 배열의 이름을 받는다
////  static void creat(int[] arr) 매개변수로 배열의 타입으로 받아준다
////  배열의 타입으로 받아줬기 때문에 콜바이 레퍼런스 원본의 값이 바뀐다
////  이렇게 하면 반환형 없이(void) 콜바이 레퍼런스 타입으로 쓸 수 있다