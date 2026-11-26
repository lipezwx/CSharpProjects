# Microcontroller User Admin

Desktop interface for a microcontroller station with role-based access. Admins manage the users allowed to operate the station; regular users log in to use it.

- Login for two roles (admin and user) checked against MySQL, with an account status check
- Admin screen to create, edit and list users (name, login, birth date, gender, level, status)
- Exports the user list to Excel with EPPlus

**Stack:** C#, .NET Framework 4.8, Windows Forms, MySql.Data, EPPlus

## Run it

1. Create a local MySQL database `user_db` with the `admin_login` and `usuarios_login` tables. The connection string uses `root` with no password at `127.0.0.1`.
2. Open `Projeto_Microcontrolador.sln` and restore the NuGet packages.
3. If the MySql.Data reference is missing, install the `MySql.Data` NuGet package.
