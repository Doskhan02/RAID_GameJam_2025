using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip audioMenuClip;
    [SerializeField] private AudioClip audioGameClip;

    private void Start()
    {
        audioSource.loop = true;
        audioSource.clip = audioMenuClip;
        GameManager.Instance.OnGameStart += OnGameStart;
        GameManager.Instance.OnGameEnd += OnGameEnd;
        audioSource.Play();
    }

    private void OnGameStart()
    {
        audioSource.Stop();
        audioSource.clip = audioGameClip;
        audioSource.Play();
    }

    private void OnGameEnd()
    {
        audioSource.Stop();
        audioSource.clip = audioMenuClip;
        audioSource.Play();
    }
}
