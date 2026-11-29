using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class AudioManager : MonoBehaviour
{
    public List<AudioSource> Musics;

    private int _currentMusicIndex = 0;
    private Coroutine _playlistRoutine;

    // Müziği başlatır; eğer halihazırda çalan şarkı varsa bölmez, akışına bırakır
    public void PlayMusic()
    {
        if (Musics == null || Musics.Count == 0) return;

        // Zaten çalan bir liste varsa dokunma
        if (_playlistRoutine != null) return;

        _playlistRoutine = StartCoroutine(PlayListRoutine());
    }

    // Şarkının bitmesini beklemeden doğrudan bir sonraki şarkıya geçmek istersen
    public void PlayNextMusic()
    {
        if (Musics == null || Musics.Count == 0) return;

        if (_playlistRoutine != null)
        {
            StopCoroutine(_playlistRoutine);
        }

        _currentMusicIndex = (_currentMusicIndex + 1) % Musics.Count;
        _playlistRoutine = StartCoroutine(PlayListRoutine());
    }

    private IEnumerator PlayListRoutine()
    {
        while (true)
        {
            StopOtherMusics(_currentMusicIndex);

            AudioSource currentSource = Musics[_currentMusicIndex];

            if (currentSource != null)
            {
                currentSource.DOKill();
                currentSource.volume = 0f;
                currentSource.Play();
                currentSource.DOFade(0.3f, 0.5f);

                // Şarkı bitene kadar bekle (Inspector'da Loop kapalı olmalı)
                yield return new WaitWhile(() => currentSource.isPlaying);
            }

            // Şarkı bittiğinde sıradakine geç (liste sonuna gelince 0'a döner)
            _currentMusicIndex = (_currentMusicIndex + 1) % Musics.Count;
        }
    }

    public void StopMusic()
    {
        if (_playlistRoutine != null)
        {
            StopCoroutine(_playlistRoutine);
            _playlistRoutine = null;
        }

        foreach (AudioSource source in Musics)
        {
            if (source != null && source.isPlaying)
            {
                source.DOFade(0f, 0.2f).OnComplete(() => source.Stop());
            }
        }
    }

    private void StopOtherMusics(int activeIndex)
    {
        for (int i = 0; i < Musics.Count; i++)
        {
            if (i != activeIndex && Musics[i] != null && Musics[i].isPlaying)
            {
                AudioSource s = Musics[i];
                s.DOFade(0f, 0.3f).OnComplete(() => s.Stop());
            }
        }
    }
}