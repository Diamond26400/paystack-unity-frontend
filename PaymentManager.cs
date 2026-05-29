using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using static UnityEngine.Audio.ProcessorInstance;

public class PaymentManager : MonoBehaviour
{
    [Header("API Configuration")]
    [Tooltip("Your Dev Tunnel URL (for testing) or Railway URL (for production)")]
    public string apiBaseUrl = "https://YOUR_DEV_TUNNEL_URL.devtunnels.ms";
    [System.Serializable]
    private class StatusResponse
    {
        public string status;
    }
    // 1. The Data we send to Express
    [System.Serializable]
    private class PaymentRequest
    {
        public string email;
        public int amount;
    }

    // 2. The Data Express sends back
    [System.Serializable]
    private class PaymentResponse
    {
        public string status;
        public string checkout_url;
        public string reference;
    }


    [Header("Test Transaction Data")]
    public string testEmail = "testplayer@example.com";
    public int testAmountKobo = 500000; // 5000 NGN

    /// <summary>
    /// Parameterless wrapper method for the Unity UI Button to call
    /// </summary>
    public void UIButton_BuyGame()
    {
        // Calls our actual architecture using the test data defined above
        InitiateCheckout(testEmail, testAmountKobo);
    }
    /// <summary>
    /// Call this method from your UI Buy Button
    /// </summary>
    public void InitiateCheckout(string playerEmail, int costInKobo)
    {
        Debug.Log("Starting transaction...");
        StartCoroutine(PostPaymentRequest(playerEmail, costInKobo));
    }
    [Header("Game Reward Events")]
    [Tooltip("Drag UI elements here to hide the paywall or show a success screen")]
    public UnityEngine.Events.UnityEvent OnGameUnlocked;

 
    private void UnlockFullGame()
    {
        // 1. Save the purchase state to the device
        PlayerPrefs.SetInt("AethelsLight_Unlocked", 1);
        PlayerPrefs.Save();

        // 2. Fire the Unity Event to update the UI instantly
        if (OnGameUnlocked != null)
        {
            OnGameUnlocked.Invoke();
        }

        Debug.Log("🛡️ Aethel's Light Full Version Unlocked Successfully!");
    }
    private IEnumerator PostPaymentRequest(string email, int amount)
    {
        string url = $"{apiBaseUrl}/api/payments/pay";

        // Package the data into JSON
        PaymentRequest requestData = new PaymentRequest { email = email, amount = amount };
        string jsonData = JsonUtility.ToJson(requestData);

        // Setup the UnityWebRequest
        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            // Fire the request!
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Server Error: {request.error}\nDetails: {request.downloadHandler.text}");
            }
            else
            {
                Debug.Log($"Success! Server replied: {request.downloadHandler.text}");

                // Unpack the JSON response
                PaymentResponse response = JsonUtility.FromJson<PaymentResponse>(request.downloadHandler.text);

                // Open the player's web browser to the Paystack checkout!
                Application.OpenURL(response.checkout_url);

                // START THE POLLING LOOP HERE! (After 'response' actually exists)
                StartCoroutine(PollPaymentStatus(response.reference));

                Debug.Log($"Keep an eye on reference: {response.reference}");
            }
        }
    
} private IEnumerator PollPaymentStatus(string reference)
    {
        string url = $"{apiBaseUrl}/api/payments/status/{reference}";
        bool isPaid = false;
        int maxAttempts = 60; // 3 minutes total
        int attempts = 0;

        Debug.Log($"Waiting for player to complete payment for {reference}...");

        while (!isPaid && attempts < maxAttempts)
        {
            yield return new WaitForSeconds(3f); // Wait 3 seconds
            attempts++;

            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    StatusResponse res = JsonUtility.FromJson<StatusResponse>(request.downloadHandler.text);

                    if (res.status == "success")
                    {
                        Debug.Log("✅ PAYMENT CONFIRMED! Unlock the game/items here!");
                        isPaid = true;
                        if (res.status == "success")
                        {
                            Debug.Log("✅ PAYMENT CONFIRMED!");
                            isPaid = true;

                            // Execute the unlock sequence
                            UnlockFullGame();
                        }
                    }
                    else if (res.status == "failed" || res.status == "abandoned")
                    {
                        Debug.Log("❌ Payment failed or was canceled.");
                        break;
                    }
                }
            }
        }

        if (!isPaid) Debug.Log("⏱️ Payment polling timed out.");
    }
}