"""
연습문제1 : 구의 부피 계산하기
"""

PI = 3.141592
radius = eval(input("반지름을 입력하시오: "))

volume = (4 / 3) * PI * radius**3

print("구의 부피 = %.2f" % volume)
print("구의 부피 =", round(volume, 2))
