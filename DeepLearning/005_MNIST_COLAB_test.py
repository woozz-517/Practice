"""
VS Code에서 colab으로 학습된 모델 테스트하는 코드
mnist_model.pth
"""

import torch
import torch.nn as nn
import torch.nn.functional as F
from torchvision import datasets, transforms
from torch.utils.data import DataLoader
from tqdm import tqdm

# 데이터불러오기
transform = transforms.ToTensor()

# 학습용데이터셋
train_dataset = datasets.MNIST(
    root="./data", # 로컬폴더경로
    train=True,
    download=True, # 처음1회만True, 이후False 가능
    transform=transform
)
# 테스트용데이터셋
test_dataset =datasets.MNIST(
    root="./data",
    train=False,
    download=True,
    transform=transform
)

# 저장된 학습된 파라미터(가중치, 편향)를 불러옴
# map_location="cpu" : GPU에서 학습된 모델도 CPU 환경에서 불러올 수 있도록 지정
model = nn.Sequential(
    nn.Linear(784, 128),
    nn.ReLU(),
    nn.Linear(128, 64),
    nn.ReLU(),
    nn.Linear(64, 10),
    nn.LogSoftmax(dim=1)
)

model.load_state_dict(torch.load("mnist_model.pth", map_location="cpu"))

# 평가모드로전환
model.eval()

test_loader =DataLoader(test_dataset, batch_size=100, shuffle=False)
correct =0
total = len(test_dataset)

with torch.no_grad():
    for images, labels in tqdm(test_loader):
        # (100, 1, 28, 28) → (100, 784) 형태로펼침
        x = images.view(images.shape[0], -1)
        # 모델예측
        y = model(x)
        # 각샘플에서가장확률이높은클래스선택
        predictions =torch.argmax(y, dim=1)
        # 예측이맞은개수누적
        correct += torch.sum((predictions ==labels).float())

accuracy =correct /total
print(f"Test accuracy: {accuracy:.4f}")
