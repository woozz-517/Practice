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