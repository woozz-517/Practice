"""
MNIST 파이토치
MNIST 손글씨 숫자 데이터를 불러오는 코드
"""

from torchvision import datasets, transforms

# 데이터 불러오기
train_dataset = datasets.MNIST(root='./data', train=True, download=True,
                               transform=transforms.ToTensor())

test_dataset = datasets.MNIST(root='./data', train=False, download=True,
                              transform=transforms.ToTensor())

print(len(train_dataset), len(test_dataset))  # 60000, 10000
