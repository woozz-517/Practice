"""
private 멤버 부모 클래스
상속관계에서 확인
"""

class Parent(object):
    def __init__(self):
        #self.__money = 100
        self._money = 100

class Child(Parent):
    def __init__(self):
        super().__init__()

    def show_money(self):
        print(self._money)

obj = Child()
obj.show_money()
#print(obj.money)