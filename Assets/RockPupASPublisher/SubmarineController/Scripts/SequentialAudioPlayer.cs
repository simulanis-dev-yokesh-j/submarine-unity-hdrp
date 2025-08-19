using System.Collections;
using UnityEngine;


namespace RockPupASPublisher.SubmarineController
{

    // with this script you can play audio files in a sequence.


    public class SequentialAudioPlayer : MonoBehaviour
{
    public AudioClip[] audioClips; //  // array of audioclips,add as many audios you want
    private AudioSource audioSource;  // audiosource
    private int currentClipIndex = 0; // index of clip

    void Start()
    {
        audioSource = GetComponent<AudioSource>();  // get audiosource
        if (audioClips.Length > 0)
        {
            PlayNextClip();  // start first clip
        }
    }

    void Update()
    {
        if (!audioSource.isPlaying && currentClipIndex < audioClips.Length)
        {
            PlayNextClip();  // play next clip
        }
    }

    void PlayNextClip()
    {
        if (currentClipIndex >= audioClips.Length) return; // no further clips 

        audioSource.clip = audioClips[currentClipIndex];  // set actual clip
        audioSource.Play(); // play actual clip
        currentClipIndex++;  // raise index of audioclip
    }
}

}