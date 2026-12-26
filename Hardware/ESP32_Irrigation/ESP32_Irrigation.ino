// AgriYield 2050 - physical irrigation model (storyboard step 5)
// The Unity VR app calls   GET http://<esp32-ip>/irrigation?state=on   or   ...state=off
//
// Wiring (suggested):
//   GPIO 26 -> relay IN (small water pump for the model paddy tray)
//   GPIO 2  -> on-board LED (shows irrigation state)

#include <WiFi.h>
#include <WebServer.h>

const char* WIFI_SSID = "YOUR_WIFI_NAME";
const char* WIFI_PASS = "YOUR_WIFI_PASSWORD";

const int PUMP_RELAY_PIN = 26;
const int LED_PIN = 2;

WebServer server(80);

void handleIrrigation() {
  String state = server.arg("state");
  bool on = (state == "on");
  digitalWrite(PUMP_RELAY_PIN, on ? HIGH : LOW);
  digitalWrite(LED_PIN, on ? HIGH : LOW);
  server.send(200, "text/plain", on ? "IRRIGATION ON" : "IRRIGATION OFF");
}

void setup() {
  Serial.begin(115200);
  pinMode(PUMP_RELAY_PIN, OUTPUT);
  pinMode(LED_PIN, OUTPUT);
  digitalWrite(PUMP_RELAY_PIN, LOW);
  digitalWrite(LED_PIN, LOW);

  WiFi.begin(WIFI_SSID, WIFI_PASS);
  Serial.print("Connecting");
  while (WiFi.status() != WL_CONNECTED) {
    delay(400);
    Serial.print(".");
  }
  Serial.println();
  Serial.print("ESP32 IP address (put this in IoTBridge > Host in Unity): ");
  Serial.println(WiFi.localIP());

  server.on("/irrigation", handleIrrigation);
  server.begin();
}

void loop() {
  server.handleClient();
}
