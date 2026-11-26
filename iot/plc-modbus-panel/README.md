# PLC Modbus Panel

Windows Forms panel that connects to a PLC over **Modbus TCP** and drives it from the PC. Built during the SENAI Systems Development course with the school's IoT training bench.

- Connects to the PLC by IP address on port 502
- Turns outputs on and off with `WriteSingleCoil` (coils 0, 11, 12 and 13)
- Reads holding register 100 on a timer and shows the live value

**Stack:** C#, .NET Framework 4.8, Windows Forms, EasyModbus

## Run it

1. Open `InteraçãoIOT.sln` in Visual Studio.
2. Add the EasyModbus reference (NuGet package `EasyModbusTCP`) if Visual Studio can't find `EasyModbus.dll`.
3. Start the app, type the PLC's IP address and click **Conectar**.
