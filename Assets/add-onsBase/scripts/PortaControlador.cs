using UnityEngine;
using System.Collections;

public class PortaControlador : MonoBehaviour
{
    public bool aberta = false;
    public float velocidade = 4f;
    private float fechada = 0f;
    public float abertaAngulo = 90f;

    [HideInInspector] // Isso esconde da interface mas permite que outros scripts acessem
    public bool podeInteragir = true; 

    [Header("Eventos de Susto (Ocorrem uma vez)")]
    public AudioSource bummmm;
    public GameObject it;
    public GameObject lanterna;

    [Header("Configuração de Animação")]
    public Animator animadorInimigo; 
    public string nomeDoTrigger = "Atacar";
    public string nomeDaBool = "terminou";
    public float tempoParaTerminar = 2.5f;

    private bool eventoDisparado = false; 
    private bool playerPerto = false;

    void Update()
    {
        // Movimentação da porta (Sempre roda para garantir que ela feche suavemente)
        float alvo = aberta ? abertaAngulo : fechada;
        Quaternion rot = Quaternion.Euler(0, alvo, 0); // O erro estava aqui (duplicado)
        transform.localRotation = Quaternion.Lerp(transform.localRotation, rot, Time.deltaTime * velocidade);

        // Só permite abrir/fechar se 'podeInteragir' for verdadeiro
        if (podeInteragir && playerPerto && Input.GetKeyDown(KeyCode.F))
        {
            AlternarPorta();
        }
    }

    public void AlternarPorta()
    {
        aberta = !aberta;

        if (aberta && !eventoDisparado)
        {
            eventoDisparado = true;
            if (bummmm != null) bummmm.Play();
            if (lanterna != null) lanterna.SetActive(false);

            if (it != null)
            {
                it.SetActive(true); 
                if (animadorInimigo != null)
                {
                    animadorInimigo.SetTrigger(nomeDoTrigger);
                    StartCoroutine(FinalizarAnimacao());
                }
                Destroy(it, 5f);
            }
        }
    }

    IEnumerator FinalizarAnimacao()
    {
        yield return new WaitForSeconds(tempoParaTerminar);
        if (animadorInimigo != null)
        {
            animadorInimigo.SetBool(nomeDaBool, true);
        }
    }

    void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Player")) playerPerto = true;
    }

    void OnTriggerExit(Collider col)
    {
        if (col.CompareTag("Player")) playerPerto = false;
    }
}