"""
여러 개의 값 반환
사용자로부터 이름과 나이를 입력받아서 동시에 반환하는 함수를 작성해보자.
주소값이 전달되기 때문에
"""

def get_info():
    name = input("이름: ")
    age = int(input("나이: "))
    return name, age

st_name, st_age = get_info()
print("이름은", st_name, "이고 나이는", st_age, "살 입니다.")