"""
리스트 복사(값 복사)
list 클래스를 이용하여 객체를 생성하고 초기화
다른 객체들을 받아서 리스트로 변환하고 새로운 리스트 객체를 생성
"""

temps = [28, 31, 33, 35, 27, 26, 25]

# ist()는 리스트 객체의 생성자
values = list(temps)
values[0] = 100

print("value =", values)
print("temps =", temps)