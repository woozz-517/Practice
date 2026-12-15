"""
index() : 특정 항목이 리스트의 어디에 있는지 찾는 함수, 인덱스번호를 반환함
"스파이더맨" in heroes  ->  "스파이더맨"이 heroes에 있으면 True
"스파이더맨" not in heroes  ->  "스파이더맨"이 heroes에 없으면 True

탐색하고자 하는 항목이 리스트에 없으면 오류가 발생하게 됨
탐색전에 in 연산자를 이용하여 리스트 안에 항목이 있는지 확인하는 것이 좋음
"""

heroes = ["아이언맨", "토르", "헐크", "블랙위도우"]

if "스파이더맨" in heroes:
    print(heroes.index("스파이더맨"))
else:
    print("없음")
