"""
디폴트 인수를 이용한 매개변수가 없는, 1개 있는 생성자 동시에 만들기
"""

class Counter:
    # 매개변수 없는 생성자, 매개변수 1개인 생성자 동시 사용 가능
    def __init__(self, initValue = 0):
        self.count = initValue

    def increment(self):
        self.count += 1

a = Counter(100)
b = Counter()

print(a.count)
print(b.count)
