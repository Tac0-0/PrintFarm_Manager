# ASP.NET Core Identity homework

Uses .NET 8 / EF Core 8.0.17, following the class HospitalManager example.

- User has a Guid key, first and last names, and a one-to-many relationship to PrintJob.
- Existing jobs retain a nullable UserId. Signed-in users are recorded when creating jobs; anonymous creation remains available, matching the existing public CRUD workflow. Authorization of CRUD is not part of this homework.
- The migration adds seven Identity tables and the nullable PrintJobs.UserId foreign key. User deletion is restricted at the database level.
- Login and logout use Identity cookies. No registration screen or fixed password is included.

## Apply and verify (Visual Studio)

Set PrintFarm_Manager as startup project and Data_PrintFarm_Manager as the Package Manager Console default project. Run:

```powershell
Update-Database
```

The migration is already included; do not run Add-Migration again for it. To verify the model matches the migration, use EF CLI `dotnet ef migrations has-pending-model-changes --project Data_PrintFarm_Manager --startup-project PrintFarm_Manager`.

In SQL Server Management Studio, refresh your database Tables and run:

```sql
SELECT name FROM sys.tables WHERE name LIKE 'AspNet%' ORDER BY name;
SELECT name FROM sys.foreign_keys WHERE name = 'FK_PrintJobs_AspNetUsers_UserId';
```

Expect seven AspNet tables and one foreign key.

## Optional local login test

After updating the database, run from the solution directory:

```powershell
dotnet user-secrets init --project PrintFarm_Manager
dotnet user-secrets set "TestUser:Username" "testuser" --project PrintFarm_Manager
dotnet user-secrets set "TestUser:Password" "<choose a strong password>" --project PrintFarm_Manager
dotnet run --project PrintFarm_Manager
```

Use a real strong password in place of the placeholder. The development-only startup code creates the account if it does not exist. Open /Account/Login, test invalid and valid passwords, create a print job while signed in, and verify its UserId is populated. Remove the TestUser settings when finished; this does not remove the account from your database.
