#  AI Smart To-Do Application

An intelligent task management web application built using **ASP.NET Core MVC** integrated with a **Local AI (Hugging Face - TinyLlama)** to automatically prioritize tasks based on urgency and importance.

---

 Screenshots

##<img width="1891" height="868" alt="AIToDoListApp1" src="https://github.com/user-attachments/assets/ac94da6e-cae7-43ca-aec1-6ab7d183c149" />

<br></br>
<img width="1782" height="868" alt="AIToDoList2" src="https://github.com/user-attachments/assets/ec0de5af-e03a-477d-b8ea-a15aa111e2a9" />

<br></br>
<img width="1851" height="874" alt="AIToDoList3" src="https://github.com/user-attachments/assets/e1416360-578c-48f0-b6dc-a08644db40bf" />


---


##  Features

*  Create, Edit, Delete tasks (Full CRUD)
*  AI-based task prioritization (High / Medium / Low)
*  Date & Time-based scheduling
*  Smart priority using:

  * Deadline urgency
  * Keyword importance (e.g., hospital, exam, interview)
*  Modern UI (Sky + White theme)
*  Sorted tasks (Priority + Due Date)
*  Fast local AI (no API cost)

---

##  How It Works

1. User creates a task with title, description, and due date.
2. ASP.NET MVC sends task data to local AI server (`ai_server.py`).
3. AI evaluates:

   * Urgency (based on due date)
   * Importance (keywords like hospital, deadline, etc.)
4. AI returns priority.
5. Task is saved in SQL Server with assigned priority.
6. Tasks are displayed in sorted order.

---

## 🏗️ Tech Stack

* **Frontend:** HTML, CSS, Bootstrap
* **Backend:** ASP.NET Core MVC (.NET 6)
* **Database:** SQL Server
* **AI:** Hugging Face Transformers (TinyLlama)
* **API:** Flask (Python)
* **ORM:** Entity Framework Core
* **Version Control:** Git

---

##  Project Structure

AIToDoListApp/
│── Controllers/
│   └── TaskController.cs
│
│── Models/
│   ├── TodoTask.cs
│   └── ApplicationDbContext.cs
│
│── Views/
│   └── Task/
│       ├── Index.cshtml
│       ├── Create.cshtml
│       ├── Edit.cshtml
│       └── Delete.cshtml
│
│── Services/
│   └── LocalAIService.cs
│
│── wwwroot/
│
│── appsettings.json
│── Program.cs

---

##  Setup Instructions

### 1. Clone Repository

```bash
git clone https://github.com/your-username/AIToDoList.git
cd AIToDoList
```

---

### 2️. Setup Database

Update `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=AITodoDB;Trusted_Connection=True;"
}
```

Run migrations:

```bash
Add-Migration InitialCreate
Update-Database
```

---

### 3️. Run AI Server (Python)

Install dependencies:

```bash
pip install flask transformers torch
```

Run server:

```bash
python ai_server.py
```

Runs on:

```
http://127.0.0.1:5000
```

---

### 4️. Run ASP.NET Application

```bash
dotnet run
```

Open browser:

```
https://localhost:xxxx/Task
```

---

## Sample API Request

```json
{
  "title": "Go to Hospital",
  "description": "Doctor appointment",
  "due": "2026-04-22"
}
```

---

## Key Highlights

* Hybrid AI system (Rule-based + LLM)
* No external API cost (runs locally)
* Clean UI with modern design
* Real-world problem solving
* Production-ready architecture

---


## 🔮 Future Enhancements

*  Reminder system (notifications)
*  Dashboard analytics
*  Search & filter tasks
*  Dark mode
*  Personalized AI learning

---

## Author

**Nikhil Choukikar**
.NET Developer | AI Enthusiast

---

## ⭐ If you like this project

Give it a star ⭐ on GitHub!
