"""
평균제곱오차(Mean Squared Error, MSE)
"""

import numpy as np
import matplotlib.pyplot as plt


def mse_function(y, t):
    return np.mean((y - t) ** 2)


# 정답 데이터
t = [0, 0, 0, 1, 0, 0, 0, 0, 0, 0]

# 모델 출력 값의 예 2개 y1, y2
y1 = [0.01, 0.03, 0.1, 0.8, 0.1, 0.1, 0.02, 0.1, 0.0, 0.01]
y2 = [0.01, 0.03, 0.1, 0.07, 0.1, 0.1, 0.02, 0.1, 0.8, 0.01]


# array([0. , 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9]) 을 생성
array = np.arange(0, 1, 0.1)

# 그래프로 정답과 두개의 모델 출력 값을 비교
plt.figure(figsize=(10, 6))
plt.subplot(3, 1, 1)
plt.plot(array, t, c="r", linestyle="--", linewidth=2, alpha=0.8)

plt.subplot(3, 1, 2)
plt.plot(array, y1, c="g", linestyle="--", linewidth=2, alpha=0.8)

plt.subplot(3, 1, 3)
plt.plot(array, y2, c="b", linestyle="--", linewidth=2, alpha=0.8)
plt.show()

#손실함수 이용한 모델 비교
mse1 = mse_function(np.array(y1), np.array(t))
mse2 = mse_function(np.array(y2), np.array(t))

print(f"mse1은 {mse1}, mse2는 {mse2}")
