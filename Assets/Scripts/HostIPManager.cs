using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class HostIPManager : MonoBehaviour
{
    [Header("Input")]
    public TMP_InputField ipInputField;
    public TextMeshProUGUI statusText;

    [Header("Host Buttons")]
    public Transform hostButtonsParent;

    [Header("Network")]
    public ushort port = 7777;

    public void TryJoinHostFromInput()
    {
        if (ipInputField == null)
        {
            Debug.LogWarning("HostIPManager: ipInputField is not assigned.");
            return;
        }

        string inputAddress = ipInputField.text?.Trim();
        if (string.IsNullOrEmpty(inputAddress))
        {
            SetStatus("Please enter an IP address.");
            return;
        }

        if (!IsValidIPv4(inputAddress))
        {
            SetStatus($"Invalid IP address: {inputAddress}");
            return;
        }

        if (IsHostButtonPresent(inputAddress))
        {
            SetUnityTransportIPAddress(inputAddress, port);
            JoinClient();
        }
        else
        {
            SetStatus($"No host button found for {inputAddress}.");
        }
    }

    private bool IsHostButtonPresent(string address)
    {
        if (hostButtonsParent == null)
        {
            Debug.LogWarning("HostIPManager: hostButtonsParent is not assigned. Skipping host button search.");
            return false;
        }

        var buttons = hostButtonsParent.GetComponentsInChildren<Button>(true);
        foreach (var button in buttons)
        {
            var tmpText = button.GetComponentInChildren<TextMeshProUGUI>();
            if (tmpText != null && tmpText.text.Contains(address))
            {
                return true;
            }

            var uiText = button.GetComponentInChildren<Text>();
            if (uiText != null && uiText.text.Contains(address))
            {
                return true;
            }
        }

        return false;
    }

    private void SetUnityTransportIPAddress(string address, ushort port)
    {
        if (NetworkManager.Singleton == null)
        {
            Debug.LogWarning("HostIPManager: NetworkManager.Singleton is not available.");
            return;
        }

        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        if (transport == null)
        {
            Debug.LogWarning("HostIPManager: UnityTransport component not found on NetworkManager.");
            return;
        }

        transport.SetConnectionData(address, port);
        Debug.Log($"HostIPManager: connection address set to {address}:{port}");
    }

    private void JoinClient()
    {
        if (NetworkManager.Singleton == null)
        {
            Debug.LogWarning("HostIPManager: NetworkManager.Singleton is not available.");
            return;
        }

        NetworkManager.Singleton.StartClient();
        SetStatus("Joining host...");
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
        if (string.IsNullOrEmpty(ipString))
        {
            return false;
        }

        System.Net.IPAddress address;
        return System.Net.IPAddress.TryParse(ipString, out address) && address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork;
    }
}
