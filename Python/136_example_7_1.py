"""
연락처 프로그램 - 이름과 전화번호를 딕셔너리로 저장하기
"""

phone_book = {}

while True:
    print("1. 연락처 추가")
    print("2. 연락처 삭제")
    print("3. 연락처 검색")
    print("4. 연락처 출력")
    print("5. 종료")
    print()
    select_menu = int(input("메뉴 항목을 선택하시오: "))
    print()

    if select_menu == 1:
        name = input("이름: ")
        phone = input("전화번호: ")
        phone_book[name] = phone
        print()

    elif select_menu == 2:
        name = input("이름: ")
        phone_book.pop(name)
        print()

    elif select_menu == 3:
        name = input("이름: ")
        if name in phone_book:
            print(name, "의 전화번호: ", phone_book[name])
        else:
            print("없는 번호입니다.")
        print()

    elif select_menu == 4:
        for key, value in phone_book.items():
            print(key,"의 전화번호: ", value)
        print()

    elif select_menu == 5:
        print("종료합니다.")
        break

    else:
        print("잘못된 메뉴 선택")
        print()
    
