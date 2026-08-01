using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audios : MonoBehaviour
{
   [SerializeField] List<AudioClip> audios;
    AudioSource audioSource;

    public void AudioPlay(int indexAudio,string trilhaAudio)
    {
        switch (trilhaAudio)
        {
            case "Atividade": GameControlle.instance.GetAudioController().TocarNarracaoAtividade(audios[indexAudio]); break;
            case "Introdução": GameControlle.instance.GetAudioController().TocarNarracaoIntroducao(audios[indexAudio]); break;
        }

    }
}
