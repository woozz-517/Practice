"""
연습문제: 친구 관리 프로그램
파이썬을 이용하여 친구들을 관리하는 프로그램을 작성하여 보자.
친구 관리 프로그램은 다음과 같은 메뉴를 가져야한다.
"""

avengers = ["스파이더맨", "아이언맨", "헐크", "토르", "블랙위도우"]

while True:
    print("-------------------------")
    print("1. 친구 리스트 출력")
    print("2. 친구 추가")
    print("3. 친구 삭제")
    print("4. 이름 변경")
    print("9. 종료")
    select_menu = int(input("메뉴를 선택하시오: "))

    if select_menu == 1:
        print(avengers)
    elif select_menu == 2:
        avengers.append(input("이름을 입력하시오: "))
    elif select_menu == 3:
        avengers.remove(input("삭제하고 싶은 이름을 입력하시오: "))
    elif select_menu == 4:
        idx = avengers.index(input("변경하고 싶은 이름을 입력하시오: "))
        avengers[idx] = input("새로운 이름을 입력하시오: ")
    elif select_menu == 9:
        print("종료합니다.")
        break
    else:
        print("잘못된 메뉴 선택")
