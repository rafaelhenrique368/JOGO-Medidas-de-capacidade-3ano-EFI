
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class AudioController : MonoBehaviour
{
    [SerializeField] AudioSource audio_NarracaAtividade;
    [SerializeField] AudioSource audio_NarrcaoInstrucao;
    [SerializeField] AudioSource audio_acerto;
    [SerializeField] AudioSource audio_ops;
    [SerializeField] AudioSource musica;
    [SerializeField] AudioSource audio_TelainalMais60;
    [SerializeField] AudioSource audio_TelainalMenos60;
    [SerializeField] AudioSource audio_Click;
    [SerializeField] AudioSource audio_Dano;
    static AudioController audioController;
    private void Awake()
    {
        if (audioController== null)
        {
            audioController = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }
    

    private void Update()
    {
        if (GameControlle.instance.GetHud() != null)
        {
            if (audio_NarracaAtividade != null && !audio_NarracaAtividade.isPlaying  && !audio_NarrcaoInstrucao.isPlaying  && GameControlle.instance.GetHud().GetPainelInstrucao() == false && GameControlle.instance.GetHud().GetZoomEnunciado() == false )
            {
                if (GameControlle.instance.GetHud().GetPainelAtividade())
                {
                   GameControlle.instance.GetHud().AtivarBtnResposta(true);
                }
                GameControlle.instance.GetHud().AtivarBtnComecarCapa(true);
               GameControlle.instance.GetHud().AtivarBtnInstrcaoCapa(true);

            }
            if (audio_NarrcaoInstrucao!=null && !audio_NarrcaoInstrucao.isPlaying)
            {
                if (GameControlle.instance.GetHud().GetPainelInstrucao() == false)
                {
                    GameControlle.instance.GetHud().AtivarBtnComecar(true);
                }
                if (GameControlle.instance.GetHud().GetPainelInstrucao() == true)
                {
                    GameControlle.instance.GetHud().AtivarBtnFechatIntroducao(true);
                }
               

            }
            else
            {
                GameControlle.instance.GetHud().AtivarBtnComecar(false);
            }
        }
       
        
    }
    public void TocarNarracaoAtividade(AudioClip audio)
    {
        audio_NarracaAtividade.clip = audio;
        audio_NarracaAtividade.Play();
    }
    public void TocarNarracaoIntroducao(AudioClip audio)
    {
        audio_NarrcaoInstrucao.clip = audio;
        audio_NarrcaoInstrucao.Play();
    }
    public AudioSource GetNarracaoAtivividade() => audio_NarracaAtividade;
    public AudioSource GetNarracaoInstrucao() => audio_NarrcaoInstrucao;
    public AudioSource GetAudioAcerto() => audio_acerto;
    public AudioSource GetAudioOps() => audio_ops;
    public AudioSource GetMusica() => musica;
    public AudioSource GetTelainalMais60() => audio_TelainalMais60;
    public AudioSource GetTelainalMenos60() => audio_TelainalMenos60;
    public AudioSource GetClick() => audio_Click;
    public AudioSource GetAudioDano() => audio_Dano;





}
