"""
파이썬에서 main은 없지만 사용자 정의 함수로 만들어서 보기 좋게 만듦
"""

# main() 아래에 함수 선언을 해도 전혀 상관 없다
# 함수끼리는 순서에 영향을 주지 않는다.
def get_area(radius):
    area = 3.14 * radius**2
    return area


def main():
    result1 = get_area(3)
    print("반지름이 3인 원의 면적=", result1)


main()
