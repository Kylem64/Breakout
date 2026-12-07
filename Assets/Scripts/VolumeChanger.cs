using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class VolumeChanger : MonoBehaviour
{
    public Slider volumeSlider;
    public AudioSource volumeAudio;

    public void VolumeController()
    {
        volumeAudio.volume = volumeSlider.normalizedValue;
    }
}
