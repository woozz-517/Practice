"""
파이썬에서의 함수 선언
"""

def get_area(radius):
    area = 3.14 * radius **2
    return area

radius = eval(input("반지름 입력: "))
result = get_area(radius)
print(f"반지름이 {radius}인 원의 면적 = {result}")