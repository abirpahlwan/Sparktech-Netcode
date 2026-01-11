using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class SimpleNetworkJoin : MonoBehaviour
{
    // Player One
    public void JoinPlayerOne()
    {
        NetworkManager.Singleton.StartHost();
    }

    // Player Two
    public void JoinPlayerTwo()
    {
        NetworkManager.Singleton.StartClient();
    }
}
