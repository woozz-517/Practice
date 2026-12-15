"""
eval() : 사용자 입력에 따라 정수나 실수로 자동으로 변환
f - 문자열 : 변수와 문자열을 동시 출력(C#의 $같은 역할)
형식화된 출력 : ex. %10.2f % py -> 오른쪽부터 10칸을 차지하고 소수 둘째자리까지
              ex.%.2f % py -> 소수점 둘째자리까지 (round와 다른 나머지방법)
"""

SQMETER_PER_P = 3.3

#area = float(input("면적(제곱미터): "))

area = eval(input("면적(제곱미터): "))
py = area / SQMETER_PER_P
print(py,"평")
print()

# 변수와 문자열 동시 출력
print(f"{py} 평")
print()

# 형식화된 출력 (형식지정자 사용)
print("%10.2f" % py, "평")
print("%.2f" % py, "평")
print()

# 형식화된 출력 (여러 출력을 한번에 나타내기)
# 괄호 하지 않으면 에러
print("평 : %10.2f -> 제곱미터 : %8.2f" % (py, area))
print()

# 입력한 값에 따라 타입이 다르게 나오는걸 확인
print(type(area))
