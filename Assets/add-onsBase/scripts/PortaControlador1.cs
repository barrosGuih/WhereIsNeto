using UnityEngine;
using System.Collections;

public class PortaPorIcone : MonoBehaviour 
{
    [Header("Referência do Canvas")]
    public GameObject uiChave;        // O ícone da chave dentro do inventário

    [Header("Configurações de UI e Som")]
    public GameObject textoAviso;     
    public AudioSource somTrancado;   
    public AudioSource somAbrir;      

    private bool aberta = false;
    private bool playerNaArea = false;
    private bool exibindoAviso = false;

    void Update()
    {
        if (playerNaArea && Input.GetKeyDown(KeyCode.E)) 
        {
            // MUDANÇA AQUI: activeSelf funciona mesmo com o HUD/TAB desativado!
            if (uiChave != null && uiChave.activeSelf)
            {
                if (!aberta) 
                {
                    Debug.Log("Chave está no inventário (mesmo que o TAB não esteja apertado)!");
                    StartCoroutine(AbrirPortaSuave());
                }
            }
            else 
            {
                Debug.Log("Você não coletou a chave ainda.");
                if (!exibindoAviso) StartCoroutine(AvisoTemporario());
            }
        }
    }

    IEnumerator AbrirPortaSuave()
    {
        aberta = true;
        if (somAbrir != null) somAbrir.Play();

        Quaternion rotInicial = transform.localRotation;
        Quaternion rotFinal = rotInicial * Quaternion.Euler(0, 90f, 0); 

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * 2f; 
            transform.localRotation = Quaternion.Slerp(rotInicial, rotFinal, t);
            yield return null;
        }
    }

    IEnumerator AvisoTemporario() 
    { 
        exibindoAviso = true;
        if (textoAviso != null) textoAviso.SetActive(true);
        if (somTrancado != null) somTrancado.Play();
        yield return new WaitForSeconds(3f);
        if (textoAviso != null) textoAviso.SetActive(false);
        exibindoAviso = false;
    }

    private void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) playerNaArea = true; }
    private void OnTriggerExit(Collider other) { if (other.CompareTag("Player")) playerNaArea = false; }
}