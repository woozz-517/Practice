"""
원 클래스 정의
원을 클래스로 표현 -> 클래스이름은 Circle
원을 초기화하는 생성자는 만들어야함
원은 반지름을 속성으로 가짐 - 생성자에 선언
메소드로는 원의 넓이와 둘레를 반환하는 getArea()와 getPrimeter()를 정의
"""

from math import pi

class Circle:
    def __init__(self, radius = 0):
        self.radius = radius

    def getArea(self):
        return pi*self.radius**2

    def getPrimeter(self):
        return pi*self.radius*2


c = Circle(int(input("반지름 입력: ")))

print("원의 면적: %.2f" % c.getArea())
print(f"원의 둘레: {c.getPrimeter():.2f}")