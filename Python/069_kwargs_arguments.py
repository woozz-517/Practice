"""
가변 길이 키워드 인수
인수는 딕셔너리 형태로 전달된다(key와 value를 저장하는 데이터 구조)

위치 인수를 전달 받지 못한다 -> 오류
"""


def myfunc(**kwargs):
    result = ""
    # values()함수를 사용한 이유는 전달받은 데이터중에서
    # ＇이름(키)＇은떼고, 실제 더해줄＇글자(값)＇들로만 반복문을 돌리기 위해서
    for arg in kwargs.values():
        result += arg

    return result


print(myfunc(a="Hi!", b="Mr.", c="Kim"))
