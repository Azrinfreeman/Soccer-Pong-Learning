using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerDeleteController : MonoBehaviour
{
    [Header("Backend (optional; null = auto-resolved demo/production config)")]
    [SerializeField] private BackendConfig backendConfig;

    private IScoreBackend Backend => BackendProvider.ForConfig(backendConfig);
    public void DisableGameObject()
    {
        transform.gameObject.SetActive(false);
    }

    public TransformController2 transformController;
    public TextMeshProUGUI text;
    public Button btnConfirm;

    public void ResetData()
    {
        StartCoroutine(reset());
    }

    IEnumerator reset()
    {
        Debug.Log("deletPlayer");
        bool deleted = false;
        yield return Backend.DeletePlayer(PlayerPrefs.GetString("CurrentPlayer_"), ok => deleted = ok);
        if (!deleted)
        {
            Debug.LogError("error server: delete failed");
        }
        else
        {
                    for (int a = 0; a < transformController.userCollection.Count; a++)
                    {
                        if (
                            PlayerPrefs.GetString(transformController.userCollection[a])
                            == PlayerPrefs.GetString(
                                "Player_" + PlayerPrefs.GetInt("CurrentPlayerNo_")
                            )
                        )
                        {
                            transformController.userCollection.RemoveAt(a);
                            a = 100;
                            Debug.Log("user count : " + transformController.userCollection.Count);
                        }
                    }

                    PlayerPrefs.DeleteKey(
                        "RoundsCollected_" + PlayerPrefs.GetInt("CurrentPlayerNo_")
                    );
                    PlayerPrefs.DeleteKey(
                        "StarsCollected_" + PlayerPrefs.GetInt("CurrentPlayerNo_")
                    );
                    PlayerPrefs.DeleteKey("Player_" + PlayerPrefs.GetInt("CurrentPlayerNo_"));
                    PlayerPrefs.DeleteKey("Playerid_" + PlayerPrefs.GetInt("CurrentPlayerNo_"));
                    PlayerPrefs.SetInt("PlayerTotal", PlayerPrefs.GetInt("PlayerTotal") - 1);

                    //set new player;
                    if (transformController.userCollection.Count > 0)
                    {
                        PlayerPrefs.SetString(
                            "CurrentPlayer_",
                            PlayerPrefs.GetString(transformController.userCollection[0])
                        );

                        string tempNom = transformController.userCollection[0];
                        string nom = tempNom.Substring(tempNom.Length - 1);
                        PlayerPrefs.SetInt("CurrentPlayerNo_", Int32.Parse(nom));
                        //CurrentPlayerName.instance.ApplyName();
                        ///
                    }
                    GetComponent<Animator>().Play("dismiss");
                    GameObject
                        .Find("PlayerSelect")
                        .transform.GetChild(1)
                        .transform.GetChild(1)
                        .transform.GetChild(0)
                        .GetComponent<TransformController2>()
                        .ClearChildrenAndDismiss();
                    transform.gameObject.SetActive(false);
                    yield return new WaitForSeconds(1.1f);

                    GameObject.Find("PlayerSelect").transform.gameObject.SetActive(false);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        /*
        transformController = transform
            .parent.GetChild(0)
            .transform.GetChild(1)
            .transform.GetChild(0)
            .GetComponent<TransformController2>();
        */
        text = transform.GetChild(1).transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        btnConfirm = transform.GetChild(1).transform.GetChild(1).GetComponent<Button>();
    }

    private void OnEnable()
    {
        Invoke("PlayerDetails", 0.2f);
    }

    void PlayerDetails()
    {
        text.text = "DELETE ACCOUNT: " + PlayerPrefs.GetString("CurrentPlayer_").ToString();
        btnConfirm.onClick.AddListener(ResetData);
    }

    // Update is called once per frame
    void Update() { }
}
