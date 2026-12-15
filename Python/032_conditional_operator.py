"""
조건연산자
C계열처럼 x = (a > b) ? a : b 사용 X
"""

x = int(input("첫 번째 수: "))
y = int(input("두 번째 수: "))

max_value = x if x > y else y
min_value = y if x > y else x

print("큰 수 = %d, 작은 수 = %d" % (max_value, min_value))
print(f"큰 수 = {max_value}, 작은 수 = {min_value}")
