# Arduino Serial + Login

Windows Forms app with user accounts that reads data from an Arduino over the serial port and saves it to MySQL.

- Login and sign-up screens backed by a MySQL `tela_cadastro` table (parameterised queries)
- Picks a COM port, opens it at 9600 baud and reads what the Arduino sends
- Stores each reading (a product code) in the database

**Stack:** C#, .NET Framework 4.8, Windows Forms, `System.IO.Ports`, MySql.Data

## Run it

1. Create a local MySQL database named `arduino` with the `tela_cadastro` table. The connection string in the forms uses `root` with no password; change it for your setup.
2. Open `arduinoCommunication.sln` and let Visual Studio restore the NuGet packages.
3. Connect the Arduino, start the app, sign up, log in and choose the COM port.
