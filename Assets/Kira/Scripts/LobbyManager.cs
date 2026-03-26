using Discord.Sdk;
using UnityEngine;
using UnityEngine.UI;

namespace Kira
{
    public class LobbyManager : MonoBehaviour
    {
        [SerializeField]
        private Button createLobbyBtn;

        [SerializeField]
        private Button leaveLobbyBtn;

        [SerializeField]
        private int maxLobbySize = 4;

        private string lobbySecret;
        private ulong currentLobby;

        private RichPresence richPresence;
        private Client client;
    }

    internal class RichPresence
    {
    }
}