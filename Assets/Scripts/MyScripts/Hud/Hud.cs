using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using DG.Tweening;

public class Hud : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI txtMoedas;
    [SerializeField] TextMeshProUGUI txtContadorPergunta;
    [SerializeField] TextMeshProUGUI porcentagem;
    [SerializeField]  BotaoConferir btnConferir;
    [SerializeField]  List<Image> btnsResp;
    [SerializeField]  Image enunciado;
    [SerializeField]  Image painelImagem;
    [SerializeField] Button btn_musica;
    [SerializeField] GameObject painelPergunta;
    [SerializeField] GameObject painelInstrucao;
    [SerializeField] GameObject painelZom;
    [SerializeField] GameObject painelTelaFinal;
    [SerializeField] GameObject tituloTelaFinal;
    [SerializeField] ParticleSystem particulaAcerto;
    [SerializeField] ParticleSystem particulaErrado;
    [SerializeField] Button btnComecar;
    [SerializeField] Button btnComecarCapa;
    [SerializeField] Button btnInstrucao;
    [SerializeField] Button btnInstrucaoCapa;
    [SerializeField] Image spriteIndicador;
    [SerializeField] Button btnContinuar;
    [SerializeField] bool instrucao;
    [SerializeField] bool atividade;
    [SerializeField] bool zoomEnunciado;
    [SerializeField] Button btnFcharIntroducao;
    [SerializeField] Button btnLupa;
    [SerializeField] Button btnFecharLupa;
    [SerializeField] Button btnInstrucaoGame;
    [SerializeField] Button btnManual;
    [SerializeField] Button btnPular;


    public void SetTxtMoedas(int valor)
    {
        txtMoedas.text = valor.ToString();
       
    }
    public void SetTxtContadorPergunta(int valor, int quantidadePergunta)
    {
        if (txtContadorPergunta != null)
        {
            txtContadorPergunta.text = valor.ToString() + "/" + quantidadePergunta.ToString();
        }
    }
    public void SetTxtPorcentagema(int valor)
    {  
      porcentagem.text = valor.ToString() + "%";
        
    }
    public void SetBotaoConferir(BotaoResposta botaoResposta)
    {
        btnConferir.SetResposta(botaoResposta);
    }
    public void AtivarPergunta()
    {
       
        //painelPergunta.GetComponent<Tween>().Execute(1112.911f, 760.7f, 1, Ease.OutElastic);
        painelPergunta.SetActive(true);
    }
    public void AtivarZOOM(bool ativar)
    {
        GameControlle.instance.GetAudioController().GetClick().Play();
        painelZom.SetActive(ativar);
        if (ativar)
        {
            zoomEnunciado = true;
            AtivarBtnResposta(false);
        }
        else
        {
            zoomEnunciado = false;
            if (!GameControlle.instance.GetAudioController().GetNarracaoAtivividade())
            {
                AtivarBtnResposta(true);
            }
           
        }
      
    }
    
    public void AtivarPainelTelaFinal(bool ativar)
    {
        painelTelaFinal.SetActive(ativar);
    }
    public void AtivarBtnManual(bool ativar)
    {
        btnManual.interactable = ativar;
    }
    public void AtivaSetaPular(bool ativar)
    {
       
        btnPular.gameObject.SetActive(ativar);
        
    }
    public void AtivarBtnLupa(bool ativar)
    {
        btnLupa.interactable = ativar;
    }
    public void AtivarBtnFecharLupa(bool ativar)
    {
        btnFecharLupa.interactable = ativar;    
    }
    public void AtivarBtnInstrcao(bool ativar)
    {
        
        btnInstrucao.interactable = ativar;

    }
    
    public void AtivarInstrucao(bool ativar)
    {
        
        GameControlle.instance.GetAudioController().GetClick().Play();
        if (ativar)
        {
            AtivarBtnManual(false);
            AtivarBtnInstrcaoGame(false);
            AtivarBtnResposta(false);
            AtivarBtnLupa(false);
            AtivarBtnFecharLupa(false);
            GameControlle.instance.GetPlayr().AtivarPlataforma(false);
            GameControlle.instance.GetPlayr().GetAnimacaoCorrer().StopAnimation();
           GameControlle.instance.GetAudioController().GetNarracaoAtivividade().Pause();
            painelInstrucao.GetComponent<Audios>().AudioPlay(0, "Introdução");
            //  painelInstrucao.GetComponent<Tween>().Execute(720, 381.5f, 1, Ease.OutElastic);
            painelInstrucao.SetActive(true);
           // painelInstrucao.GetComponent<Animation>().Play();
            instrucao = true;
        }
        else
        {
            painelInstrucao.SetActive(false);
            GameControlle.instance.GetPlayr().GetAnimacaoCorrer().PlayAnimation();
            AtivarBtnManual(true);
            AtivarBtnInstrcaoGame(true);
            instrucao = false;
             AtivarBtnLupa(true);
            AtivarBtnFecharLupa(true);
            
             if (GameControlle.instance.GetHud().GetPainelInstrucao()== false && GameControlle.instance.GetHud().GetPainelAtividade() == false)
             {
                    StartCoroutine(GameControlle.instance.GetPlayr().AtivarPlataforma(true, 1));
             }
    
            if (GameControlle.instance.GetAudioController().GetNarracaoAtivividade().time > 0)
            {
                GameControlle.instance.GetAudioController().GetNarracaoAtivividade().Play();
            }

            GameControlle.instance.GetAudioController().GetNarracaoInstrucao().Stop();
         //  painelInstrucao.GetComponent<Tween>().Execute(1112.911f, 1575f, 1, Ease.InElastic);
           
        }
       
    }
    public void AtivarBtnInstrcaoCapa(bool ativar)
    {
         if(btnInstrucaoCapa!=null)
         {
            btnInstrucaoCapa.interactable = ativar;
         }
        
    }
    public void AtivarBtnInstrcaoGame(bool ativar)
    {

        btnInstrucaoGame.interactable = ativar;
    }
    public void DesativarPainelPergunta()
    {
        //painelPergunta.GetComponent<Tween>().Execute(1112.911f, 1575f, 1,Ease.InElastic);
        painelPergunta.SetActive(false);
        
    }
    public void AtivarPergunta(bool ativar)
    {
        atividade = ativar;
    }
    public void AtualizarFrameAtividade(int frameEnunciado, int framePaineImage, int frameBotaoResposta)
    {

        GetEnuciado().sprite = GetEnuciado().GetComponent<Frames>().GetFrame(frameEnunciado);
        GetEnuciadoZoom().sprite = GetEnuciadoZoom().GetComponent<Frames>().GetFrame(frameEnunciado);
        GeTPainelImage().sprite = GeTPainelImage().GetComponent<Frames>().GetFrame(frameEnunciado);
        for (int i = 0; i < GetBotoesResposta().Count; i++)
        {
            GetBotoesResposta()[i].sprite = GetBotoesResposta()[i].GetComponent<Frames>().GetFrame(frameBotaoResposta);
        }

    }
    public void AtivarBtnResposta(bool ativar)
    {
        for(int i = 0;i< btnsResp.Count; i++)
        {
            if (btnsResp[i] != null)
            {
                btnsResp[i].GetComponent<Button>().interactable = ativar;
            }
           
        }
    }
    public void AtivarBtnConfirmar(bool ativar)
    {
        btnConferir.gameObject.GetComponent<Button>().interactable = ativar;
    }
    public void AtivarBtnComecar(bool ativar)
    {
        if (btnComecar != null)
        {
            btnComecar.interactable = ativar;
        }
       
    }
    public void AtivarBtnComecarCapa(bool ativar)
    {
       
        if (btnComecarCapa != null)
        {
            btnComecarCapa.interactable = ativar;
        }

    }
    public void AtivarBtnFechatIntroducao(bool ativar)
    {
        
        btnFcharIntroducao.interactable = ativar;
    }
    public void AtivarBtnContinuar(bool ativar)
    {
        btnContinuar.gameObject.SetActive(ativar);
    }
    public BotaoConferir GetBotaoConferir()
    {
        return btnConferir;
    } 
    public void AtribuirMedodoBotao<T>(Button botao, Action<T> funcao)
    {
       botao.onClick = new Button.ButtonClickedEvent();
       botao.onClick.AddListener(() => funcao.Invoke(default(T)));
    }
    public Image GetEnuciado() => enunciado;
    public Image GetEnuciadoZoom() => painelZom.GetComponent<Image>() ;
    public  Image GeTPainelImage() => painelImagem;
    public  List<Image> GetBotoesResposta() => btnsResp;
    public Button GetbtnMusica() => btn_musica;
    public Image GetSpriteIndicador() => spriteIndicador;
    public bool GetPainelInstrucao() => instrucao;
    public bool GetPainelAtividade() => atividade;
    public bool GetZoomEnunciado() => zoomEnunciado;
    public Button GetBotaoComecar() => btnComecar;
    public Button GetBotaoSetaPular() => btnPular;
    public Button GetBotaoManual() => btnManual;
    public Button GetBotaoContinuar()=> btnContinuar ;
    public  GameObject GetTituloTelaFinal()=> tituloTelaFinal;
    public GameObject PainelPergunta() => painelPergunta;
  





}
