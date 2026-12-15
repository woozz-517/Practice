from torchvision import datasets

test_dataset = datasets.MNIST(root='./data', train=False, download=True)
img, label = test_dataset[0]
print(type(img), ',   ', label)

img.show()


# for i in range(10):
#     _, label = test_dataset[i]
#     print(label)