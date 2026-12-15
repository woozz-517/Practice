"""
가변 인수
키워드 인수를 전달 받지 못한다 -> 오류
"""


def varfunc(*args):
    print(args)


print("하나의 값으로 호출")
varfunc(10)

print("여러 개의 값으로 호출")
varfunc(10, 20, 30)

# 가변인수는 키워드 인수를 전달 받을 수 없다
# print("키워드 인수 여러 개의 값으로 호출")
# varfunc(x=10, y=20, z=30)
