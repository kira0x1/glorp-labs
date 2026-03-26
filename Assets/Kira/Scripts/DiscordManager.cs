using Discord.Sdk;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kira
{
    public class DiscordManager : MonoBehaviour
    {
        [SerializeField]
        private Button loginButton;

        [SerializeField]
        private TextMeshProUGUI statusText;

        private Client client;
        private string codeVerifier;
        private SecretsData secretsData;

        private void Awake()
        {
            var secretsManager = FindAnyObjectByType<SecretsManager>(FindObjectsInactive.Exclude);
            secretsData = secretsManager.ReadSecrets();

            client = new Client();
            client.AddLogCallback(OnLog, LoggingSeverity.Error);
            client.SetStatusChangedCallback(OnStatusChanged);

            if (loginButton != null)
            {
                loginButton.onClick.AddListener(StartOAuthFlow);
            }
            else
            {
                Debug.LogError("login button is not set");
            }

            if (statusText != null)
            {
                statusText.text = "Ready to login!";
            }
            else
            {
                Debug.LogError("StatusText Ref is not set");
            }
        }

        private void OnDestroy()
        {
            client.Disconnect();
        }

        private void StartOAuthFlow()
        {
            var authVerifier = client.CreateAuthorizationCodeVerifier();
            codeVerifier = authVerifier.Verifier();

            var args = new AuthorizationArgs();
            args.SetClientId(secretsData.clientId);
            args.SetScopes(Client.GetDefaultPresenceScopes());
            args.SetCodeChallenge(authVerifier.Challenge());
            client.Authorize(args, OnAuthorizeResult);
        }

        private void OnAuthorizeResult(ClientResult result, string code, string redirectUri)
        {
            Debug.Log($"Authorization result: [{result.Error()}] [{code}] [{redirectUri}]");

            if (!result.Successful()) { return; }

            GetTokenFromCode(code, redirectUri);
        }

        private void ClientReady()
        {
            Debug.Log($"Friend Count: {client.GetRelationships().Length}");

            Activity activity = new Activity();
            activity.SetType(ActivityTypes.Playing);
            activity.SetState("Chatting with Glorp");
            activity.SetDetails("GlorpLvl: 24\n\nIncome: 67,000$");
            client.UpdateRichPresence(activity, (ClientResult result) =>
            {
                if (result.Successful())
                {
                    Debug.Log("Rich presence updated!!");
                }
                else
                {
                    Debug.LogError("Failed to update rich presence");
                }
            });
        }

        private void GetTokenFromCode(string code, string redirectUri)
        {
            client.GetToken(secretsData.clientId,
                code,
                codeVerifier,
                redirectUri,
                (result, token, refreshToken, tokenType, expiresIn, scopes) =>
                {
                    if (token != "")
                    {
                        OnRecievedToken(token);
                    }
                    else
                    {
                        OnRetrieveTokenFailed();
                    }
                });
        }

        private void OnRecievedToken(string token)
        {
            Debug.Log("Token Recieved: " + token);
            client.UpdateToken(AuthorizationTokenType.Bearer, token, (ClientResult result) => { client.Connect(); });
        }

        private void OnRetrieveTokenFailed()
        {
            statusText.text = "Failed to retrieve token";
        }

        private void OnLog(string message, LoggingSeverity severity)
        {
            Debug.Log($"Log: {severity} - {message}");
        }

        private void OnStatusChanged(Client.Status status, Client.Error error, int errorCode)
        {
            Debug.Log($"Status Changed: {status}");
            statusText.text = status.ToString();

            if (error != Client.Error.None)
            {
                Debug.LogError($"Error: {error}, code: {errorCode}");
            }

            if (status == Client.Status.Ready)
            {
                ClientReady();
            }
        }
    }
}