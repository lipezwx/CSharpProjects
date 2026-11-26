# MQTT Chat

A small chat client for Windows that sends and receives messages through an **MQTT** broker (HiveMQ Cloud over TLS).

- Connects to the broker on port 8883 with TLS 1.2
- Subscribes to `chat/chat_1` and shows incoming messages as they arrive
- Publishes what you type to the same topic
- Borderless window with rounded corners and a custom title bar

**Stack:** C#, .NET Framework 4.7.2, Windows Forms, M2Mqtt

## Run it

The broker address and login are read from environment variables, so no credentials live in the code:

```powershell
setx MQTT_HOST "your-cluster.s1.eu.hivemq.cloud"
setx MQTT_USER "your-username"
setx MQTT_PASS "your-password"
```

Then open `MQTT_Chat.sln`, restore the NuGet packages and start the app.
