"""
클래스 작성하기
생성자 선언 방법
"""

class Counter:
    def __init__(self):             # 매개변수 없는 생성자
        self.count = 0              # 인스턴스 변수 선언

    def increment(self):            # 매개변수 없는 메서드
        self.count += 1

a = Counter()
print("count의 값= ", a.count)

a.increment()
print("count의 값= ", a.count)