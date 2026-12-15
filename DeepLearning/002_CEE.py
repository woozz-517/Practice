"""
교차엔트로피(Cross Entropy Error, CEE)
"""

import numpy as np
import matplotlib.pyplot as plt


def cee_function(y, t):
    delta = 1e-7
    return -np.sum(t * np.log(y + delta))


# 정답 데이터
t = [0, 0, 0, 1, 0, 0, 0, 0, 0, 0]

# 모델 출력 값의 예 2개 y1, y2
y1 = [0.01, 0.03, 0.1, 0.8, 0.1, 0.1, 0.02, 0.1, 0.0, 0.01]
y2 = [0.01, 0.03, 0.1, 0.07, 0.1, 0.1, 0.02, 0.1, 0.8, 0.01]

see1 = cee_function(np.array(y1), np.array(t))
see2 = cee_function(np.array(y2), np.array(t))

print(f"see1은 {see1}")
print(f"see2은 {see2}")

if see1 < see2:
    print("정확도가 높은 모델은 y1 입니다.")
else:
    print("정확도가 높은 모델은 y2 입니다.")
