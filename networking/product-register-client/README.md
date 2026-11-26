# Product Register Client

Windows Forms client that registers electrical products (name, voltage and current) by posting JSON to a PHP API.

- Serialises the form into JSON with Newtonsoft.Json
- Sends it with `HttpClient` to `http://localhost:80/elementsRegister.php`
- Borderless, draggable window with a custom title bar

**Stack:** C#, .NET Framework 4.8, Windows Forms, HttpClient, Newtonsoft.Json

## Run it

1. Run a local PHP server (XAMPP works) with an `elementsRegister.php` endpoint that accepts the JSON body.
2. Open `RegisterProductApp.sln`, restore the NuGet packages and start the app.
