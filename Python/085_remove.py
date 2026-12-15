"""
요소 삭제하기- remove()
항목의 값(value)만 알고 있다면 remove(value)를 사용
remove는 0번쨰 인덱스 부터 찾아 앞에서부터 삭제 된다
"""

heroes = ["아이언맨", "토르", "헐크", "블랙위도우", "헐크"]

if "헐크" in heroes:
    heroes.remove("헐크")

print(heroes)