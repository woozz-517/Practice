"""
특수 메소드
파이썬에는 연산자(+, -, *, /)에 관련된 특수메소드(special method)가 있다.
이들 메소드는 우리가 객체에 대하여 +, -, *, /와 같은 연산을 적용하면 자동으로 호출
"""

class Vector2D:
    def __init__(self, x, y):
        self.x = x
        self.y = y

    def __add__(self, other):
        return Vector2D(self.x + other.x, self.y + other.y)

    def __sub__(self, other):
        return Vector2D(self.x - other.x, self.y - other.y)

    def __eq__(self, other):
        return self.x == other.x and self.y == other.y

    def __str__(self):
        return f"({self.x}, {self.y})"


u = Vector2D(0, 1)
v = Vector2D(1, 0)
a = u + v               # __add__메서드가 호출됨
print(a)

b = u - v               # __sub__메서드가 호출됨
print(b)

if u == v:              #2개의 인스턴스를 비교하는 __eq__메서드가 호출 됨
    print("같은 벡터")
else:
    print("다른 벡터")