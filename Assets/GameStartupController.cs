using System.Collections;
using UnityEngine;

public class GameStartupController : MonoBehaviour
{
    public static GameStartupController instance;

    [Header("Backend (optional; null = auto-resolved demo/production config)")]
    [SerializeField] private BackendConfig backendConfig;

    private IScoreBackend Backend => BackendProvider.ForConfig(backendConfig);

    void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        // ApplyScoreAgain();
    }

    // Update is called once per frame
    void Update() { }

    IEnumerator InsertScoreToDB()
    {
        string str = PlayerPrefs.GetString("CurrentPlayer_");
        if (!string.IsNullOrEmpty(str))
        {
            if (
                PlayerPrefs.GetInt(
                    "CURRENT_TROPHY_PLAYER_" + PlayerPrefs.GetInt("CurrentPlayerNo_")
                ) < 0
            )
            {
                PlayerPrefs.SetInt(
                    "CURRENT_TROPHY_PLAYER_" + PlayerPrefs.GetInt("CurrentPlayerNo_"),
                    0
                );
            }

            string playerName = PlayerPrefs.GetString("CurrentPlayer_");
            string playerId = PlayerPrefs.GetString("CurrentPlayerid_");
            int totalStars = PlayerPrefs.GetInt("PlayerScore_" + PlayerPrefs.GetInt("CurrentPlayerNo_"));
            int totalRounds = PlayerPrefs.GetInt("CURRENT_TROPHY_PLAYER_" + PlayerPrefs.GetInt("CurrentPlayerNo_"));

            bool ok = false;
            string resultText = null;
            yield return Backend.SubmitScore(playerName, playerId, totalStars, totalRounds, (success, msg) =>
            {
                ok = success;
                resultText = msg;
            });
            if (!ok)
            {
                Debug.LogError("error server: " + resultText);
            }
            else if (resultText != null && resultText.Equals("Insert Successful"))
            {
                Debug.Log(resultText);
                Debug.Log("First time user");
            }
            else if (resultText != null && resultText.Equals("Update Successful"))
            {
                Debug.Log(resultText);
                Debug.Log("Existing user");
            }
            else
            {
                Debug.Log("Something else");
                Debug.Log(resultText);
            }
        }
    }

    public void ApplyScoreAgain()
    {
        StartCoroutine(InsertScoreToDB());
    }

    public void SaveNewPlayerName(string name, string id)
    {
        if (PlayerPrefs.GetInt("PlayerTotal") == 0)
        {
            PlayerPrefs.SetString("Player_0", name);
            PlayerPrefs.SetString("Playerid_0", id);
            PlayerPrefs.SetInt("PlayerScore_0", 0);
            PlayerPrefs.SetInt("PlayerTotal", PlayerPrefs.GetInt("PlayerTotal") + 1);
        }
        else if (PlayerPrefs.GetInt("PlayerTotal") > 0)
        {
            string str = PlayerPrefs.GetString("Player_" + PlayerPrefs.GetInt("PlayerTotal"));

            if (string.IsNullOrEmpty(str) == true)
            {
                Debug.Log("empty");
                PlayerPrefs.SetString("Player_" + PlayerPrefs.GetInt("PlayerTotal"), name);
                PlayerPrefs.SetString("Playerid_" + PlayerPrefs.GetInt("PlayerTotal"), id);
                PlayerPrefs.SetInt("PlayerScore_" + PlayerPrefs.GetInt("PlayerTotal"), 0);
                PlayerPrefs.SetInt("PlayerTotal", PlayerPrefs.GetInt("PlayerTotal") + 1);
            }
            else
            {
                int newPlayerTotal = PlayerPrefs.GetInt("PlayerTotal") + 1;
                string str2 = PlayerPrefs.GetString("Player_" + 0);
                int a = 0;
                while (a < 100)
                {
                    str2 = PlayerPrefs.GetString("Player_" + a);
                    if (string.IsNullOrEmpty(str2))
                    {
                        Debug.Log("existing player");
                        PlayerPrefs.SetString("Player_" + a, name);
                        PlayerPrefs.SetString("Playerid_" + a, id);
                        PlayerPrefs.SetInt("PlayerScore_" + PlayerPrefs.GetInt("PlayerTotal"), +1);
                        PlayerPrefs.SetInt("PlayerTotal", PlayerPrefs.GetInt("PlayerTotal") + 1);
                        a = 101;
                    }
                    a++;
                }
            }
        }
    }

    public string returnPlayerName()
    {
        return PlayerPrefs.GetString("Player_");
    }

    public void SetAsCurrentPlayer(string name, string id)
    {
        PlayerPrefs.SetString("CurrentPlayer_", name);
        PlayerPrefs.SetString("CurrentPlayerid_", id);
        PlayerPrefs.SetInt("CurrentPlayerNo_", PlayerPrefs.GetInt("PlayerTotal") - 1);
    }
}
