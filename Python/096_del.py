"""
del - 리스트 삭제 키워드(인덱스)
remove() - 리스트 삭제 메서드(값)
pop() - 리스트 삭제 메서드(인덱스)
"""

numbers = list(range(0,10))
print(numbers)

# -1번째 인덱스 삭제
del numbers[-1]
# value로 삭제
#numbers.remove(9)
# 인덱스로 삭제
#numbers.pop(-1)

print(numbers)