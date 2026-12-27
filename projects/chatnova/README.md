# ChatNova

Native Windows chat app. Team project by four UET Lahore students for the OOP and database courses.

Built with C#, .NET Framework 4.7.2, WinForms (Guna.UI2), SQL Server, ADO.NET, BCrypt.Net and NAudio.

## Run it
1. Run `FinalDatabaseFolder/Complete_Database_Setup.sql`, then `Triggers_And_Automation.sql`, in SQL Server.
2. Set your server name in `FinalDatabaseFolder/DatabaseConnection.cs`.
3. Open `ChatNova.slnx` in Visual Studio, restore NuGet packages and run.

## Known limitation
The message encryption key in `helpers/EncryptionHelper.cs` is a hard-coded demo value. Load it from protected configuration before any real use.
