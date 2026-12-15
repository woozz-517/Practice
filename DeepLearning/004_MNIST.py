"""
MNIST 파이토치
003에서 불러온 MNIST 데이터셋 중 하나를 선택해서 이미지와 정답을 확인하는 코드
"""

from torchvision import datasets

test_dataset = datasets.MNIST(root="./data", train=False, download=True)
img, label = test_dataset[0]
print(type(img), ",   ", label)

img.show()


# for i in range(10):
#     _, label = test_dataset[i]
#     print(label)
