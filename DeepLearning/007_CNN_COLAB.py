"""
CNN(Convolutional Neural Network) : 합성곱 신경망

Google Colab에서 MNIST 데이터셋으로 학습한 CNN 모델을 불러와
사용자가 선택한 손글씨 이미지를 전처리한 후
0~9 사이의 숫자를 예측하고 결과를 출력하는 프로그램
"""

import os
import numpy as np
import torch
import torch.nn as nn
import torch.nn.functional as F
from PIL import Image, ImageOps
from torchvision import transforms as T
from tkinter import Tk, filedialog

MODEL_PATH = "mnist_cnn_model.pth"

#모델 로드 및 평가모드 설정
class Net(nn.Module):
    def __init__(self):
        super().__init__()
        self.conv1 =nn.Conv2d(1, 10, kernel_size=5)
        self.conv2 =nn.Conv2d(10, 20, kernel_size=5)
        self.conv2_drop =nn.Dropout2d()
        self.fc1 =nn.Linear(320, 50)
        self.fc2 =nn.Linear(50, 10)

    def forward(self, x):
        x =F.relu(F.max_pool2d(self.conv1(x), 2))
        x =F.relu(F.max_pool2d(self.conv2_drop(self.conv2(x)), 2))
        x =x.view(-1, 320)
        x =F.relu(self.fc1(x))
        x =self.fc2(x)
        return F.log_softmax(x, dim=1)

model = Net()
model.load_state_dict(torch.load(MODEL_PATH, map_location="cpu"))
model.eval()

to_tensor=T.ToTensor()
normalize =T.Normalize((0.1307,), (0.3081,))

def preprocess(path):
    img = Image.open(path).convert("L")
    if np.asarray(img).mean() > 127:
        img = ImageOps.invert(img)
    img = img.resize((28, 28), Image.Resampling.LANCZOS)
    x = to_tensor(img)
    x = normalize(x)
    x = x.view(1, 1, 28, 28)
    return x

def predict(path):
    x = preprocess(path)
    with torch.no_grad():
        y = model(x)
        probs = torch.exp(y)
        pred = torch.argmax(probs, dim=1).item()
        conf = probs[0, pred].item()
    return pred, conf

def pick_and_run():
    root = Tk()
    root.withdraw()
    path = filedialog.askopenfilename(
        title="Select an image",
        filetypes=[("Image files", "*.png;*.jpg;*.jpeg;*.bmp")]
    )
    root.update()
    root.destroy()
    if not path or not os.path.exists(path):
        print("No file selected.")
        return
    pred, conf = predict(path)
    print(f"File: {os.path.basename(path)}")
    print(f"Predicted digit: {pred}")
    print(f"Confidence: {conf:.4f}")

if __name__ == "__main__":
    pick_and_run()