import os

# 현재 파일 기준 cats_and_dogs_filtered 경로 설정
BASE_DIR = os.path.dirname(os.path.abspath(__file__)) #현재 실행 중인 파이썬 파일의 절대경로에서 폴더 경로
PATH = os.path.join(BASE_DIR, "cats_and_dogs_filtered", "validation")

# 고양이, 강아지 폴더 경로
validation_cats_dir = os.path.join(PATH, "cats")
validation_dogs_dir = os.path.join(PATH, "dogs")

# 고양이 이미지 파일 목록 불러오기
# validation_cats_dir 경로의 모든 파일들에 대해 파일명을 fname에 넣고 validation_cats_dir경로명과 join해서
# 경로 내 모든 파일들의 파일명을 포함한 전체 경로명으로 리스트를 만듬
list_of_test_cats_images = [
    os.path.join(validation_cats_dir, fname) for fname in os.listdir(validation_cats_dir) 
]

# 강아지 이미지 파일 목록 불러오기
# validation_dogss_dir 경로의 모든 파일들에 대해 파일명을 fname에 넣고 validation_dogs_dir경로명과 join해서
# 경로 내 모든 파일들의 파일명을 포함한 전체 경로명으로 리스트를 만듬
list_of_test_dogs_images = [
    os.path.join(validation_dogs_dir, fname) for fname in os.listdir(validation_dogs_dir)
]

# 두 리스트 합치기
list_of_test_images = list_of_test_cats_images + list_of_test_dogs_images

# 확인용 출력
print(f"Number of cat images: {len(list_of_test_cats_images)}")
print(f"Number of dog images: {len(list_of_test_dogs_images)}")
print(f"Total validation images: {len(list_of_test_images)}")

from PIL import Image
import cv2
import numpy as np
import matplotlib.pyplot as plt

#라벨맵 로딩 함수
def load_label_map(textFile):
    return np.loadtxt(textFile, str, delimiter='\t')

#이미지 읽는 함수
#cv2.imread()는 NumPy 배열을 반환 (BGR 순서)
def cv_image_read(image_path):
    print(image_path)
    return cv2.imread(image_path)

#이미지 보여주는 함수
#BGR 순서 numpy 배열인 이미지 데이터를
#RGB 순서 Numpy 배열로 변환해 출력
def show_image(cv_image):
    rgb = cv2.cvtColor(cv_image, cv2.COLOR_BGR2RGB)
    plt.figure()
    plt.imshow(rgb)
    plt.show()

# 이미지 보여주는 함수 실습
# show_image(cv_image_read(list_of_test_images[10]))
# show_image(cv_image_read(list_of_test_images[501]))

#이미지를 분류 모델로 추론한 결과를 텍스트로 보여주는 함수
# inference_result는 모델 추론 결과
def print_result(inference_result, class_map):
    class_text = class_map[np.argmax(inference_result)]
    print(inference_result)
    print(class_text)

#이미지를 분류 모델로 추론해 결과를 반환하는 함수
def inference_image(opencv_image, transform_info, model):
    image = Image.fromarray(opencv_image)
    image_tensor = transform_info(image)
    print(image_tensor.shape)
    image_tensor = image_tensor.unsqueeze(0)
    print(image_tensor.shape)
    result = model(image_tensor)
    return result

import os
import torch
import torch.nn as nn
from torchvision import models
import torchvision.transforms as transforms
from PIL import Image
import cv2
import numpy as np

class MODEL(nn.Module):
    def __init__(self, num_classes=2):
        super().__init__()
        self.network = models.resnet18(pretrained=True)
        self.classifier = nn.Sequential(
            nn.Dropout(),
            nn.Linear(1000, num_classes),
            nn.Sigmoid()
        )

    def forward(self, x):
        x = self.network(x)
        return self.classifier(x)

def test_main(image_path):

    model = MODEL(num_classes=2)
    model.load_state_dict(torch.load("PyTorch_Classification_Model.pt", map_location="cpu"))
    model.eval()

    # 이미지 전처리 정의
    img_width, img_height = 224, 224
    transform_info = transforms.Compose([
        transforms.Resize((img_width, img_height)),
        transforms.ToTensor()
    ])

    # 라벨 파일 로딩
    label_path = os.path.join(os.path.dirname(__file__), "label_map.txt")
    class_map = load_label_map(label_path)
    num_classes = len(class_map)

    # 이미지 읽기
    opencv_image = cv2.imdecode(
        np.fromfile(image_path, dtype=np.uint8),
        cv2.IMREAD_COLOR)
    if opencv_image is None:
        raise FileNotFoundError(f"Image not found: {image_path}")

    # 추론 수행
    inference_result = inference_image(opencv_image, transform_info, model)
    inference_result = inference_result.detach().numpy()

    # 결과 출력 및 이미지 표시
    print_result(inference_result, class_map)
    show_image(opencv_image)


image_path = list_of_test_images[10]
test_main(image_path)

image_path = list_of_test_images[501]
test_main(image_path)

# --------- 파일 선택 → 추론 실행 ---------
def  test_pick_image_file():
    import tkinter as tk
    from tkinter import filedialog

    root = tk.Tk()
    root.withdraw()  # 창 숨김
    path = filedialog.askopenfilename(
        title="이미지 파일 선택",
        filetypes=[
            ("Image files", "*.jpg;*.jpeg;*.png;*.bmp;*.webp"),
            ("All files", "*.*"),
        ]
    )
    root.update()
    root.destroy()
    return path

if __name__ == "__main__":
    sel_path = test_pick_image_file()
    if sel_path:
        print(f"Selected: {sel_path}")
        test_main(sel_path)
    else:
        print("선택된 파일이 없습니다.")
