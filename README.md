# Mobile Computing Assessment 25/26

# 📱 Career Coach App – Mobile Computing Assessment (6G6Z0014)

## 👨‍💻 Author
Muhammad Talha Shakeel  
Student ID: 22519458

---

## 📌 App Overview

Career Coach is a cross-platform mobile application built using **.NET MAUI**.

It is designed to help university students and early-career users understand their current skills, improve employability, and progress toward a chosen career path through personalised recommendations, CV analysis, skill tracking, nearby job matching, and learning resources.

The app combines **mobile hardware features**, **real-world job data**, and **local intelligent analysis** to create an interactive career development assistant.

---

## 🎯 Purpose

The purpose of this app is to:

- Help users identify the skills they already have
- Detect missing skills for their chosen target role
- Recommend learning resources for improvement
- Analyse CV content using multiple input methods
- Show nearby real job opportunities
- Help users become more job-ready step by step

---

# 🚀 Main Features

---

## 🔐 1. User Authentication

Users can create an account and log in securely.

### Includes:

- Register new account
- Login existing account
- Local account storage
- Persistent user session
- Logout from navigation menu

Each user has their own saved profile and progress.

---

## 👋 2. Onboarding / Personal Setup

When users first begin, they complete onboarding.

### Users enter:

- Full name
- Study year
- Target career role
- Weekly learning hours available

### Purpose:

This personalises:

- Dashboard insights
- Job matching
- Skill recommendations
- Roadmap guidance

Users can revisit onboarding later to update goals.

---

## 📊 3. Dashboard

The dashboard is the central hub of the application.

### Displays:

- Skill readiness percentage
- Skills completed / in progress
- Missing skill focus
- CV summary
- Job search summary
- Recommended next step
- Estimated weekly roadmap progress

### Navigation Cards:

Users can tap dashboard sections to jump directly to:

- Skills page
- CV Scanner
- Nearby Jobs
- Learning Hub
- Settings

---

## 📄 4. CV Scanner & Analysis

Users can analyse their CV using three methods:

### Input Methods:

- 📷 Camera photo (OCR)
- 📄 Upload `.txt` file
- ⌨️ Paste CV text manually

### Analysis Detects:

- Study level
- Degree subject
- Education summary
- Work experience summary
- Technical skills
- Strength areas
- Missing skills
- Personal recommendations

### Results are used to improve:

- Dashboard
- Skills tracking
- Job match scoring

---

## 📷 5. Camera + OCR Feature

The app uses device camera hardware.

### Process:

1. User captures CV image
2. OCR extracts readable text
3. Text is analysed automatically

### Includes error handling:

- Camera permission denied
- Poor image quality
- No readable text detected

---

## 🛠 6. Skills Tracking System

The app creates and tracks personalised skills.

### Skill Status Levels:

- Not Started
- In Progress
- Completed

### Confidence Levels:

Users can rate confidence from **1 to 5**.

### Additional Tracking:

Each skill also includes:

- Estimated hours to improve
- Suggested learning content
- Progress updates

Skills are automatically generated from:

- Target role
- CV analysis
- Existing profile data

---

## 📚 7. Learning Hub

The Learning Hub recommends resources for missing or weak skills.

### Examples:

- C#
- Python
- SQL
- Git / GitHub
- APIs
- Cloud
- AI / Machine Learning
- Cyber Security
- Frontend / Backend skills

### Users can:

- Open resources
- Continue learning
- Mark skills complete
- Improve readiness score

---

## 📍 8. Nearby Jobs (Live API Data)

The app retrieves real job vacancies using the **Adzuna API**.

### Search Options:

- Use GPS location
- Enter city manually

### Results include:

- Job title
- Company
- Salary
- Distance from user
- Match percentage
- Missing skills
- Why it matches profile

### Smart Matching Uses:

- User target role
- CV skills
- Saved skills
- Confidence levels
- Distance proximity

---

## ⚙️ 9. Settings Page

Users can customise the app.

### Features:

- Dark mode toggle
- Text size selection:
  - Small
  - Medium
  - Large
- Change password
- View current logged-in user

---

## ❓ 10. Help Page

The help page explains how to use all app features.

### Includes guidance for:

- Profile setup
- CV scanner
- Skills page
- Nearby jobs
- Learning Hub
- Dashboard navigation
- Accessibility settings

---

# 📱 Mobile Hardware Features Used

This project uses real mobile device features:

## 📷 Camera

Used for capturing CV photos.

## 📍 GPS / Location

Used to detect city and nearby jobs.

## 🔊 Text-to-Speech

Reads out CV completion messages.

## 📳 Vibration

Feedback after CV analysis and actions.

## 📁 File Picker

Used to upload CV text files.

These features help meet mobile computing requirements.

---

# 🧠 User Flow

1. Register or log in
2. Complete onboarding
3. Dashboard loads personalised profile
4. Scan CV using text / file / camera
5. Skills are detected automatically
6. Missing skills identified
7. Search nearby jobs
8. Compare job fit
9. Learn missing skills
10. Update progress and become job-ready

---

# ⚠️ Validation & Error Handling

The app includes robust validation.

## Examples:

### Authentication:

- Empty fields blocked
- Duplicate email prevented
- Invalid password checks

### Onboarding:

- Missing fields prevented
- Hours must be valid

### CV Scanner:

- Empty text blocked
- Wrong file types blocked
- Camera permissions checked
- OCR failure handled

### Nearby Jobs:

- Missing city blocked
- Missing role blocked
- API failure handled gracefully

### Settings:

- Password mismatch detection
- Incorrect current password handling

---

# ♿ Accessibility Features

The app includes:

- Dark mode
- Adjustable font sizes
- Clear readable layouts
- Text-to-speech support
- Vibration feedback
- Consistent navigation
- High contrast colours

---

# 🧱 Technologies Used

- .NET MAUI (.NET 9)
- C#
- XAML
- MVVM Architecture
- CommunityToolkit.MVVM
- Adzuna Jobs API
- Plugin.Maui.OCR
- Preferences Storage
- JSON Local Storage

---

# 📦 Platforms Tested

Tested on:

- Windows desktop
- Android emulator
- Android physical device (recommended for hardware demo)

---

# 📌 Future Improvements

Possible future upgrades:

- PDF CV upload
- Word document upload
- Cloud sync accounts
- Push notifications
- AI chatbot career coach
- Better OCR formatting
- CV score percentage
- Interview question generator
- Better animations

---

# 📖 Notes for Marker

This application demonstrates the required mobile computing criteria:

## UI / UX

- Professional multi-page interface
- Responsive layouts
- XAML styling

## Functionality

- Authentication
- CV analysis
- Job search
- Skill tracking
- Settings system

## Hardware Usage

- Camera
- OCR
- GPS
- Vibration
- Text-to-Speech

## Code Quality

- MVVM architecture
- Separation of concerns
- Services + ViewModels
- Reusable components

---

# ▶️ How to Run

1. Open solution in Visual Studio 2022+
2. Restore NuGet packages
3. Select Android or Windows target
4. Run project

---

# ✅ Final Summary

Career Coach is a complete employability assistant for students.

It combines:

- CV analysis
- Skill gap detection
- Real nearby jobs
- Learning recommendations
- Progress tracking
- Mobile hardware integration

The project demonstrates both strong technical implementation and real-world usefulness.
