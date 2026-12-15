"""
튜플 패킹과 언패킹
패킹 : 여러 개의 항목을 가지는 튜플을 생성하는 것
언패킹: 하나의 튜플 안에 저장된 데이터를 풀어서 개별 변수에 저장하는 것
"""

# 튜플 패킹
student = ("kim", [3.1, 3.6, 4.0, 0.0])
student[1][3] = 4.3
print(student)

# 튜플 언패킹
name, grades = student
print("튜플 언패킹", name)
print("튜플 언패킹", grades)

# 튜플을 이용하여 데이터의 순서를 바꾼다
n1 = 10
n2 = 90
print(n1, n2)
n1, n2 = (n2, n1) 
print(n1, n2)
