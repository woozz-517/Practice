"""
접근제한자
(던더)  __변수 : private
(언더)   _변수 : protected
(기본값)  변수 : public
"""

from math import pi

class Circle:
    def __init__(self, radius = 0):
        self.radius = radius
        # private으로 선언
        self.__name = 0

    def getArea(self):
        return pi*self.radius**2

    def getPrimeter(self):
        return pi*self.radius*2


c = Circle(int(input("반지름 입력: ")))

# 접근시 오류
print(c.__name)

print("원의 면적: %.2f" % c.getArea())
print(f"원의 둘레: {c.getPrimeter():.2f}")