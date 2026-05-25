using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;


public class UIManager : MonoBehaviour
{
    [Header(" Panels ")]
    [SerializeField] private GameObject connPannel;
    [SerializeField] private GameObject waitPannel;
    [SerializeField] private GameObject gamePannel;
    [SerializeField] private GameObject winPannel;
    [SerializeField] private GameObject losePannel;
    [SerializeField] private TextMeshProUGUI IPAddress;

    [Header("Network")]
    [SerializeField] private TMP_InputField hostIpInputField;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private ushort hostPort = 7777;


    void Start()
{
    ShowConnPannel();
    hostIpInputField.gameObject.SetActive(false); // Oculto al inicio
    GameStateManager.onGameStateChanged += GameStateChangedCallback;
}

    public string GetLocalIPAddress()
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());
        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                IPAddress.text = ip.ToString();
                return ip.ToString();
            }
        }
        throw new System.Exception("No network adapters with an IPv4 address in the system!");
    }

private bool TryGetHostIPAddress(out string hostIp, bool requireInput = false)
{
    hostIp = null;
    if (hostIpInputField != null)
    {
        string input = hostIpInputField.text?.Trim();
        if (!string.IsNullOrEmpty(input))
        {
            if (IsValidIPv4(input))
            {
                hostIp = input;
                return true;
            }
            SetStatus($"Invalid IP address: {input}");
            return false;
        }
    }

    // Si se requiere input (cliente), no continuar
    if (requireInput)
    {
        SetStatus("Enter the host IP address to join.");
        return false;
    }

    try
    {
        hostIp = GetLocalIPAddress();
        return true;
    }
    catch
    {
        return false;
    }
}
    private UnityTransport GetUnityTransport()
    {
        if (NetworkManager.Singleton == null)
        {
            return null;
        }

        return NetworkManager.Singleton.GetComponent<UnityTransport>();
    }

    private void SetTransportConnectionData(string address, ushort port)
    {
        var transport = GetUnityTransport();
        if (transport == null)
        {
            Debug.LogWarning("UnityTransport component not found on NetworkManager.");
            return;
        }

        transport.SetConnectionData(address, port);
        Debug.Log($"Transport connection data set to {address}:{port}");
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
        Debug.Log(message);
    }

    private bool IsValidIPv4(string ipString)
    {
        if (string.IsNullOrWhiteSpace(ipString))
        {
            return false;
        }

        if (System.Net.IPAddress.TryParse(ipString, out var address))
        {
            return address.AddressFamily == AddressFamily.InterNetwork || address.AddressFamily == AddressFamily.InterNetworkV6;
        }

        // Allow hostnames like localhost or computer names if no numeric IP is provided.
        return System.Text.RegularExpressions.Regex.IsMatch(ipString, @"^[a-zA-Z0-9\-\.]+$");
    }

    private void GameStateChangedCallback(GameStateManager.State s) {
    switch (s) {
        case GameStateManager.State.Game:
            ShowGamePannel();
            break;
       case GameStateManager.State.Win:
           ShowWinPanel();
           break;
       case GameStateManager.State.Lose:
           ShowLosePanel();
           break;
        }
    }


   private void ShowWinPanel() {
       winPannel.SetActive(true);
   }


   private void ShowLosePanel() {
       losePannel.SetActive(true);
   }


   public void NextButtonCallback() {
       SceneManager.LoadScene(SceneManager.GetActiveScene().name);
       NetworkManager.Singleton.Shutdown();
   }



    public void OnDestroy() {
    GameStateManager.onGameStateChanged -= GameStateChangedCallback;
    }


    private void showPannels(bool c, bool w, bool g)
    {
        connPannel.SetActive(c);
        waitPannel.SetActive(w);
        gamePannel.SetActive(g);
    }

    private void ShowConnPannel()
    {
        showPannels(true, false, false);
    }

    private void ShowWaitPannel()
    {
        showPannels(false, true, false);
    }
    private void ShowGamePannel()
    {
        showPannels(false, false, true);
    }

    public void HostButtonCallback()
    {
        if (!TryGetHostIPAddress(out string hostIp, requireInput: false))
    {
        SetStatus("Unable to determine host IP address.");
        return;
    }

        SetTransportConnectionData(hostIp, hostPort);
        NetworkManager.Singleton.StartHost();
        SetStatus($"Hosting on {hostIp}:{hostPort}");
        ShowWaitPannel();
    }

    public void ClientButtonCallback()
{    if (!hostIpInputField.gameObject.activeSelf)
    {
        hostIpInputField.gameObject.SetActive(true);
        hostIpInputField.ActivateInputField();
        SetStatus("Enter the host IP address, then press Join.");
        return;
    }

    if (!TryGetHostIPAddress(out string hostIp, requireInput: true))
    {
        return;
    }

    SetTransportConnectionData(hostIp, hostPort);
    NetworkManager.Singleton.StartClient();
    SetStatus($"Joining host {hostIp}:{hostPort}...");
    ShowWaitPannel();
}
}

