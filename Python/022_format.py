"""
format()함수를 사용하여 여러 출력을 한 번에 나타내기
"""

# 숫자 대입
number = 42
print("The number is: {}" .format(number))

# 2개 이상 대입
name = "Bob"
age = 25
print("My name is {} and I am {} years old." .format(name, age))

# 왼쪽 정렬
text = "left"
print("{:<10}" .format(text))       # 10칸을 사용하여 왼쪽 정렬

# 오른쪽 정렬
text = "right"
print("{:>10}" .format(text))       # 10칸을 사용하여 오른쪽 정렬

# 가운데 정렬
text = "center"
print("{:^10}" .format(text))       # 10칸을 사용하여 가운데 정렬