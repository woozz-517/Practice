"""
항목 추가하기
update() : append() 대신에 여러 항목 추가 가능
"""

capitals = {"Korea":"Seoul", "USA":"Washington","UK":"London"}

# 한 개의 항목씩 추가 가능
capitals["France"]="Paris"

# 여러 항목 추가 가능
capitals.update({"China":"Beijing", "Germany":"Berlin"})
print(capitals)
