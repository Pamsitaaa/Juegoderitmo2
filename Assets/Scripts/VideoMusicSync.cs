using System.Collections;
using UnityEngine;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class VideoMusicSync : MonoBehaviour
{
    [Header("Referencias")]
    public AudioSource musicSource;

    [Header("Sincronización")]
    [Tooltip("Segundos de retraso del video: positivo arranca video antes que la música; negativo arranca música antes.")]
    public float startDelaySeconds = 0.2f;

    private VideoPlayer videoPlayer;
    private Coroutine syncRoutine;

    void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        videoPlayer.playOnAwake = false;
        if (musicSource != null)
        {
            musicSource.playOnAwake = false;
        }
    }

    void OnEnable()
    {
        if (syncRoutine != null) StopCoroutine(syncRoutine);
        syncRoutine = StartCoroutine(StartSynced());
    }

    void OnDisable()
    {
        if (syncRoutine != null)
        {
            StopCoroutine(syncRoutine);
            syncRoutine = null;
        }
    }

    IEnumerator StartSynced()
    {
        if (videoPlayer == null || videoPlayer.clip == null || musicSource == null) yield break;

        videoPlayer.Prepare();
        while (!videoPlayer.isPrepared)
        {
            yield return null;
        }

        if (startDelaySeconds > 0f)
        {
            videoPlayer.Play();
            yield return new WaitForSeconds(startDelaySeconds);
            musicSource.Play();
        }
        else if (startDelaySeconds < 0f)
        {
            musicSource.Play();
            yield return new WaitForSeconds(Mathf.Abs(startDelaySeconds));
            videoPlayer.Play();
        }
        else
        {
            videoPlayer.Play();
            musicSource.Play();
        }
    }
}