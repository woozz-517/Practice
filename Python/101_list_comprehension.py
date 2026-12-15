"""
다양한 리스트 함축
"""

# 조건 연산자(삼항 연산자) 사용
prices = [135, -545, 922, 356, -992, 217]
mprices = [i if i > 0 else 0 for i in prices]
print(mprices)

# 0번째 인덱스 값만 출력
words = ["All", "good", "things", "must", "come", "to", "an", "end."]
letters = [w[0] for w in words]
print(letters)

# 중첩의 for 리스트 함축
# 하나의 리스트와 다른 리스트에서 원소를 하나씩 꺼내어 문자 연결형태로 정리
numbers = [x + y for x in ['a', 'b', 'c'] for y in ['x', 'y', 'z']]
print(numbers)