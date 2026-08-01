using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColetavelPergunta : MonoBehaviour
{

    [SerializeField] int numeroAtividade;
    [SerializeField] bool respondida;
    [SerializeField] bool acertou;
    [SerializeField] int frameEnunciado;
    [SerializeField] int frameResposta;
    [SerializeField] int framePainelImagem;
    [SerializeField] Nelso nelso;
    Audios audios;

    public void Start()
    {
        GameControlle.instance.AddColetavelPergunta(this);
    }
    public void SetRespondido(bool respondida)
    {
        this.respondida = respondida;
        nelso.GetComponent<SpriteRenderer>().color = Color.gray;
    }
    public void SetAcertou(bool acertou)
    {
       this.acertou = acertou;
    }
    public void TocarAudio()
    {
        if (audios == null)
        {
            audios = gameObject.GetComponent<Audios>();
        }
        audios.AudioPlay(0, "Atividade");
    }

    public bool GetRespondada() => respondida;
    public bool GetAcertou()=> acertou;
    public int GetFrameEnunciado()=> frameEnunciado;
    public int GetFrameResposta()=> frameResposta;
    public int GetFramePainelImagem()=> framePainelImagem;
    public int GetNumeroAtividade()=> numeroAtividade;
    public Nelso GetNelso() => nelso;
}
