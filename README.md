# 💬 Twasl — v1.1.0

<p align="center">
  <img src="Screenshots/Start.png" alt="Twasl Dashboard" width="900">
</p>

<p align="center">
  <strong>Student Records & Management Desktop Application</strong>
  <br>
  <sub>Built with C# & Windows Forms</sub>
</p>

<p align="center">
  <a href="#-overview">Overview</a>
  •
  <a href="#-features">Features</a>
  •
  <a href="#-screenshots">Screenshots</a>
  •
  <a href="#-technology">Technology</a>
  •
  <a href="#-timeline">Timeline</a>
</p>

---

## 📌 Overview

**Twasl v1.1.0** is a Windows Forms desktop application for managing student records through a simple and interactive interface.

The application provides tools for adding, editing, deleting, searching, and displaying student information, with local text-file storage and a backup mechanism.

---

## ✨ Features

| | Feature | Description |
|---|---|---|
| 👨‍🎓 | **Student Management** | Add, edit, delete, and display student records. |
| 🔎 | **Search** | Search students by name or skills. |
| 💾 | **Local Storage** | Store student records in text files with a backup file. |
| 🗂️ | **List Views** | Display records using different `ListView` modes. |
| 🕒 | **Live Clock** | Display the current time through a Windows Forms Timer. |
| 👤 | **Student Details** | Display the selected student's information and image. |
| 👨‍⚕️ | **Doctor Info** | Dedicated interface for doctor information. |
| 👨‍💻 | **Developer Info** | Dedicated interface for developer information and links. |

---

## 🖼️ Screenshots

<details>
<summary><strong>🏠 Start</strong></summary>

<br>

<p align="center">
  <img src="Screenshots/Start.png" alt="Twasl Start" width="850">
</p>

</details>

<details>
<summary><strong>👨‍🎓 Student Management</strong></summary>

<br>

<p align="center">
  <img src="Screenshots/Student-Management.png" alt="Student Management" width="850">
</p>

</details>

<details>
<summary><strong>👨‍⚕️ Doctor Info</strong></summary>

<br>

<p align="center">
  <img src="Screenshots/Doctor-Info.png" alt="Doctor Information" width="850">
</p>

</details>

<details>
<summary><strong>👨‍💻 Developer Info</strong></summary>

<br>

<p align="center">
  <img src="Screenshots/Devloper-info.png" alt="Developer Information" width="850">
</p>

</details>

---

## ⚙️ Technology

| Technology | Used For |
|---|---|
| **C#** | Application development |
| **Windows Forms** | Desktop UI |
| **ListView** | Student records display |
| **Timer** | Live clock |
| **Text Files** | Local data storage |

---

## 📁 Project Structure

    Twasl-v1.1.0/
    ├── Properties/
    ├── Resources/
    ├── Screenshots/
    │   ├── Start.png
    │   ├── Student-Management.png
    │   ├── Doctor-Info.png
    │   └── Devloper-info.png
    │
    ├── Form1.cs
    ├── clsUI.cs
    ├── frmAboutDev.cs
    ├── frmAboutDr.cs
    ├── frmSplash.cs
    ├── Program.cs
    ├── App.config
    ├── Project_Student.csproj
    └── Project_Student.sln

---

## 📅 Timeline

**Started:** `2026/04/17`  
**Completed:** `2026/04/23`  
**Duration:** `7 Days`

---

## 📦 Version

**v1.1.0**

---

## 👨‍💻 Author

**Mohammed Abdullah Noman Qaid Mohammed**

---

<p align="center">
  <strong>💬 Twasl</strong>
  <br>
  <sub>Simple Interface • Practical Solution • C# WinForms</sub>
</p>
- ID
- Name
- Skills
- Gender
- Registration Date
- Student image

The displayed image changes according to the selected student's gender.

---

👨‍⚕️ Doctor Information

The application includes a dedicated interface for displaying information about the doctor.

