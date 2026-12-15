"""
다중 상속 : 한 클래스가 부모(베이스)클래스를 2개 이상 상속받는 것
MRO : 메서드 탐색 순서 (“다중상속에서 어떤 순서로 메서드를 찾을지”)
"""

class A:
    def hello(self):
        print("A")

class B:
    def hello(self):
        print("B")

class C(B, A):
    pass

c = C()
c.hello()           # A(먼저적은 A가 우선)
print(C.mro())      # 메서드를 찾는 순서 확인
