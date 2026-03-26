using System;
using System.IO;
using UnityEngine;

namespace Kira
{
    public class SecretsManager : MonoBehaviour
    {
        private string secretsFileName = "secrets.json";

        private void Start()
        {
            ReadSecrets();
        }

        public SecretsData ReadSecrets()
        {
            string path = Path.Combine(Application.dataPath, "Settings", secretsFileName);
            SecretsData secretsFound = Load(path);
            return secretsFound;
        }

        private SecretsData Load(string path)
        {
            SecretsData loadedData = null;

            if (File.Exists(path))
            {
                try
                {
                    string dataToLoad;

                    using (var stream = new FileStream(path, FileMode.Open))
                    {
                        using (var reader = new StreamReader(stream))
                        {
                            dataToLoad = reader.ReadToEnd();
                        }
                    }

                    loadedData = JsonUtility.FromJson<SecretsData>(dataToLoad);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error occured when trying to load data to file: {path}\n{e}");
                }
            }
            else
            {
                Debug.LogWarning($"no file in path: {path}");
            }

            return loadedData;
        }
    }
}