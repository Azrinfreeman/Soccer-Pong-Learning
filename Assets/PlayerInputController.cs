using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInputController : MonoBehaviour
{
    public TMP_InputField textInput;

    public Button btnSubmit;

    public List<TransformController2> transformController2;

    public void RefreshBothItems()
    {
        transformController2[0].RefreshItem();
        transformController2[1].RefreshItem();
    }

    // Start is called before the first frame update
    void Start()
    {
        /*textInput = transform
            .transform.GetChild(1)
            .transform.GetChild(1)
            .transform.GetChild(1)
            .GetComponent<TMP_InputField>();
    */
        btnSubmit = GameObject.Find("BtnConfirm").GetComponent<Button>();
        SetupGuestButton();
        if (PlayerPrefs.GetInt("FirstTime") == 1)
        {
            transform.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update() { }

    IEnumerator submit()
    {
        DateTime theTime = DateTime.Now;
        string time = theTime.ToString("HHmmssyy");

        string fullname = textInput.text;

        GetComponent<Animator>().Play("dismiss");
        GameStartupController.instance.SaveNewPlayerName(fullname, time);
        GameStartupController.instance.SetAsCurrentPlayer(fullname, time);

        PlayerPrefs.SetInt("FirstTime", 1);
        //GameStartupController.instance.ApplyScoreAgain();

        textInput.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "*Valid Name";
        textInput.transform.GetChild(1).GetComponent<TextMeshProUGUI>().color = Color.green;

        btnSubmit.onClick.RemoveAllListeners();
        //CurrentPlayerName.instance.ApplyName();

        GameStartupController.instance.ApplyScoreAgain();
        yield return new WaitForSeconds(0);
    }

    public void SubmitName()
    {
        if (!String.IsNullOrEmpty(textInput.text))
        {
            StartCoroutine(submit());
            RefreshBothItems();
        }
        else
        {
            textInput.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "*Masukkan nama";
            textInput.transform.GetChild(1).GetComponent<TextMeshProUGUI>().color = Color.white;
        }
    }

    public void DisableGameObject()
    {
        transform.gameObject.SetActive(false);
    }

    // --- Portfolio demo guest mode ---
    // Clones the confirm button at runtime so no binary scene edit is needed.
    // Only added on WebGL/demo builds; the normal name form stays untouched.

    private void SetupGuestButton()
    {
#if UNITY_WEBGL || PORTFOLIO_DEMO
        if (btnSubmit == null) return;
        if (transform.Find("BtnGuest") != null) return;

        var guest = Instantiate(btnSubmit.gameObject, btnSubmit.transform.parent);
        guest.name = "BtnGuest";

        // Sit beside BtnConfirm inside the panel (BtnConfirm is bottom-center inside
        // the popup after the layout polish): wide enough for the Malay label.
        var rect = guest.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.sizeDelta = new Vector2(420f, 105f);
            rect.anchoredPosition = new Vector2(-290f, 8f);
        }

        // The cloned confirm button only has a tick image and no text; hide the
        // tick and add a real label so the guest button does not look like a duplicate confirm.
        var tick = guest.transform.Find("Image");
        if (tick != null) tick.gameObject.SetActive(false);

        var label = guest.GetComponentInChildren<TextMeshProUGUI>(true);
        if (label == null)
        {
            var labelGo = new GameObject("GuestLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(guest.transform, false);
            var lrt = labelGo.GetComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            label = labelGo.GetComponent<TextMeshProUGUI>();
            var anyTmp = FindFirstObjectByType<TextMeshProUGUI>();
            if (anyTmp != null) label.font = anyTmp.font;
        }
        label.text = "Main sebagai Tetamu";
        label.fontSize = 36f;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.black;

        var btn = guest.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(PlayAsGuest);
        }
        Debug.Log("[Guest] quick-start button added");
#else
        _ = btnSubmit;
#endif
    }

    public void PlayAsGuest()
    {
        const string guestName = "Tetamu";
        string time = DateTime.Now.ToString("HHmmssyy");

        // Reuse an existing guest profile if there is one.
        for (int i = 0; i < 100; i++)
        {
            if (PlayerPrefs.GetString("Player_" + i) == guestName)
            {
                GetComponent<Animator>()?.Play("dismiss");
                GameStartupController.instance.SetAsCurrentPlayer(guestName, PlayerPrefs.GetString("Playerid_" + i));
                PlayerPrefs.SetInt("FirstTime", 1);
                RefreshBothItems();
                Debug.Log("[Guest] existing Tetamu profile used");
                return;
            }
        }

        GameStartupController.instance.SaveNewPlayerName(guestName, time);
        GameStartupController.instance.SetAsCurrentPlayer(guestName, time);
        PlayerPrefs.SetInt("FirstTime", 1);
        GetComponent<Animator>()?.Play("dismiss");
        GameStartupController.instance.ApplyScoreAgain();
        RefreshBothItems();
        Debug.Log("[Guest] new Tetamu profile created");
    }
}
