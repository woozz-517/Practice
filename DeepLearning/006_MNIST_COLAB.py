"""
MNIST 손글씨 숫자 인식 프로그램

Google Colab에서 학습한 MNIST 모델을 불러와
사용자가 선택한 손글씨 이미지를 전처리한 뒤
0~9 사이의 숫자를 예측하고 신뢰도를 출력한다.
"""

#다운받은 모델을 이용해 직접 작성한 손글씨로 추론합니다
import os
import numpy as np
import torch
import torch.nn as nn
from PIL import Image, ImageOps
from torchvision import transforms as T
from tkinter import Tk, filedialog

MODEL_PATH = "mnist_model.pth"

model = nn.Sequential(
    nn.Linear(784, 128),
    nn.ReLU(),
    nn.Linear(128, 64),
    nn.ReLU(),
    nn.Linear(64, 10),
    nn.LogSoftmax(dim=1)
)
model.load_state_dict(torch.load(MODEL_PATH, map_location="cpu"))
model.eval()

to_tensor = T.ToTensor()
normalize = T.Normalize((0.1307,), (0.3081,))

def preprocess(path):
    img = Image.open(path).convert("L")
    if np.asarray(img).mean() > 127:
        img = ImageOps.invert(img)
    img = img.resize((28, 28), Image.Resampling.LANCZOS)
    x = to_tensor(img)
    x = normalize(x)
    x = x.view(1, -1)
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
