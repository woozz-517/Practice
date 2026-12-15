"""
항목 삭제하기
pop() : key값으로 찾아서 제거
딕셔너리에서는 key가 인덱스를 대신한다.
"""

capitals = {"Korea":"Seoul", "USA":"Washington","UK":"London"}

# 한 개의 항목씩 추가 가능
capitals["France"]="Paris"

# 여러 항목 추가 가능
capitals.update({"China":"Beijing", "Germany":"Berlin"})
print(capitals)

# key가 없을 경우 오류 발생
capitals.pop("France")

# 예외 처리, 안전하게 삭제하는 방법
if "France" in capitals:
    capitals.pop("France")

print(capitals)