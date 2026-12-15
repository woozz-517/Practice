# 패키지 임포트
from PIL import Image
import torch
from torch.utils.data import Dataset
from torchvision import transforms
from matplotlib import pyplot as plt
import cv2
import albumentations
import albumentations.pytorch


# Albumentations 데이터세트 클래스
class AlbumentationsDataset(Dataset):
    """__init__ and __len__ functions are the same as in TorchvisionDataset"""
    def __init__(self, file_paths, labels, transform=None):
        self.file_paths = file_paths
        self.labels =labels
        self.transform= transform

    def __len__(self):
        return len(self.file_paths)

    def __getitem__(self, idx):
        label = self.labels[idx]
        file_path = self.file_paths[idx]

        # 이미지읽기
        image = cv2.imread(file_path)

        # BGR opencv이미지를RGB 이미지로변경
        image = cv2.cvtColor(image, cv2.COLOR_BGR2RGB)

        # 이미지변경수행
        if self.transform:
            augmented = self.transform(image=image)
            image = augmented['image']
        return image, label

# albumentations 이미지 변형 (사이즈 변경, 자르기, 90도 회전, 수평 뒤집기, 가우시안 노이즈)
albumentations_transform = albumentations.Compose([
    # ①크기변경
    albumentations.Resize(220, 220),               
    # ②랜덤자르기
    albumentations.RandomCrop(120, 120),           
    # ③90°단위회전(항상수행)
    albumentations.RandomRotate90(p=1),            
    # ④50% 확률로좌우반전
    albumentations.HorizontalFlip(),               
    # ⑤가우시안노이즈추가(항상수행)
    albumentations.GaussNoise(),                
    # ⑥PyTorch텐서로변환
    albumentations.pytorch.transforms.ToTensorV2() 
])

#AlbumentationsDataset 클래스 객체 생성
albumentations_dataset = AlbumentationsDataset(
    file_paths=['./data_ch3/cat_2.jpg',
                './cats_and_dogs_filtered/train/dogs/dog.310.jpg',
                './cats_and_dogs_filtered/train/dogs/dog.103.jpg',
                './cats_and_dogs_filtered/train/cats/cat.27.jpg'],
    labels=[0,1,1,0],
    transform=albumentations_transform,
)

# 랜덤으로 2번 변형 수행
for i in range(4):
    sample, _ = albumentations_dataset[i]

    plt.figure()
    plt.imshow(transforms.ToPILImage()(sample))
    plt.show()
