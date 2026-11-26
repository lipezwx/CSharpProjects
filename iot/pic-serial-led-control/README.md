# PIC Serial LED Control

A two-part project: a Windows Forms app on the PC and C firmware on a PIC microcontroller, talking over a serial (UART) link.

- The app lists the available COM ports and opens the chosen one at 9600 baud
- Buttons send short commands such as `[10]`, `[11]`, `[20]` and `[21]`
- The firmware reads each command up to `]` and sets the matching pin on PORTD (for example, `[11]` turns the LED on RD0 on, `[10]` turns it off)

| Folder | Contents |
| --- | --- |
| `app/` | Visual Studio solution for the PC interface |
| `firmware/` | mikroC PRO for PIC project: `acionamento_simples.c` and the compiled `.hex` |

**Stack:** C#, .NET Framework, Windows Forms, `System.IO.Ports`, mikroC for PIC

## Run it

1. Flash `firmware/acionamento_simples.hex` to the board (or rebuild it from `acionamento_simples.mcppi`).
2. Open `app/PROJETO_MICROCONTROLADOR_C#.sln`, start the app, pick the COM port and use the buttons.
