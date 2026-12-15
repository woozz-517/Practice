"""
불변 객체가 함수로 전달 -> call by value
가변 객체가 함수로 전달 -> call by reference
"""


# call by value
# 함수 호출시 전달되어온 인수와 상관없이 함수 안에서 매개변수 x의 값을 변경하면 
# 새로운객체가 생성되어서 x에 참조값이 저장되게 됨
def func1(x):
    print(f"x = {x}, id = {id(x)}")
    x = 42
    print(f"x = {x}, id = {id(x)}")


y = 10
func1(y)
print(f"y = {y}, id = {id(y)}")


# call by reference
# C언어의 배열의 이름이 전달되는 방식이라고 생각하면 됨, 원본전달
def func2(list):
    list[0] = 99


values = [0, 1, 1, 2, 3, 5, 8]
func2(values)
print(values)
