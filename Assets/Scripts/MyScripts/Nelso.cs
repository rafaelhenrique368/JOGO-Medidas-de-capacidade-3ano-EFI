using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Nelso : MonoBehaviour
{
    [SerializeField] Frames animacaoParado;
    [SerializeField]Frames animacaoDarGrrafa;
    
    public void ExecutarAnimacao()
    {
        Invoke("DarAgua", 2);
    }
    void DarAgua()
    {
        animacaoParado.enabled = false;
        animacaoDarGrrafa.PlayAnimation();

        Invoke("PlayerPegarAgua",1);
    }
     void PlayerPegarAgua()
    {
        GameControlle.instance.GetPlayr().PegarAgua();
       
    }
   
}
