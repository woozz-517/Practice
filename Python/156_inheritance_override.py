"""
오버라이딩된 자식클래스의 메서드 호출
상속 관계에서 자식클래스의 오버라이딩된 메서드가 우선 호출됨
자식에서 부모의 오버라이딩 전 메서드도 사용하고 싶으면 super().메서드() 사용
"""

import math


class Shpae:
    def __init__(self, length):
        self.length = length

    def draw(self):
        print("사각형을 그립니다.")

    def get_area(self):
        print(self.length**2)


class Circle(Shpae):
    def __init__(self, radius=0):
        super().__init__(radius)
        self.radius = radius

    def draw(self):
        super().draw()
        print("원을 그립니다.")

    def get_area(self):
        super().get_area()
        return math.pi * self.radius**2


x = float(input("실수 입력: "))
c = Circle(x)
c.draw()
print(f"원의 면적: {c.get_area()}")