// Name: Kendrick Antwi
// Date: 2026-11-29
// Purpose: Handles SQLite database creation, schema initialization, realistic seed data,
//          and full CRUD operations for Courses and Assignments in assignment_tracker.db.

using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace StudentAssignmentTracker
{
    public class DatabaseHelper
    {
        // Access specifier: private readonly field encapsulates the database connection string
        // so external classes cannot alter the database path directly.
        private readonly string _connectionString;

        // Constructor: initializes the SQLite connection string and ensures tables and seed data exist.
        public DatabaseHelper(string dbFileName = "assignment_tracker.db")
        {
            _connectionString = $"Data Source={dbFileName}";
            InitializeDatabase();
        }

        private SqliteConnection CreateConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // Enable SQLite foreign key enforcement so ON DELETE CASCADE works properly.
            using var pragmaCmd = connection.CreateCommand();
            pragmaCmd.CommandText = "PRAGMA foreign_keys = ON;";
            pragmaCmd.ExecuteNonQuery();

            return connection;
        }

        private void InitializeDatabase()
        {
            using var connection = CreateConnection();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Courses (
                        CourseId INTEGER PRIMARY KEY AUTOINCREMENT,
                        CourseCode TEXT NOT NULL,
                        CourseName TEXT NOT NULL,
                        Instructor TEXT NOT NULL,
                        Credits INTEGER NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Assignments (
                        AssignmentId INTEGER PRIMARY KEY AUTOINCREMENT,
                        CourseId INTEGER NOT NULL,
                        Title TEXT NOT NULL,
                        AssignmentType TEXT NOT NULL,
                        DueDate TEXT NOT NULL,
                        PointsAvailable REAL NOT NULL,
                        PointsObtained REAL NOT NULL,
                        IsCompleted INTEGER NOT NULL,
                        QuestionCount INTEGER NULL,
                        TopicsCovered TEXT NULL,
                        FOREIGN KEY (CourseId) REFERENCES Courses(CourseId) ON DELETE CASCADE
                    );";
                cmd.ExecuteNonQuery();
            }

            SeedInitialDataIfEmpty(connection);
        }

        private void SeedInitialDataIfEmpty(SqliteConnection connection)
        {
            using var countCmd = connection.CreateCommand();
            countCmd.CommandText = "SELECT COUNT(*) FROM Courses;";
            long count = (long)(countCmd.ExecuteScalar() ?? 0L);

            if (count > 0)
            {
                return;
            }

            // Realistic starter courses and assignments
            int sdc320Id = InsertCourseInternal(connection, "SDC320", "Object-Oriented Programming", "Dr. Mensah", 3);
            InsertAssignmentInternal(connection, new Quiz(0, sdc320Id, "Abstraction & Interfaces Quiz", DateTime.Today.AddDays(-2), 20, 10, 19, true));
            InsertAssignmentInternal(connection, new Exam(0, sdc320Id, "Midterm OOP Exam", DateTime.Today.AddDays(4), 100, "Abstraction, Inheritance, Polymorphism, SQLite", 0, false));

            int cmsc135Id = InsertCourseInternal(connection, "CMSC135", "Computer Networking", "Prof. Boateng", 3);
            InsertAssignmentInternal(connection, new Quiz(0, cmsc135Id, "TCP SYN & DNS Probing Quiz", DateTime.Today.AddDays(2), 25, 12, 23, true));
            InsertAssignmentInternal(connection, new Exam(0, cmsc135Id, "Network Security Practical Exam", DateTime.Today.AddDays(6), 80, "Packet Analysis, Firewalls, Routing", 0, false));
        }

        // ==================== CREATE ====================

        public int AddCourse(Course course)
        {
            using var connection = CreateConnection();
            int newId = InsertCourseInternal(connection, course.CourseCode, course.CourseName, course.Instructor, course.Credits);
            course.CourseId = newId;
            return newId;
        }

        private int InsertCourseInternal(SqliteConnection connection, string code, string name, string instructor, int credits)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Courses (CourseCode, CourseName, Instructor, Credits)
                VALUES ($code, $name, $instructor, $credits);
                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$code", code);
            cmd.Parameters.AddWithValue("$name", name);
            cmd.Parameters.AddWithValue("$instructor", instructor);
            cmd.Parameters.AddWithValue("$credits", credits);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int AddAssignment(Assignment assignment)
        {
            using var connection = CreateConnection();
            int newId = InsertAssignmentInternal(connection, assignment);
            assignment.AssignmentId = newId;
            return newId;
        }

        private int InsertAssignmentInternal(SqliteConnection connection, Assignment assignment)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Assignments
                    (CourseId, Title, AssignmentType, DueDate, PointsAvailable, PointsObtained, IsCompleted, QuestionCount, TopicsCovered)
                VALUES
                    ($courseId, $title, $type, $dueDate, $available, $obtained, $completed, $questionCount, $topicsCovered);
                SELECT last_insert_rowid();";

            cmd.Parameters.AddWithValue("$courseId", assignment.CourseId);
            cmd.Parameters.AddWithValue("$title", assignment.Title);
            cmd.Parameters.AddWithValue("$type", assignment.GetAssignmentType());
            cmd.Parameters.AddWithValue("$dueDate", assignment.DueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("$available", assignment.PointsAvailable);
            cmd.Parameters.AddWithValue("$obtained", assignment.PointsObtained);
            cmd.Parameters.AddWithValue("$completed", assignment.IsCompleted ? 1 : 0);

            if (assignment is Quiz quiz)
            {
                cmd.Parameters.AddWithValue("$questionCount", quiz.QuestionCount);
                cmd.Parameters.AddWithValue("$topicsCovered", DBNull.Value);
            }
            else if (assignment is Exam exam)
            {
                cmd.Parameters.AddWithValue("$questionCount", DBNull.Value);
                cmd.Parameters.AddWithValue("$topicsCovered", exam.TopicsCovered);
            }
            else
            {
                cmd.Parameters.AddWithValue("$questionCount", DBNull.Value);
                cmd.Parameters.AddWithValue("$topicsCovered", DBNull.Value);
            }

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // ==================== READ ====================

        public List<Course> GetAllCoursesWithAssignments()
        {
            var courses = new List<Course>();
            using var connection = CreateConnection();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT CourseId, CourseCode, CourseName, Instructor, Credits FROM Courses ORDER BY CourseId;";
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var course = new Course(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        reader.GetInt32(4));
                    courses.Add(course);
                }
            }

            foreach (var course in courses)
            {
                course.Assignments = GetAssignmentsByCourseId(connection, course.CourseId);
            }

            return courses;
        }

        public Course? GetCourseById(int courseId)
        {
            using var connection = CreateConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT CourseId, CourseCode, CourseName, Instructor, Credits FROM Courses WHERE CourseId = $id;";
            cmd.Parameters.AddWithValue("$id", courseId);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            var course = new Course(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt32(4));

            reader.Close();
            course.Assignments = GetAssignmentsByCourseId(connection, course.CourseId);
            return course;
        }

        private List<Assignment> GetAssignmentsByCourseId(SqliteConnection connection, int courseId)
        {
            var list = new List<Assignment>();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT AssignmentId, CourseId, Title, AssignmentType, DueDate, PointsAvailable, PointsObtained, IsCompleted, QuestionCount, TopicsCovered
                FROM Assignments
                WHERE CourseId = $courseId
                ORDER BY DueDate ASC;";
            cmd.Parameters.AddWithValue("$courseId", courseId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                int cId = reader.GetInt32(1);
                string title = reader.GetString(2);
                string type = reader.GetString(3);
                DateTime dueDate = DateTime.ParseExact(reader.GetString(4), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                double available = reader.GetDouble(5);
                double obtained = reader.GetDouble(6);
                bool completed = reader.GetInt32(7) == 1;

                // Polymorphism: instantiate concrete Quiz or Exam subclasses based on stored AssignmentType.
                if (string.Equals(type, "Quiz", StringComparison.OrdinalIgnoreCase))
                {
                    int questionCount = reader.IsDBNull(8) ? 0 : reader.GetInt32(8);
                    list.Add(new Quiz(id, cId, title, dueDate, available, questionCount, obtained, completed));
                }
                else
                {
                    string topics = reader.IsDBNull(9) ? "General" : reader.GetString(9);
                    list.Add(new Exam(id, cId, title, dueDate, available, topics, obtained, completed));
                }
            }

            return list;
        }

        // ==================== UPDATE ====================

        public bool UpdateCourse(int courseId, string courseCode, string courseName, string instructor, int credits)
        {
            using var connection = CreateConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE Courses
                SET CourseCode = $code,
                    CourseName = $name,
                    Instructor = $instructor,
                    Credits = $credits
                WHERE CourseId = $id;";
            cmd.Parameters.AddWithValue("$code", courseCode);
            cmd.Parameters.AddWithValue("$name", courseName);
            cmd.Parameters.AddWithValue("$instructor", instructor);
            cmd.Parameters.AddWithValue("$credits", credits);
            cmd.Parameters.AddWithValue("$id", courseId);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateAssignmentProgress(int assignmentId, double pointsObtained, bool isCompleted, DateTime newDueDate)
        {
            using var connection = CreateConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                UPDATE Assignments
                SET PointsObtained = $obtained,
                    IsCompleted = $completed,
                    DueDate = $dueDate
                WHERE AssignmentId = $id;";
            cmd.Parameters.AddWithValue("$obtained", pointsObtained);
            cmd.Parameters.AddWithValue("$completed", isCompleted ? 1 : 0);
            cmd.Parameters.AddWithValue("$dueDate", newDueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("$id", assignmentId);

            return cmd.ExecuteNonQuery() > 0;
        }

        // ==================== DELETE ====================

        public bool DeleteAssignment(int assignmentId)
        {
            using var connection = CreateConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Assignments WHERE AssignmentId = $id;";
            cmd.Parameters.AddWithValue("$id", assignmentId);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteCourse(int courseId)
        {
            using var connection = CreateConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Courses WHERE CourseId = $id;";
            cmd.Parameters.AddWithValue("$id", courseId);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}