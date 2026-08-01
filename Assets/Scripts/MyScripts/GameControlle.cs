using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameControlle : MonoBehaviour
{
    public static GameControlle instance;
    [SerializeField]  private Vector3 checkPoint;
    [SerializeField] Player player;
    [SerializeField] int moedas;
    [SerializeField] int contadorPerguntaColetada;
    [SerializeField]  ColetavelPergunta perguntaColetada;
    [SerializeField] Hud hud;
    [SerializeField] AudioController audioController;
    [SerializeField] int acertos;
    [SerializeField] int porcentagem;
    [SerializeField] int tentativas;
    [SerializeField] int quantidadePerguntas;
    [SerializeField] int numeroRepescagem= 2;
    [SerializeField] bool musica =true;
    [SerializeField] List< ColetavelPergunta> coletavelPerguntas;
    [SerializeField] GameObject chegada;
    [SerializeField] API_END api_end;

    private void Awake()
    {
        // Verifica se já existe uma instância do GameController.
        if (instance == null)
        {
            // Se não existir, define esta instância como a instância única.
            instance = this;

            // Garante que este objeto não será destruído ao carregar uma nova cena.
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Se já existir uma instância, destrói este objeto para evitar duplicatas.
            Destroy(gameObject);
        }
      
    }

    void Start()
    {


        ConfigurarCena();

    }
    public void ConfigurarCena()
    {
        DefirVariaveis();
        Transform checkPoint = transform;
        if (player != null)
        {
            SetCheckPoint(player.transform.position);
        }
        if (hud != null)
        {
            hud.SetTxtContadorPergunta(contadorPerguntaColetada, quantidadePerguntas);
        }

        
        VerificarAudio();
    }
    public void VerificarAudio()
    {
        
      audioController.GetMusica().mute= musica;
        if (SceneManager.GetActiveScene().name == "Instrucao")
        {
            audioController.GetNarracaoInstrucao().Play();
        }
        if (musica)
        {
            hud.GetbtnMusica().GetComponent<Frames>().SetFrameImage(1);
        }
        else
        {
            hud.GetbtnMusica().GetComponent<Frames>().SetFrameImage(0);
        }
      


    }
    public void SetCheckPoint( Vector3 trans)
    {
        checkPoint = trans;
    }
    public void SetPerguntaColetavel(ColetavelPergunta perguntaColetada)
    {
        this.perguntaColetada = perguntaColetada;

    }
    public void PlayerPular()
    {
        hud.AtivaSetaPular(!ativar);
        player.GetComponent<Platform_>().SimulateControl("Jump");
    }
    public void MovePlayerCheckPoint()
    {
       
        player.gameObject. transform.position = checkPoint;
       
        StartCoroutine(player.AtivarPlataforma(true, 1));
        
        

    }
    public void AddMoedas()
    {
        moedas++;
        hud.SetTxtMoedas(moedas);
    }
    public void TrocarTela(string name)
    {
        GameControlle.instance.GetAudioController().GetClick().Play();
        System_.instance.GoToLayout(name);
        Invoke("ConfigurarCena",0.03f);
    }
    public void AddContadorPerguntaColetada()
    {
        contadorPerguntaColetada++;
        hud.SetTxtContadorPergunta(contadorPerguntaColetada,quantidadePerguntas);
    }
    public void SetQuantidadePergunta(int valor)
    {
        quantidadePerguntas= valor;
    }
    public void AddAcertos(int valor)
    {
        acertos += valor;
    }
    public void AddTentativas(int valor)
    {
        tentativas += valor;
    }
    public void AbrirPergunta()
    {
        hud.AtivarPergunta();
    }
    public void FecharPainelPergunta()
    {
        GameControlle.instance.GetAudioController().GetClick().Play();
        hud.DesativarPainelPergunta();
    }
    public void AtivarPergunta(bool ativar)
    {
        hud.AtivarPergunta(ativar);
    }
    public void AtualizarAtividade(int frameEnunciado,int framePaineImage, int frameBotaoResposta)
    {
        hud.AtualizarFrameAtividade(frameEnunciado, framePaineImage, frameBotaoResposta);
        AtualizarRespostaAtividade();
    }
    public void AtualizarRespostaAtividade()
    {
        BotaoResposta botaoResposta1 = hud.GetBotoesResposta()[0].GetComponent<BotaoResposta>();
        BotaoResposta botaoResposta2 = hud.GetBotoesResposta()[1].GetComponent<BotaoResposta>();
        BotaoResposta botaoResposta3 = hud.GetBotoesResposta()[2].GetComponent<BotaoResposta>();
        switch (perguntaColetada.GetNumeroAtividade())
        {
            case 0:
                botaoResposta1.SetResposta(true);
                botaoResposta2.SetResposta(false);
                botaoResposta3.SetResposta(false);
                break;
            case 1:
                botaoResposta1.SetResposta(false);
                botaoResposta2.SetResposta(false);
                botaoResposta3.SetResposta(true);
                break;
            case 2:
                botaoResposta1.SetResposta(false);
                botaoResposta2.SetResposta(false);
                botaoResposta3.SetResposta(true);
                break;
            case 3:
                botaoResposta1.SetResposta(true);
                botaoResposta2.SetResposta(false);
                botaoResposta3.SetResposta(false);
                break;
            case 4:
                botaoResposta1.SetResposta(false);
                botaoResposta2.SetResposta(false);
                botaoResposta3.SetResposta(true);
                break;
            case 5:
                botaoResposta1.SetResposta(true);
                botaoResposta2.SetResposta(false);
                botaoResposta3.SetResposta(false);
                break;
            case 6:
                botaoResposta1.SetResposta(false);
                botaoResposta2.SetResposta(true);
                botaoResposta3.SetResposta(false);
                break;
            case 7:
                botaoResposta1.SetResposta(false);
                botaoResposta2.SetResposta(false);
                botaoResposta3.SetResposta(true);
                break;

        }
    }
    bool ativar = true;
    public void InteragirBtnManual()
    {
        audioController.GetClick().Play();
        ativar = !ativar;

        hud.AtivaSetaPular(!ativar);
    }
    bool mutar = true;
    public void InteragirBtnMusica()
    {
       mutar = !mutar;
        audioController.GetClick().Play();

        audioController.GetMusica().mute = !mutar;
        if (mutar)
        {
            musica = false;

            hud.GetbtnMusica().GetComponent<Frames>().SetFrameImage(0);
        }
        else
        {
            musica = true;
            hud.GetbtnMusica().GetComponent<Frames>().SetFrameImage(1);
        }
      
    }
    public void Repescagem()
    {
       
        audioController.GetTelainalMais60().Stop();
       audioController.GetTelainalMenos60().Stop();

        GameControlle.instance.GetAudioController().GetClick().Play();
        numeroRepescagem--;
        GameControlle.instance.SetCheckPoint(new Vector3(-10.5f, -3.17f, 0));
        quantidadePerguntas -= acertos;
        porcentagem = 0;
        acertos = 0;
        tentativas = 0;
        contadorPerguntaColetada = 0;
        Vector3 dir= new Vector3(-10.94f, -3.56f, 0) - player.transform.position;
        player.transform.position += dir; 
        StartCoroutine(player.AtivarPlataforma(true, 1));
        Invoke("DesativarTelaFinal", 1);
        ResetCenario();
        hud.SetTxtContadorPergunta(contadorPerguntaColetada, quantidadePerguntas);
        for (int i = 0; i < coletavelPerguntas.Count ; i++)
        {
            if (coletavelPerguntas[i].GetAcertou() == false)
            {
                coletavelPerguntas[i].SetRespondido(false);
                coletavelPerguntas[i].GetNelso().GetComponent<SpriteRenderer>().color = Color.white;
            }
        }
    }
    public void DesativarTelaFinal()
    {
        AtivarTelaFinal(false);

    }
    public void AtivarTelaFinal(bool ativar)
    {
        Debug.Log("ChamouRepesca");
        hud.AtivarPainelTelaFinal(ativar);
        if (ativar)
        {
            api_end.EndGame();
            if (numeroRepescagem <= 0 || porcentagem == 100)
            {
                hud.AtivarBtnContinuar(false);
            }
            hud.SetTxtPorcentagema(GetPorcentagem());
            if (porcentagem >= 60)
            {
                audioController.GetTelainalMais60().Play();
                hud.GetTituloTelaFinal().GetComponent<Frames>().SetFrameImage(1);
            }
            else if (porcentagem < 60)
            {
                audioController.GetTelainalMenos60().Play();
                hud.GetTituloTelaFinal().GetComponent<Frames>().SetFrameImage(0);
            }
        }
       
    }
    public void AtivarIndicadorResposta(bool ativar, int frame)
    {
      hud.GetSpriteIndicador().gameObject.SetActive(ativar);
      hud.GetSpriteIndicador().GetComponent<Frames>().SetFrameImage(frame);
        if (hud.GetBotaoConferir().GetRespSelecionada() != null)
        {
            hud.GetSpriteIndicador().transform.position = hud.GetBotaoConferir().GetRespSelecionada().GetTarget().transform.position ;
        }
      
    }
    public int GetPorcentagem()
    {
        if (tentativas != 0)
        {
            return porcentagem = (acertos * 100) / tentativas;
        }
        else
        {
            return 0;
        }
     
    }
    public void ReseTBrilhoRespostas()
    {
        for(int i = 0; i < hud.GetBotoesResposta().Count ; i++)
        {
            hud.GetBotoesResposta()[i].GetComponent<brightness>().SetBrightness(1);
        }
    }
    public void ResetCenario()
    {
        chegada.GetComponent<Frames>().SetFrameSpriteRender(0);
        for(int i =0; i < coletavelPerguntas.Count; i++)
        {
            coletavelPerguntas[i].GetNelso().GetComponent<Frames>().SetFrameSpriteRender(0);
        }
    }
    public void DefirVariaveis()
    {
        Debug.Log("TA FUNCIONANDO");
        if (hud == null)
        {
            hud = GameObject.Find("Hud").GetComponent<Hud>();
        }
        if (audioController == null)
        {
            audioController = GameObject.Find("AudioController").GetComponent<AudioController>();
        }
        if (hud.GetBotaoComecar() != null)
        {
            hud.AtribuirMedodoBotao<string>(hud.GetBotaoComecar(), parametro => TrocarTela("Game"));
        }
        if (hud.GetbtnMusica() != null)
        {
            hud.AtribuirMedodoBotao<string>(hud.GetbtnMusica(), parametro => InteragirBtnMusica());
        }
        if (hud.GetBotaoSetaPular() != null)
        {
            hud.AtribuirMedodoBotao<string>(hud.GetBotaoSetaPular(), parametro => PlayerPular());
        }
        if (hud.GetBotaoManual()!= null)
        {
            hud.AtribuirMedodoBotao<string>(hud.GetBotaoManual(), parametro => InteragirBtnManual());
        }
        if (hud.GetBotaoManual() != null)
        {
            hud.AtribuirMedodoBotao<string>(hud.GetBotaoContinuar(), parametro => Repescagem());
        }


        if (player == null)
        {
            GameObject playerEncontrado = GameObject.Find("Player");
            if(playerEncontrado != null)
            {
                player = GameObject.Find("Player").GetComponent<Player>();
            }
            
        }
        chegada= GameObject.Find("chegada");
        api_end= GetComponent<API_END>();


    }
    public void AddColetavelPergunta(ColetavelPergunta coletavelPergunta)
    {
        coletavelPerguntas.Add(coletavelPergunta);
    }



    public AudioController GetAudioController() => audioController;

    public Vector3 GetChechPoint() => checkPoint;
    public Player GetPlayr()=> player;
    public ColetavelPergunta GetPerguntaColetada() => perguntaColetada;
    public Hud GetHud() => hud;
  
 



}
