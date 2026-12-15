"""
항목 방문하기
items() : 딕셔너리 안의 모든 (키, 값)을 반환한다
"""

capitals = {"Korea": "Seoul", "USA": "Washington", "UK": "London"}

# 한 개의 항목씩 추가 가능
capitals["France"] = "Paris"

# 여러 항목 추가 가능
capitals.update({"China": "Beijing", "Germany": "Berlin"})
print(capitals)

# key가 없을 경우 오류 발생
capitals.pop("France")

# 예외 처리, 안전하게 삭제하는 방법
if "France" in capitals:
    capitals.pop("France")

print(capitals)
print()

# 반복문을 통해 key에 대응하는 value를 출력
for key in capitals:
    print(key, ":", capitals[key])

# items() 활용
for key, value in capitals.items():
    print(key, ":", value)