---

👨‍💻 Developer Information

The application includes a dedicated developer information interface with external contact/social links.

The developer form contains links for WhatsApp, Telegram, Instagram, and LinkedIn.

---

🔄 Application Workflow

The main workflow of the application is centered around the student record:

Add → Display → Select → Edit / Delete → Search

1. Enter the student information.
2. Submit the record.
3. The record is added to the student list.
4. Select a student to display their details.
5. Edit or delete the selected record when required.
6. Search for a student using their name or skills.
7. Change the list presentation through the available view modes.

---

💾 Data Management

The application uses a lightweight local-file approach for storing student records.

Each record is stored using a separator-based text format containing:

ID # Name # Skills # Gender # Registration Date

The application reads the stored records when it starts and reconstructs them inside the "ListView".

When adding or modifying records, the corresponding backup file is also maintained.

---

🎨 User Interface

The application uses a Windows Forms interface built around:

- "ListView" for displaying student records.
- Input controls for entering student information.
- Gender selection.
- Skills selection.
- Registration date selection.
- Student details card.
- Search interface.
- View-mode selection.
- Action buttons for adding, editing, deleting, and restarting.
- Settings panel.
- Live clock.
- About Doctor and About Developer interfaces.

The project also contains a small UI helper class used for button and picture-box mouse interaction effects.

---

📸 Screenshots

<details>
<summary>🏠 Start — Dashboard</summary><br><p align="center">
  <img src="Screenshots/Start.png" alt="Twasl Dashboard" width="900">
</p></details><details>
<summary>👨‍🎓 Student Management</summary><br><p align="center">
  <img src="Screenshots/Student-Management.png" alt="Student Management" width="900">
</p></details><details>
<summary>👨‍⚕️ Doctor Information</summary><br><p align="center">
  <img src="Screenshots/Doctor-Info.png" alt="Doctor Information" width="900">
</p></details><details>
<summary>👨‍💻 Developer Information</summary><br><p align="center">
  <img src="Screenshots/Devloper-info.png" alt="Developer Information" width="900">
</p></details>---

🛠️ Technologies

Technology| Purpose
C#| Core programming language
.NET / Windows Forms| Desktop graphical interface
ListView| Student record presentation
Timer| Live clock updates
Text Files| Local student data storage
Visual Studio| Development environment

---

## 📁 Project Structure

    Twasl-v1.1.0/
    │
    ├── 📂 Properties/
    ├── 📂 Resources/
    ├── 📂 Screenshots/
    │   ├── Start.png
    │   ├── Student-Management.png
    │   ├── Doctor-Info.png
    │   └── Devloper-info.png
    │
    ├── Form1.cs
    ├── Form1.Designer.cs
    ├── Form1.resx
    │
    ├── frmAboutDev.cs
    ├── frmAboutDev.Designer.cs
    ├── frmAboutDev.resx
    │
    ├── frmAboutDr.cs
    ├── frmAboutDr.Designer.cs
    ├── frmAboutDr.resx
    │
    ├── frmSplash.cs
    ├── frmSplash.Designer.cs
    ├── frmSplash.resx
    │
    ├── clsUI.cs
    ├── Program.cs
    ├── App.config
    │
    ├── Project_Student.csproj
    └── Project_Student.sln
---

📅 Project Timeline

Milestone| Date
🚀 Start Date| 2026/04/17
🏁 Completion Date| 2026/04/23
⏱️ Duration| 7 Days
📦 Version| v1.1.0

---

🙏 Acknowledgments

Special thanks to Dr. Mohammed Abu-Hadhoud for his educational curriculum, guidance, and methodology throughout the learning journey.

---

👨‍💻 Author

Mohammed Abdullah Noman Qaid Mohammed

---

<p align="center">
  💬 <strong>Twasl v1.1.0</strong>
  <br>
  <sub>Built with C# & Windows Forms</sub>
</p>
