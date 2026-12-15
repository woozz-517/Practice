"""
데코레이터
@ 데코레이터로 프로퍼티 처럼 사용 (C#처럼 파이썬에서 프로퍼티는 없음)
"""

class Person:
    def __init__(self, name):
        self.__name = name          # private

    @property
    def name(self):                 # getter 메서드
        print("getter 호출!")
        return self.__name

    @name.setter
    def name(self, value):          # setter 메서드
        print("setter 호출!")
        self.__name = value

p = Person("Kim")

print(p.name)
p.name = "Lee"

print(p.name)
# 접근제한에 의한 오류 발생
#print(p.__name)