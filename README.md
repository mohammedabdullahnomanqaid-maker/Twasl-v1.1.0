💬 Twasl — v1.1.0

<p align="center">
  <img src="Screenshots/Start.png" alt="Twasl Dashboard" width="900">
</p><h3 align="center">Student Records & Management System</h3><p align="center">
  A desktop application built with C# and Windows Forms for managing student records through a simple and interactive interface.
</p>---

📋 Table of Contents

- "Overview" (#-overview)
- "Key Features" (#-key-features)
- "Application Workflow" (#-application-workflow)
- "Data Management" (#-data-management)
- "User Interface" (#-user-interface)
- "Screenshots" (#-screenshots)
- "Technologies" (#-technologies)
- "Project Structure" (#-project-structure)
- "Project Timeline" (#-project-timeline)
- "Version" (#-version)
- "Acknowledgments" (#-acknowledgments)
- "Author" (#-author)

---

📌 Overview

Twasl v1.1.0 is a desktop student management application developed using C# and Windows Forms.

The application provides an interface for adding, viewing, searching, editing, and deleting student records while displaying the selected student's information in a dedicated details area.

Student records are stored locally in a text file, with a backup copy maintained by the application.

The project also includes additional interfaces for viewing information about the doctor and developer.

---

✨ Key Features

👨‍🎓 Student Management

The application provides the following student record operations:

- Add new student records.
- Edit existing student records.
- Delete selected student records.
- Display the number of registered students.
- Display selected student information.

Student records include:

- ID
- Name
- Skills
- Gender
- Registration Date

These fields are stored and displayed through the application's student management interface.

---

🔎 Student Search

The application provides a search function that searches student records using:

- Student Name
- Skills

The matching records are then displayed in the student list.

---

🗂️ Multiple List Views

The student list can be displayed using different "ListView" modes:

- Details
- List
- Tile
- Small Icons
- Large Icons

The view can be changed through the available view selection control.

---

💾 Local Data Storage

Student information is stored locally using text files.

The application uses:

- "Stuent.text" for the main student data.
- "Backup_Stuent.text" for the backup copy.

When records are saved or updated, the backup file is also updated.

---

🕒 Live Clock

The main interface includes a live clock that is updated using a Windows Forms Timer.

The displayed time is refreshed periodically while the application is running.

---

👤 Student Details Card

When a student is selected, the application displays the student's information in the details area, including:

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

📁 Project Structure

Twasl-v1.1.0/
│
├── Properties/
│
├── Resources/
│
├── Screenshots/
│   ├── Devloper-info.png
│   ├── Doctor-Info.png
│   ├── Start.png
│   └── Student-Management.png
│
├── App.config
├── Form1.Designer.cs
├── Form1.cs
├── Form1.resx
│
├── Program.cs
├── Project_Student.csproj
├── Project_Student.sln
│
├── clsUI.cs
│
├── frmAboutDev.Designer.cs
├── frmAboutDev.cs
├── frmAboutDev.resx
│
├── frmAboutDr.Designer.cs
├── frmAboutDr.cs
├── frmAboutDr.resx
│
├── frmSplash.Designer.cs
├── frmSplash.cs
├── frmSplash.resx
│
├── Universityico.ico
├── fromSplash.ico
└── README.md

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
