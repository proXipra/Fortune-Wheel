# 🎡 Fortune Wheel

A modular and extensible **fortune wheel system** built with Unity.

This project demonstrates clean architecture principles, probability-driven game logic, decoupled data management, and tween-based animation control.

The goal is not just to spin a wheel, but to showcase **scalable system design** for casual / meta game mechanics.

---

## 🎮 Core Gameplay

The player triggers a spin via UI input.  
The system selects a result using a weighted probability algorithm, then animates the wheel to land precisely on the calculated slice.

The outcome is deterministic once calculated (animation does not affect the result).

---

## 🛠️ Technical Highlights

- 🎯 Deterministic spin result (logic separated from animation)  
- 🎲 Weighted random selection system  
- 🧩 Modular slice architecture  
- 🎨 Data-driven theme system  
- ✨ Tween-based animation with DOTween  
- 🔍 Clear separation of View and Logic layers  

---

## 🧠 Architecture & Design Decisions

### 1️⃣ Logic First, Animation Second

The result is calculated **before** the spin animation begins.  

This ensures:
- Predictable behavior  
- Easier debugging  
- Server-authoritative compatibility (for multiplayer or backend-driven rewards)

---

### 2️⃣ Weighted Random System

Each slice has a configurable weight value.

The system:
- Calculates total weight  
- Generates a random value within range  
- Iterates cumulatively to determine the winning slice  

This allows dynamic probability balancing without modifying core logic.

---

### 3️⃣ ScriptableObject-Based Data Design

Game data (slice definitions, themes, visual settings) is stored using ScriptableObjects.

Benefits:
- Designer-friendly workflow  
- Easy balancing  
- Runtime safety  
- Clear separation between data and logic  

---

### 4️⃣ Modular Slice Structure

Each slice is represented by its own view component:

- Handles visuals  
- Handles highlight state  
- Does not contain business logic  

This keeps responsibilities clean and scalable.

---

### 5️⃣ DOTween for Animation Layer

Animation is handled via DOTween to ensure:

- Smooth easing control  
- Readable tween sequences  
- Maintainable animation timing  
- Decoupling from Update-based rotation logic  

---

## 🖼️ Screenshots

![16-9_Screenshot](https://github.com/user-attachments/assets/a1d5193c-03a6-4ad5-8f1c-76f31ed2dc20)  
![4-3_Screenshot](https://github.com/user-attachments/assets/01b024a5-4ed8-4033-9f48-eff0ceeaf85c)  
![20-9_Screenshot](https://github.com/user-attachments/assets/9df756f5-7b99-4ba2-a368-fba48d417015)

---

## 🚀 How to Run

1. Clone the repository  
2. Open via Unity Hub  
3. Load the main scene  
4. Press Play  

---

## 📦 Dependencies

- DOTween (Tween-based animation framework)

---

## 📄 Purpose

This project was developed as a technical showcase to demonstrate:

- Clean architecture thinking  
- Probability system implementation  
- Data-driven design  
- Scalable casual game mechanic structure  
