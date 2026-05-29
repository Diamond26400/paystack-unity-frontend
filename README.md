# Paystack Payment Gateway Integration (Unity Frontend Client)

A secure, transactional C# frontend implementation for Unity 6 designed to interface with a dedicated backend server to initialize and process payments through the Paystack API platform. This architecture offloads sensitive card-handling routines to a secure web overlay, ensuring absolute compliance with security standards while providing instant feedback states to the client game loop.

## ⚙️ Core Technical Architecture

The architecture relies on a decoupled client-server model to safeguard payment transactions:

* **Secure Payment Handshake:** Instead of storing API keys locally on the game client, the system triggers an asynchronous network request to a headless middleware server. This completely protects private secret hashes from client-side reverse engineering attempts.
* **Asynchronous Web Handlers:** Utilizes C# coroutines to execute network calls asynchronously, keeping the main Unity thread active and avoiding frame drops or UI freezing during server latency spikes.
* **Native Browser Redirection:** Upon successful gateway initialization, the engine decodes the secure server payload and triggers browser systems to hand off payment card inputs safely to the user's native device browser.
* **Dynamic Currency Scaling:** Integrates input sanitation validation routines, automatically mapping standard integer volumes into scaled sub-units (Kobo) to conform with absolute backend database ledger requirements.

## 🛠️ Implementation Details

* **Game Engine:** Unity 6
* **Language/Environment:** C# / VS Code
* **Data Protocol:** Structured JSON Payload Arrays
* **UI Delivery Subsystem:** TextMeshPro Input Fields & Status Display Document Engines

## 📡 Transaction State Flow

1. **User Input:** Player enters their email and desired deposit volume into the custom Canvas Input Fields.
2. **Gateway Request:** Client bundles inputs into a serializable model and issues a POST frame to the authorization endpoint.
3. **Redirection Layer:** The client parses the status verification boolean; if true, the engine safely redirects the player to the secure Paystack checkout portal.
4. **Permanent Synchronization:** Once payment is cleared via webhooks, the backend updates the permanent ledger database.
