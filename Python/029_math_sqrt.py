"""
실수 비교
math 모듈 사용
모듈명 적지 않고 사용하는법
"""

#from math import sqrt
import math

n = math.sqrt(3.0)

print(n)
print(n * n)

if n*n == 3.0:
    print("sqrt(3.0) * sqrt(3.0)은 3.0과 같다")
else:
    print("sqrt(3.0) * sqrt(3.0)은 3.0과 같지 않다")

# 오차가 무시할만한 하면 같은것으로 인정한다 라는 의미를 담고 있음
if abs(n*n - 3.0) < 0.00001:
    print("sqrt(3.0) * sqrt(3.0)은 3.0과 같다")
else:
    print("sqrt(3.0) * sqrt(3.0)은 3.0과 같지 않다")