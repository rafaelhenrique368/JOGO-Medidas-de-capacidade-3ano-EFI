using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class BotaoConferir : MonoBehaviour
{
    [SerializeField] BotaoResposta respostaSelecionada;

    public void Conferir()
    {
       if(respostaSelecionada != null && GameControlle.instance.GetHud().GetPainelInstrucao()==false && GameControlle.instance.GetHud().GetEnuciadoZoom().gameObject.activeSelf == false)
        {
            GameControlle.instance.AtivarPergunta(false);
            GameControlle.instance.GetAudioController().GetClick().Play();
            StartCoroutine(GameControlle.instance.GetPlayr().AtivarPlataforma(true, 1));

            if (respostaSelecionada.GetResposta())
            {
               GameControlle.instance.GetAudioController().GetAudioAcerto().Play();
                GameControlle.instance.AddAcertos(1);
                GameControlle.instance.AddTentativas(1);
                GameControlle.instance.GetPerguntaColetada().SetAcertou(true);
                GameControlle.instance.AtivarIndicadorResposta(true,0);
            }
            else
            {
                GameControlle.instance.GetAudioController().GetAudioOps().Play();
                GameControlle.instance.AddTentativas(1);
                GameControlle.instance.AtivarIndicadorResposta(true, 1);
            }
            GameControlle.instance.GetHud().AtivarBtnLupa(false);
            GameControlle.instance.GetHud().AtivarBtnResposta(false);
           respostaSelecionada = null;
            GameControlle.instance.GetPerguntaColetada().GetNelso().ExecutarAnimacao();
           
            Invoke("FecharPainelPergunta", 1);
           
        }
            
    }
    public void FecharPainelPergunta()
    {
        GameControlle.instance.FecharPainelPergunta();
        GameControlle.instance.GetHud().AtivarBtnResposta(false);
    }
    public void SetResposta(BotaoResposta respostaSelecionada)
    {
         this.respostaSelecionada = respostaSelecionada;
      
    }
    public BotaoResposta GetRespSelecionada() => respostaSelecionada;
    
}
