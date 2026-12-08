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
        ClearWarning();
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

    // The warning label ships with TMP's default "New Text"; keep it empty until validation runs.
    void ClearWarning()
    {
        var warning = textInput != null ? textInput.transform.Find("warning") : null;
        var tmp = warning != null ? warning.GetComponent<TMP_Text>() : null;
        if (tmp != null) tmp.text = "";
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
        if (btnSubmit.transform.parent.Find("BtnGuest") != null) return;

        var guest = Instantiate(btnSubmit.gameObject, btnSubmit.transform.parent);
        guest.name = "BtnGuest";

        // Sit left of BtnConfirm (bottom-center inside the popup), inside the panel edge.
        var rect = guest.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.sizeDelta = new Vector2(380f, 100f);
            rect.anchoredPosition = new Vector2(-280f, 10f);
        }

        // The clone uses the confirm's round "border" sprite plus a tick child. Restyle it
        // as a rounded pill (the input field's sliced background) so it reads as its own button.
        var tick = guest.transform.Find("Image");
        if (tick != null) tick.gameObject.SetActive(false);
        var bg = guest.GetComponent<Image>();
        var inputBg = textInput != null ? textInput.GetComponent<Image>() : null;
        if (bg != null)
        {
            if (inputBg != null && inputBg.sprite != null) bg.sprite = inputBg.sprite;
            bg.type = Image.Type.Sliced;
            bg.pixelsPerUnitMultiplier = 0.35f; // larger corner radius on the sliced sprite
            bg.preserveAspect = false;
            bg.color = new Color(0.30f, 0.62f, 0.22f, 1f); // matches the green tick
        }

        var labelGo = new GameObject("GuestLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelGo.transform.SetParent(guest.transform, false);
        var lrt = labelGo.GetComponent<RectTransform>();
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = new Vector2(16f, 6f);
        lrt.offsetMax = new Vector2(-16f, -6f);
        var label = labelGo.GetComponent<TextMeshProUGUI>();
        if (textInput != null && textInput.placeholder is TMP_Text ph && ph.font != null)
            label.font = ph.font; // the game's font, not the TMP default
        label.text = "MAIN SEBAGAI\nTETAMU"; // two lines: one line shrinks too small
        label.enableAutoSizing = true;
        label.fontSizeMin = 28f;
        label.fontSizeMax = 52f;
        label.lineSpacing = -25f;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;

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
