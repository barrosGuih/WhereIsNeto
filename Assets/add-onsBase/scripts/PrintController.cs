using UnityEngine;
using System.Collections;

public class PrintController : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    public Transform papelTransform; 
    public float xInicial = -0.33f;
    public float xFinal = 0.037f;
    public float velocidade = 0.5f;

    [Header("Áudio")]
    public AudioSource somImpressao;

    [Header("Referências")]
    public LobbyPaperUI scriptDoPapel; // Arraste o papel aqui
    public GameObject promptE;       // Texto "Imprimir [E]"

    private bool imprimindo = false;
    private bool playerPerto = false;

    void Start()
    {
        // Posiciona o papel no início e garante que ele não pode ser lido ainda
        if (papelTransform != null)
        {
            Vector3 pos = papelTransform.localPosition;
            pos.x = xInicial;
            papelTransform.localPosition = pos;
        }

        if (scriptDoPapel != null) scriptDoPapel.enabled = false;
        if (promptE) promptE.SetActive(false);
    }

    void Update()
    {
        // Se o player está perto, não está imprimindo e apertar E
        if (playerPerto && !imprimindo && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(SequenciaImpressao());
        }
    }

    IEnumerator SequenciaImpressao()
    {
        imprimindo = true;
        if (promptE) promptE.SetActive(false);
        if (somImpressao != null) somImpressao.Play();

        Vector3 pos = papelTransform.localPosition;
        float t = 0;

        // Move o papel de xInicial até xFinal
        while (t < 1)
        {
            t += Time.deltaTime * velocidade;
            float novoX = Mathf.Lerp(xInicial, xFinal, t);
            papelTransform.localPosition = new Vector3(novoX, pos.y, pos.z);
            yield return null;
        }

        // FIM DA IMPRESSÃO
        imprimindo = false;
        if (somImpressao != null) somImpressao.Stop();
        this.enabled = false;

        // ATIVA O PAPEL PARA LEITURA
        if (scriptDoPapel != null) 
        {
            scriptDoPapel.enabled = true;
            Debug.Log("Papel pronto para ler!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !imprimindo)
        {
            playerPerto = true;
            if (promptE) promptE.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerPerto = false;
            if (promptE) promptE.SetActive(false);
        }
    }
}