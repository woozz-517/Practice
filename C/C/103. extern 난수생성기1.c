////	난수 생성기 extern 활용 (함수 파일) 외부
//
//#define SEED 17
//int MULT = 25173;
//int INC = 13849;
//int MOD = 65536;
//
//static unsigned int seed = SEED;	//	난수 생성 시드값
//
//// 정수 난수 생성 함수
//static unsigned random_i()
//{
//	seed = (MULT * seed + INC) % MOD;	//	난수의 시드값 설정
//	return seed;
//}
//
//// 실수 난수 생성 함수
//double random_f()
//{
//	seed = (MULT * seed + INC) % MOD;	//	난수의 시드값 설정
//	return seed / (double)MOD;	//	0.0에서 1.0 사이로 제한
//}