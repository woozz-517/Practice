"""
기타 연산
keys() : 딕셔너리 안의 모든 키의 시퀀스를 반환
values() : 딕셔너리 안의 모든 값의 시퀀스를 반환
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

# key만 분리, key를 기준으로 정렬
for key in sorted(capitals.keys()):
    print("key",key,end=" ")
print()

# value만 분리, value를 기준으로 정렬
for key in sorted(capitals.values()):
    print("value",key,end=" ")
