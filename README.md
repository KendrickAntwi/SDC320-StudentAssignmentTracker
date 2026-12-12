# Project Name: Student Assignment Tracker

## Project Description
Student Assignment Tracker is a C# console app that helps a college student keep track of their courses and the quizzes and exams in each one. The user can add, view, update and delete courses and assignments, see what is due in the next 7 days, and check their current grade in every course. Everything is saved in a local SQLite database, so nothing is lost when the program closes. The app keeps running until the user types Q to quit.

## Project Tasks
- **Task 1: Plan the project**
  - Chose the Student Assignment Tracker idea and wrote the project proposal
  - Described how the user interacts with the app (menu, inputs, output)
- **Task 2: Design the classes**
  - Wrote the design document with the class layout and database tables
  - Planned the abstract class, interface, inheritance, composition and polymorphism
- **Task 3: Build the core features**
  - Built Assignment, Quiz, Exam, Course and the IGradable interface
  - Added constructors and access specifiers, with comments in the code
- **Task 4: Add the database**
  - Used SQLite to store courses and assignments
  - Added create, read, update and delete for both
- **Task 5: Test the application**
  - Tried bad dates, letters instead of numbers and wrong menu choices
  - Fixed bugs and made the grade numbers match across screens
- **Task 6: Finalize and submit**
  - Wrote the README and recorded the demo video
  - Tagged the final version on GitHub

## Project Skills Learned
- Object-oriented programming in C# (abstract classes, interfaces, inheritance, composition, polymorphism)
- Working with a SQLite database from C#
- Checking user input and handling errors
- Git and GitHub for version control
- Writing documentation and clear code comments

## Language Used
- **C#**: Used on .NET with the Microsoft.Data.Sqlite package for the database.

## Development Process Used
- **Weekly, step by step**: Built the project in stages over five weeks. Each week added something new (design, OOP concepts, then the database), and the final week was for fixing problems and polishing.

## How to Run
1. Install the [.NET SDK](https://dotnet.microsoft.com/download).
2. Clone this repository.
3. Open a terminal in the project folder and run `dotnet run`.

## Demo Video
[Watch the demo on YouTube](https://youtu.be/2FrpqO8surw)

## Link to Project
[Student Assignment Tracker Repository](https://github.com/KendrickAntwi/StudentAssignmentTracker)
