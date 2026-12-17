using UnityEngine;
using UnityEngine.Video;

public class TriggerOnTouch : MonoBehaviour
{
    public VideoPlayer video;
    private bool played = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (played != true)
        {
            played = true;
            video.Play();
        }
    }
}