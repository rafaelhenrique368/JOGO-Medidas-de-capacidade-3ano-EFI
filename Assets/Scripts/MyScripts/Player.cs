using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
  [SerializeField]  Platform_ platform_;
  [SerializeField]  Frames animacaoCorrer;
   [SerializeField] Frames animacaoPegarAgua;
    [SerializeField] Frames animacaoPular;
    
    void Update()
    {
        Move();

        if (Input.GetKeyDown(KeyCode.UpArrow) && platform_.GetCharacterController().isGrounded && GameControlle.instance.GetHud().GetPainelInstrucao()== false)
        {
            Pular();
        }
        
    }
    public void Pular()
    {
        animacaoPular.enabled = true;
        animacaoCorrer.enabled = false;
        animacaoPular.PlayAnimation();
    }
    public void Move()
    {
        platform_.SimulateControl("Right");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("pergunta"))
        {
           
            GameControlle.instance.GetHud().AtivarBtnLupa(true);
            GameControlle.instance.ReseTBrilhoRespostas();
            GameControlle.instance.AtivarIndicadorResposta(false, 1);
            GameControlle.instance.SetPerguntaColetavel(other.GetComponent<ColetavelPergunta>());
            ColetavelPergunta coletavelPerunta = GameControlle.instance.GetPerguntaColetada();

            if (coletavelPerunta.GetRespondada() == false)
            {
                GameControlle.instance.AtivarPergunta(true);
                GameControlle.instance.AddContadorPerguntaColetada();
                ColetavelPergunta pergunta= other.GetComponent<ColetavelPergunta>();
                coletavelPerunta.SetRespondido(true);
                GameControlle.instance.SetCheckPoint(other.transform.position);
                GameControlle.instance.AbrirPergunta();
                AtivarPlataforma(false);
                GetComponent<Frames>().enabled = false;
                GameControlle.instance.AtualizarAtividade(pergunta.GetFrameEnunciado(),pergunta.GetFramePainelImagem(),pergunta.GetFrameResposta());
                GameControlle.instance.GetHud().AtivarBtnResposta(false);
                GameControlle.instance.GetHud().AtivarBtnConfirmar(false);
                coletavelPerunta.TocarAudio();
            }
                
        }
        if (other.CompareTag("obstaculo"))
        {
            AtivarPlataforma(false);
            GameControlle.instance.MovePlayerCheckPoint();
            GameControlle.instance.GetAudioController().GetAudioDano().Play();
            StartCoroutine(AtivarPlataforma(true, 1));

        }
      
        if (other.CompareTag("moedas"))
        {
            GameControlle.instance.AddMoedas();
            other.GetComponent<AudioSource>().Play();
            Destroy(other.gameObject,0.3f);

        }
        if (other.CompareTag("chegada"))
        {
            other.GetComponent<Frames>().PlayAnimation();
           
        }
        if (other.CompareTag("fim"))
        {
            GameControlle.instance.AtivarTelaFinal(true);
            platform_.enabled = false;
        }
        if (other.CompareTag("chão"))
        {

            Debug.Log("correndoo");
            Correr();
        }

    }
    public IEnumerator AtivarPlataforma(bool ativar, float time)
    {
       
       yield return new WaitForSeconds(time);

        if (GameControlle.instance.GetHud().GetPainelInstrucao() == false)
        {
            platform_.enabled = ativar;
        }
           
       
    }
    public void PegarAgua()
    {
        animacaoPegarAgua.enabled = true;
        animacaoCorrer.enabled = false;
        animacaoPegarAgua.PlayAnimation();
       Invoke("Correr",2);
    }
    public void Correr()
    {
        
        animacaoPegarAgua.enabled = false;
        animacaoPular.enabled = false;
        animacaoCorrer.enabled = false;
        animacaoCorrer.enabled = true;
      
        if (GameControlle.instance.GetHud().GetPainelInstrucao() == false)
        {
            AtivarPlataforma(true);
            animacaoCorrer.PlayAnimation();
        }
    }
    public void AtivarPlataforma(bool ativar)
    {
        if(ativar)
        {
           
                platform_.enabled = ativar;
            
        }
        else
        {
            platform_.enabled = ativar;
        }
       
           
    }
   
    public Frames GetAnimacaoCorrer()
    {
        return animacaoCorrer;
       
    }



}
