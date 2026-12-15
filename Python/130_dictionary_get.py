"""
항목 탐색하기
get() : 주어진 키를 가지고 값을 찾는다. 만약 없으면 default(None) 값이 반환된다.
"""

capitals = {"Korea":"Seoul", "USA":"Washington","UK":"London"}
print(capitals["Korea"])

# 없는 값 오류 발생
#print(capitals["France"])

# 값을 안전하게 가져오는 방법
print(capitals.get("France", "해당 키가 없습니다."))
print(capitals.get("France",))

capitals["France"] = "Paris"
# 값이 있으면 key에 맞는 value 출력
print(capitals.get("France"))