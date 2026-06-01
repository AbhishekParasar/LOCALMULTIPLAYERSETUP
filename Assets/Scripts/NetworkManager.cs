using UnityEngine;
using NativeWebSocket;
using TMPro;
using UnityEngine.SceneManagement;

public class NetworkManager : MonoBehaviour
{
    public static NetworkManager Instance;

    WebSocket websocket;

    [Header("Lobby UI")]
    public TMP_InputField nameInput;

    // Store player data
    public string playersData = "";
    public string totalPlayers = "";

    private void Awake()
    {
        Debug.Log("Awake Called");

        // Keep object alive
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);

            Debug.Log("NetworkManager Persistent");
        }
        else
        {
            Debug.Log("Duplicate NetworkManager Destroyed");

            Destroy(gameObject);
        }
    }

    async public void ConnectToServer()
    {
        Debug.Log("Connect Button Pressed");

        // Name required
        if (nameInput.text == "")
        {
            Debug.Log("Enter Name First");

            return;
        }

        Debug.Log("Player Name : " + nameInput.text);

        Debug.Log("Creating WebSocket");

        websocket =
            new WebSocket("ws://192.168.31.88:8000/ws");

        websocket.OnOpen += async () =>
        {
            Debug.Log("Connected To Server");

            Debug.Log("Sending Player Name");

            // Send player name
            await websocket.SendText(nameInput.text);

            Debug.Log("Loading GameScene");

            // Open Game Scene
            SceneManager.LoadScene("GameScene");
        };

        websocket.OnMessage += (bytes) =>
        {
            string message =
                System.Text.Encoding.UTF8.GetString(bytes);

            Debug.Log("Message Received : " + message);

            // Players List
            if (message.StartsWith("PLAYERS:"))
            {
                playersData =
                    message.Replace("PLAYERS:", "");

                Debug.Log("Players Data Updated");

                Debug.Log("Players : " + playersData);
            }

            // Total Players
            if (message.StartsWith("TOTAL:"))
            {
                totalPlayers =
                    message.Replace("TOTAL:", "");

                Debug.Log("Total Players Updated");

                Debug.Log("Total : " + totalPlayers);
            }

            // Match Found
            if (message == "match_found")
            {
                Debug.Log("MATCH FOUND");
            }
        };

        websocket.OnError += (e) =>
        {
            Debug.Log("WebSocket Error : " + e);
        };

        websocket.OnClose += (e) =>
        {
            Debug.Log("WebSocket Closed");
        };

        Debug.Log("Connecting To Server...");

        await websocket.Connect();
    }

    void Update()
    {
#if !UNITY_WEBGL || UNITY_EDITOR

        websocket?.DispatchMessageQueue();

#endif
    }

    private async void OnApplicationQuit()
    {
        Debug.Log("Application Quit");

        if (websocket != null)
        {
            Debug.Log("Closing WebSocket");

            await websocket.Close();
        }
    }
}