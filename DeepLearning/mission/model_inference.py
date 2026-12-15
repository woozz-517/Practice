import torch
import torch.nn as nn
from torchvision import models
from PIL import Image
import torchvision.transforms as transforms

class MODEL(nn.Module):
    def __init__(self, num_classes=2):
        super().__init__()
        self.network =models.resnet18(pretrained=True)
        self.classifier = nn.Sequential(
        nn.Dropout(),
        nn.Linear(1000, num_classes),
        nn.Sigmoid()
        )

    def forward(self, x):
        x = self.network(x)
        return self.classifier(x)

 # 이미지 크기 변경 + 텐서 변환 전처리 정의
def get_transform(img_width=224, img_height=224):
    return transforms.Compose([
        transforms.Resize((img_width, img_height)),
        transforms.ToTensor()
        ])

# 모델 생성 후 학습된 가중치 로드 및 평가 모드 설정
def load_model(model_path, num_classes=2):
    model = MODEL(num_classes=num_classes)
    model.load_state_dict(torch.load(model_path, map_location="cpu"))
    model.eval()
    return model

# OpenCV 이미지를 입력받아 전처리 후 모델에 넣어 추론 결과를 반환하는 함수
def inference_image(opencv_image, transform_info, model):
    image = Image.fromarray(opencv_image)
    image_tensor = transform_info(image)
    image_tensor = image_tensor.unsqueeze(0)
    
    with torch.no_grad():
        result = model(image_tensor)

    return result