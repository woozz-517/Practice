"""
insert()-요소값을 가지는 리스트에 새롭게 요소를 추가할 때
         인덱스를 지정해서 추가
리스트 객체 이름 앞에 * -> 언패킹
"""

heroes = []
heroes.append("아이언맨")
heroes.append("토르")

#추가
heroes.insert(1, "블랙위도우")
heroes.append("헐크")

print(heroes)
print(*heroes)
