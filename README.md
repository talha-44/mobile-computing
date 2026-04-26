# Mobile Computing Assessment 25/26

# 📱 Career Coach App – Mobile Computing Assessment (6G6Z0014)

## 👨‍💻 Author
Muhammad Talha Shakeel - Student ID (22519458)

---

## 📌 App Overview

Career Coach is a cross-platform mobile application built using .NET MAUI.  
It helps students identify skill gaps, improve their CV, and move towards their target career through personalised insights, job matching, and learning resources.

The app combines CV analysis, real-world job data, and mobile device hardware to provide an intelligent and interactive learning experience.

---

## 🎯 Purpose

The purpose of this app is to:
- Help users understand what skills they currently have
- Identify missing skills for their desired career
- Provide learning resources to improve those skills
- Show real-world job opportunities nearby
- Guide users step-by-step towards becoming job-ready

---

## 🚀 Key Features

### 🔐 User Authentication
- Register and login system
- Personalised user experience
- Secure profile storage

### 📊 Dashboard
- Displays:
  - Skill readiness progress
  - Skill gaps
  - Time estimation
  - CV insights
  - Next step guidance
- Acts as the central hub of the app

### 📄 CV Scanner & Analysis
- Analyse CV via:
  - Camera (OCR)
  - Text input
  - File upload (.txt)
- Extracts:
  - Skills
  - Strengths
  - Missing skills
  - Education and experience
- Provides intelligent recommendations

### 📷 OCR (Camera Feature)
- Uses device camera to capture CV
- Extracts text using OCR
- Feeds extracted text into CV analysis system

### 📍 Nearby Jobs (Live Data)
- Uses GPS location or manual input
- Retrieves real job listings via Adzuna API
- Calculates:
  - Match score
  - Missing skills per job
  - Distance from user

### 📚 Learning Hub
- Displays learning resources based on missing skills
- Allows:
  - Mark skill as “In Progress”
  - Mark skill as “Completed”
- Helps track user development

### 🛠 Skills Tracking
- Tracks skill progress:
  - Not Started
  - In Progress
  - Completed
- Automatically updated from CV analysis

### ⚙️ Settings
- Dark mode toggle
- Text size adjustment (accessibility)
- Change password
- App preferences

### ❓ Help Page
- Provides instructions on how to use the app
- Improves usability and accessibility

### 🔓 Logout
- Accessible globally via navigation bar
- Allows switching between users

---

## 📱 Mobile Hardware Features Used

This app uses multiple mobile hardware features:

- 📷 Camera (CV scanning)
- 🧠 OCR (text extraction from images)
- 📍 GPS / Location services (job search)
- 🔊 Text-to-Speech (reads analysis results)
- 📳 Vibration (feedback after CV analysis)

These features enhance interactivity and provide a real mobile experience.

---

## 🧠 How the App Works (User Flow)

1. User logs in / registers
2. Dashboard displays profile and progress
3. User scans CV (text/file/camera)
4. App analyses CV and detects skills
5. Missing skills are identified
6. Nearby jobs are fetched based on role/location
7. App calculates job match score
8. Learning Hub provides resources for missing skills
9. User improves skills and tracks progress

---

## ▶️ How to Run

1. Open solution in Visual Studio 2022+
2. Restore NuGet packages
3. Set Android or Windows as startup target
4. Run the application

---

## ⚠️ Validation and Error Handling

The app includes:
- Input validation (login, registration, onboarding)
- Error messages for missing or invalid input
- API error handling (job search failures)
- File type validation for CV upload
- Camera permission handling
- OCR fallback messages if text cannot be extracted

---

## ♿ Accessibility Features

- Dark mode support
- Adjustable text size
- Clear UI layout with readable fonts
- Text-to-speech for CV analysis
- Consistent navigation and structure

---

## 🧱 Technologies Used

- .NET MAUI (.NET 9)
- C#
- XAML (UI design)
- MVVM Architecture
- Adzuna API (job data)
- Plugin.Maui.OCR (OCR functionality)

---

## 📦 Deployment

The app has been tested on:
- Android emulator / physical device
- Windows machine

Core functionality works across platforms, with hardware features (camera, GPS) primarily demonstrated on Android devices.

---

## 📌 Future Improvements

- Support for PDF and Word CV uploads
- Improved OCR accuracy and formatting
- AI-based skill recommendations
- Save learning progress to cloud
- Push notifications for job updates
- UI animations and further polish

---

## 📖 Notes for Marker

- The app demonstrates all required criteria:
  - UI/UX design using XAML
  - Mobile hardware integration
  - Strong functionality and navigation
  - Validation and error handling
  - Code structure using MVVM

- Please refer to the screencast for full demonstration of:
  - Features
  - Hardware usage
  - Validation
  - App flow

---

## ✅ Summary

This application provides a complete career guidance system by combining:
- CV analysis
- Real job data
- Skill tracking
- Learning resources

It demonstrates both technical implementation and real-world usefulness.
