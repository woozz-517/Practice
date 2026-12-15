"""
세트의 연산 함수
all() : 세트의 모든 요소가 true인 경우에 true가 됨
any() : 하나의 요소라도 true면 true를 반환
"""

# all() 사용
scores = {80, 95, 70, 88}
# 모든 점수가 60점 이상인가? 하나라도 60이하이면 false
print(all(score>=60 for score in scores))

# any() 사용
numbers = {3, 7, 10, 15}
# 짝수가 하나라도 있는가? 그러면 true출력
print(any(n % 2 == 0 for n in numbers))