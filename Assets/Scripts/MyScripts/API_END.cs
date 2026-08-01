using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class ApiResponse
{
    public bool success;
    // Add other fields based on your API response structure
}

public class API_END : MonoBehaviour
{
    public float nota;

    private void Start()
    {
        //EndGame(); 
    }

    public void EndGame()
    {
        //nota = (Game_Controller.instance.acertos / Game_Controller.instance.Tentativas) * 100;
        nota = GameControlle.instance.GetPorcentagem() ;
        StartCoroutine(SendResult());
        Debug.Log(nota);
    }

    private IEnumerator SendResult()
    {
        //Create Header 
        var headers = new Dictionary<string, string>();
        headers["Authorization"] = "Bearer " + PlayerPrefs.GetString("tonken2");

        //Create FormData
        var form = new WWWForm();
        form.AddField("aula_id", PlayerPrefs.GetString("aulaId"));
        form.AddField("conteudo_id", PlayerPrefs.GetString("conteudoID"));
        form.AddField("nota", nota.ToString());

        // Create UnityWebRequest
        string url = PlayerPrefs.GetString("newAddress");
        UnityWebRequest request = UnityWebRequest.Post(url, form);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Authorization", "Bearer " + PlayerPrefs.GetString("tonken2"));

        // Send request and wait for a response
        yield return request.SendWebRequest();

        // Check for errors
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error: " + request.error);
        }
        else
        {
            // Request was successful, handle the response
            string responseText = request.downloadHandler.text;
            Debug.Log(responseText);

            // Parse the JSON response using JsonUtility
            ApiResponse apiResponse = JsonUtility.FromJson<ApiResponse>(responseText);

            // Access fields from the parsed object
            bool success = apiResponse.success;

            if (success)
            {
                Debug.Log("Retorno: true");
            }
        }


    }
}


