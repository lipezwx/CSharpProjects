<div align="center">

<img src="assets/icon.png" width="128" alt="CSharpLab icon">

# C# Projects

**Windows desktop apps in C#: IoT and industrial control, networking and productivity.**

![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)

</div>

Most of these projects come from the **Systems Development Technician** course at SENAI, where the software had to talk to real hardware: PLCs, PIC microcontrollers, Arduino boards and MQTT brokers. Each project has its own folder, solution file and README.

## 📂 Projects

### 🔌 IoT and industrial control

| Project | What it does | Highlights |
| --- | --- | --- |
| [PLC Modbus Panel](iot/plc-modbus-panel) | Controls a PLC from the PC | Modbus TCP, coil writes, live register reads |
| [PIC Serial LED Control](iot/pic-serial-led-control) | PC app plus PIC firmware | Custom serial protocol, C firmware with `.hex` |
| [Arduino Serial + Login](iot/arduino-serial-login) | Reads Arduino data into MySQL | Serial port, login and sign-up, MySQL |
| [Microcontroller User Admin](iot/microcontroller-user-admin) | Role-based access for a station | Admin and user roles, user CRUD, Excel export |
| [Serial Port Starter](iot/serial-port-starter) | Base template for the serial projects | Windows Forms starter |

### 🌐 Networking

| Project | What it does | Highlights |
| --- | --- | --- |
| [MQTT Chat](networking/mqtt-chat) | Chat over an MQTT broker | HiveMQ Cloud, TLS, publish and subscribe |
| [Product Register Client](networking/product-register-client) | Sends products to a PHP API | HttpClient, JSON |

### ⏱️ Desktop and productivity

| Project | What it does | Highlights |
| --- | --- | --- |
| [Pomodoro Timer](desktop/pomodoro-timer) | Focus timer | Work and break cycles, session count |

## 🗂️ Repository layout

```
CSharpProjects/
├── iot/
│   ├── plc-modbus-panel/
│   ├── pic-serial-led-control/   (app/ + firmware/)
│   ├── arduino-serial-login/
│   ├── microcontroller-user-admin/
│   └── serial-port-starter/
├── networking/
│   ├── mqtt-chat/
│   └── product-register-client/
└── desktop/
    └── pomodoro-timer/
```

## 🛠️ Building

All projects target .NET Framework (4.7.2 or 4.8) and run on Windows.

1. Install Visual Studio with the **.NET desktop development** workload.
2. Open the `.sln` file in the project's folder.
3. Visual Studio restores NuGet packages on the first build.

Build output (`bin/`, `obj/`) and NuGet `packages/` are not committed. Projects that need a local MySQL database, a PHP endpoint or an MQTT broker explain the setup in their own README.

---

<div align="center">
<sub>By <a href="https://github.com/lipezwx">Luiz Felipe S. Fernando</a></sub>
</div>
