x = 100
y = x
sum = x + y
print("합은", sum)
print(id(x))
print(id(y))

x = 100
y = x
sum = x + y

print("\n합은", sum)
print(id(x))
print(id(y))
y = 200
print(id(y))
y = 100
print(id(y))
