#Driving & Vehicle License Department (DVLD) System

This is a desktop application I built using C#, Windows Forms, ADO.NET, and SQL Server. The goal of this project is to manage the daily operations of a driving license department, from registering people and scheduling tests to issuing, renewing, and detaining driving licenses.
I structured the project using a 3-Tier Architecture to keep the code clean and organized:
• Presentation Layer: Windows Forms and reusable User Controls.
• Business Logic Layer: Handles all the rules, validations, and entities.
• Data Access Layer: Connects to SQL Server using ADO.NET and SQL queries

• Layer: Connects to SQL Server using ADO.NET and SQL queries.

Main Features

• People & Users Management: Add, edit, delete, and filter records for people and system users, with login authentication.
• License Applications: Manage requests for new local driving licenses across different license classes.
• Sequential Tests: Applicants must pass three tests in order (Vision Test -> Written Test -> Street Test). The system handles test appointments, rescheduling, and retake fees.
• License Services:
• Issue first-time local driving licenses.
• Renew expired licenses.
• Issue replacements for lost or damaged licenses.
• Issue international driving licenses for active Class 3 drivers.

• and international licenses belonging to a specific person.
Technologies Used
• C# (.NET Framework)
• Windows Forms (WinForms)
• ADO.NET
• Microsoft SQL Server

How to Run the Project
• Download the code: Clone this repository or download it as a ZIP file.
• Setup the database:
• Open SQL Server Management Studio (SSMS).
• Run the DVLD_Database.sql file included in this repository to create the database and tables.
• Update the connection string:
• Open clsDataAccessSettings.cs in the Data Access project.
• Make sure the ConnectionString matches your local SQL Server name (e.g., Server=.;Database=DVLD;Integrated Security=True;).
• Run the app: Open the .sln file in Visual Studio and press F5 to start
