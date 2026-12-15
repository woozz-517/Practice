"""
원본리스트 변경없는 정렬 - sorted()
원본리스트가 변경되지 않는다
"""

numbers = [10,3,7,1,9,4,2,8,5,6]

# 객체를 복사하기 때문에 반드시 새로운 객체에 넣어줘야 된다
# 사용법도 다름
# sort() : numbers.sort()
# sorted() : sorted(numbers)
ascending_numbers = sorted(numbers)

print(ascending_numbers)
print(numbers)