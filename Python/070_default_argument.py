"""
명명된 매개변수
"""

def display(msg, count=1):
    for k in range(count):
        print(msg)

# 기본 인수 적용
display("환영합니다")
print()
# 기본 인수의 인수 전달
display("환영합니다", 5)
print()

def display(msg="welcome", count=1):
    for k in range(count):
        print(msg)

display()