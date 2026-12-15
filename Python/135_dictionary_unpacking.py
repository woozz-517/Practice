"""
연산자로 언패킹
** : 딕셔너리를 unpacking
딕셔너리는 key가 중복될 수 없다.
중복된 key를 다시 넣으면 기존 값이 덮어씌어짐
"""

alist = [1, 2, 3]
print(*alist)

atuple = (1, 2, 3)
print(*atuple)

# **는 딕셔너리를 풀어서(unpack) {}가 다시 합친다
d1 = {"name":"Hong", "age":20}
d2 = {"age":21, "city":"Seoul"}

# {**d1, **d2}는 d1과 d2를 합친 새 딕셔너리를 만들고, 
# 같은 키가 있으면 뒤에 온 딕셔너리(d2) 값으로 덮어씀
merged = {**d1, **d2}

print(merged)
