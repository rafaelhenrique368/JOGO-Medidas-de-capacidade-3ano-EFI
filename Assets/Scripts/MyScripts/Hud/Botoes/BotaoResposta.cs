using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotaoResposta : MonoBehaviour
{
   
    [SerializeField] bool correto;
    [SerializeField] GameObject spriteCorreto;
    [SerializeField] GameObject spriteIndicador;
    [SerializeField] Transform targetIndicador;
    Audios audios;
    
    public void Selecionar()
    {
        GameControlle.instance.GetAudioController().GetClick().Play();
        GameControlle.instance.GetHud().AtivarBtnResposta(false);
        GameControlle.instance.GetHud().SetBotaoConferir(this);
        GameControlle.instance.GetHud().AtivarBtnConfirmar(true);
        GameControlle.instance.ReseTBrilhoRespostas();
        GetComponent<brightness>().SetBrightness(0.5f);
    }
    public void SetResposta(bool correto)
    {
     this.correto = correto;
    }
    public bool GetResposta()
    {
        return correto;
    }
    public Transform GetTarget() => targetIndicador;
    public void TocarAudio()
    {
        if(audios == null)
        {
            audios = gameObject.GetComponent<Audios>();
        }
        audios.AudioPlay(GameControlle.instance.GetPerguntaColetada().GetNumeroAtividade(),"Atividade");
    }
   
      
}
