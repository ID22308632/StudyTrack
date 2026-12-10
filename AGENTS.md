# StudyTrack Project Rules

StudyTrack is a university project for CMPE424 Desktop Application Development: a Windows Forms desktop app written in C# with .NET 8 and SQLite using Microsoft.Data.Sqlite.

## Code and architecture

- The developer is a beginner with C#. Write clean, simple, well-commented code.
- Use a layered structure: Models, Data (repositories), Services (business logic), Forms (UI), and Helpers.
- Never put SQL inside forms. Keep SQL in the Data layer repositories.
- Never put business logic inside forms. Keep business logic in the Services layer.
- Use parameterized SQL queries only.
- Create forms with the Windows Forms Designer, including .Designer.cs files, so they can be edited visually in Visual Studio.

## Task scope and reporting

- Do not do more than the user asks in each prompt.
- After each task, state exactly which files were created or changed.
- After each task, explain how to run and test the changes. If a task only changes documentation, say that no application run or tests are needed.
