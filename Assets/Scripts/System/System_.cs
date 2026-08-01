using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum Which { Nex,Previous } 
public class System_ : MonoBehaviour
{
    [SerializeField] List <GameObject> objPersist;

    public void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    public static System_ instance;
    private void Start()
    {
        instance = this;
    }

    public void CreateObject(GameObject obj, float x, float Y)
    {
      Instantiate(obj,new Vector2(x,Y),Quaternion.identity);
    }
    public void GoToLayout(string nameLayout)
    {
      SceneManager.LoadScene(nameLayout);
    }
    public void GoToNext_PreviousLayout(Which which)
    {
        Scene myScene = SceneManager.GetActiveScene();

        int indiceCenaAtual = myScene.buildIndex;
        int indiceProximaCena=0;

        if (which == Which.Nex)
        {
             indiceProximaCena = (indiceCenaAtual + 1) % SceneManager.sceneCountInBuildSettings;
        }
        else if (which == Which.Previous)
        {
            indiceProximaCena = (indiceCenaAtual - 1) % SceneManager.sceneCountInBuildSettings;
        }
       
        SceneManager.LoadScene(indiceProximaCena);
    }
    public void SetTimeScale(float timeScale)
    {
        Time.timeScale = timeScale;
    }
    public void AddPersist(GameObject obj)
    {
      objPersist.Add(obj);
    }
    public List<GameObject> GetPersist() => objPersist;
}
