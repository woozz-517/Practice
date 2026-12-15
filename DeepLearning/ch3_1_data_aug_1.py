# 패키지 임포트
from PIL import Image
import torch
from torch.utils.data import Dataset
from torchvision import transforms
from matplotlib import pyplot as plt
import cv2

# Torchvision 데이터세트 클래스
class TorchvisionDataset(Dataset):
    def __init__(self, file_paths, labels, transform=None):
        self.file_paths = file_paths
        self.labels = labels
        self.transform = transform

    def __len__(self):
        return len(self.file_paths)

    def __getitem__(self, idx):
        label = self.labels[idx]
        file_path = self.file_paths[idx]
        # 이미지 읽기
        image = Image.open(file_path)
        # 이미지 변경 수행
        if self.transform:
            image = self.transform(image)
        return image, label

# Torchvision 이미지 변형 (사이즈 변경, 자르기, 수평 뒤집기)
torchvision_transform = transforms.Compose([
    transforms.Resize((220, 220)),
    transforms.RandomCrop(120),
    transforms.RandomHorizontalFlip(),
    transforms.ToTensor(),
])
# TorchvisionDataset 클래스 객체 생성
torchvision_dataset = TorchvisionDataset(
    file_paths=['./data_ch3/cat_2.jpg'],
    labels=[1],
    transform=torchvision_transform,
)

# 랜덤으로 2번 변형 수행
for i in range(2):
  sample, _= torchvision_dataset[0]
  plt.figure()
  plt.imshow(transforms.ToPILImage()(sample))
  plt.show()

# 위 반복문과 같은 코드
fig, ax = plt.subplots(1, 2, figsize=(8, 4))
for i in range(2):
    ax[i].imshow(transforms.ToPILImage()(torchvision_dataset[0][0]))
    ax[i].axis("off")
plt.show()


# -----------------------------------------
# 이미지 보기
# def cv_image_read(image_path):
#     print(image_path)
#     return cv2.imread(image_path)

# def show_image(cv_image):
#     rgb = cv2.cvtColor(cv_image, cv2.COLOR_BGR2RGB)
#     plt.figure()
#     plt.imshow(rgb)
#     plt.show()

# show_image(cv_image_read('./data_ch3/cat_2.jpg'))
#--------------------------------------------------
# img_tensor = torchvision_dataset[0][0] # 텐서 이미지 가져오기
# transform = transforms.ToPILImage() # 변환기 생성, ToPILImage 객체생성
# img_pil = transform(img_tensor) # PIL 이미지로 변환, 객체를 함수처럼 호출
