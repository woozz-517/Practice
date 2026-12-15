"""
세트의 부분 집합 연산
세트에서만 가능 / 리스트, 튜플은 존재하지 않는다

합집합 / 교집합 / 차집합 연산자
"""

# 부분 집합
A = {"apple", "banana", "grape"}
B = {"apple", "banana", "grape", "kiwi"}

if A < B:
    print("A는 B의 부분집합입니다.")
elif A > B:
    print("B는 A의 부분집합입니다.")
elif A == B:
    print("A와 B는 같습니다")
else:
    print("A와 B는 같지 않습니다")

print()
# 합집합 / 교집합 / 차집합
A = {"apple", "banana", "grape", "cherry"}
B = {"apple", "banana", "kiwi", "melon"}

C = A | B
print("합집합", C)
D = A & B
print("교집합", D)
E = A - B
print("차집합", E)

print()

a = {1, 2, 3}
b = {3, 4, 5}
print("합집합", a.union(b))
print("교집합", a.intersection(b))
print("차집합", a.difference(b))
