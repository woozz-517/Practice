"""
세트에 삭제하기 메서드
remove() : 삭제하고자 하는 요소가 없으면 오류를 생성함
discard() :  특정한 항목을 삭제할 때 사용하는 것이 좋음
"""

# remove()로 요소 제거
fruits = {"apple", "banana", "grape"}
fruits.add("kiwi")
print(fruits)
fruits.remove("apple")
print(fruits)

print()
# remove()로 요소 제거시 없는 요소를 제거하려고 하면 오류
fruits = {"apple", "banana", "grape"}
fruits.add("kiwi")
print(fruits)
#fruits.remove("abc")
print(fruits)

print()
# discard()로 요소 제거시 없는 요소를 제거하라고 하면 원래 세트 출력,
# 오류를 출력하지 않음
fruits = {"apple", "banana", "grape"}
fruits.add("kiwi")
print(fruits)
fruits.discard("banana")
fruits.discard("abc")
print(fruits)