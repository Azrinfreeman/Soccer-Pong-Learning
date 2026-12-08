using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheersController : MonoBehaviour
{
    public Transform InGameUI;

    private AudioSource _audio;

    void Start()
    {
        _audio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (_audio == null) _audio = GetComponent<AudioSource>();
        if (_audio == null || InGameUI == null) return;
        if (InGameUI.gameObject.activeSelf && !_audio.isPlaying)
        {
            _audio.Play();
        }
    }
}
