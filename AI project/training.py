import tensorflow as tf
from tensorflow import keras
from tensorflow.keras import layers
from sklearn.utils.class_weight import compute_class_weight
import numpy as np
import matplotlib.pyplot as plt


# Image configuration
IMG_HEIGHT = 400
IMG_WIDTH = 826
BATCH_SIZE = 16
SEED = 42

# Load training data
train_data = keras.utils.image_dataset_from_directory(
    "Data/training",
    validation_split=0.2,
    subset="training",
    seed=SEED,
    image_size=(IMG_HEIGHT, IMG_WIDTH),
    batch_size=BATCH_SIZE,
    color_mode="rgb",
    class_names=["legit", "cheating"]
)

# Load validation data
val_data = keras.utils.image_dataset_from_directory(
    "Data/training",
    validation_split=0.2,
    subset="validation",
    seed=SEED,
    image_size=(IMG_HEIGHT, IMG_WIDTH),
    batch_size=BATCH_SIZE,
    color_mode="rgb",
    class_names=["legit", "cheating"]
)

print("Class labels:", train_data.class_names)

# Optimize data loading
AUTOTUNE = tf.data.AUTOTUNE

train_data = train_data.prefetch(AUTOTUNE)
val_data = val_data.prefetch(AUTOTUNE)

model = keras.Sequential([
    layers.Input(shape=(400, 826, 3)),

    # Normalize pixel values
    layers.Rescaling(1./255),

    # Convolution Block 1
    layers.Conv2D(32, (3, 3), padding="same", activation="relu"),
    layers.MaxPooling2D((2, 2)),

    # Convolution Block 2
    layers.Conv2D(64, (3, 3), padding="same", activation="relu"),
    layers.MaxPooling2D((2, 2)),

    # Convolution Block 3
    layers.Conv2D(128, (3, 3), padding="same", activation="relu"),
    layers.MaxPooling2D((2, 2)),

    # Convolution Block 4
    layers.Conv2D(256, (3, 3), padding="same", activation="relu"),
    # layers.MaxPooling2D((2, 2)),

    # Classification
    layers.GlobalAveragePooling2D(),
    layers.Dense(128, activation="relu"),
    layers.Dropout(0.5),

    # Output
    layers.Dense(1, activation="sigmoid")
])

model.summary()

model.compile(
    optimizer=keras.optimizers.Adam(learning_rate=0.0001),

    loss="binary_crossentropy",

    metrics=[
        "accuracy",
        keras.metrics.Precision(name="precision"),
        keras.metrics.Recall(name="recall"),
        keras.metrics.AUC(name="auc")
    ]
)

# Stop training if validation loss stops improving
early_stopping = keras.callbacks.EarlyStopping(
    monitor="val_loss",
    patience=8,
    restore_best_weights=True
)

# Reduce learning rate when progress slows
reduce_lr = keras.callbacks.ReduceLROnPlateau(
    monitor="val_loss",
    factor=0.5,
    patience=3,
    min_lr=0.000001
)

# Save the best-performing model
checkpoint = keras.callbacks.ModelCheckpoint(
    "best_xray_model.keras",
    monitor="val_loss",
    save_best_only=True
)

# Get training labels
y_train = np.concatenate([
    labels.numpy() for images, labels in train_data
])

# Calculate class weights
weights = compute_class_weight(
    class_weight="balanced",
    classes=np.array([0, 1]),
    y=y_train
)

class_weights = {
    0: weights[0],
    1: weights[1]
}

print("Class weights:", class_weights)

# Train
history = model.fit(
    train_data,
    validation_data=val_data,
    epochs=50,
    callbacks=[
        early_stopping,
        reduce_lr,
        checkpoint
    ],
    class_weight=class_weights
)

# Save learning curves
plt.figure(figsize=(12, 5))

plt.subplot(1, 2, 1)
plt.plot(history.history["accuracy"], label="Training")
plt.plot(history.history["val_accuracy"], label="Validation")
plt.title("Accuracy")
plt.xlabel("Epoch")
plt.legend()

plt.subplot(1, 2, 2)
plt.plot(history.history["loss"], label="Training")
plt.plot(history.history["val_loss"], label="Validation")
plt.title("Loss")
plt.xlabel("Epoch")
plt.legend()

plt.savefig("Results/learning_curves.png", dpi=300, bbox_inches="tight")