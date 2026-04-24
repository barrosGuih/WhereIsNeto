using UnityEngine;

public class TVInteraction : MonoBehaviour
{
    [Header("Objetos para Alternar")]
    public GameObject objetoDaTV;      // O plano de vídeo/tela dentro da TV
    public AudioSource somAmbiente1;   // Primeiro som (ex: chiado)
    public AudioSource somAmbiente2;   // Segundo som (ex: voz)

    [Header("Configurações")]
    public float distanciaInteracao = 3f;
    public KeyCode teclaInteracao = KeyCode.E;
    public GameObject player;

    [Header("UI (Opcional)")]
    public GameObject textoDeAjuda;    // Texto "Interagir [E]"

    private bool estaLigada = false;

    void Start()
    {
        // Garante que tudo comece desligado
        if (objetoDaTV) objetoDaTV.SetActive(false);
        if (somAmbiente1) somAmbiente1.Stop();
        if (somAmbiente2) somAmbiente2.Stop();
        if (textoDeAjuda) textoDeAjuda.SetActive(false);

        if (player == null) player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        if (player == null) return;

        // Calcula a distância entre o player e a TV
        float distancia = Vector3.Distance(transform.position, player.transform.position);

        if (distancia <= distanciaInteracao)
        {
            // Mostra o texto na tela se estiver perto
            if (textoDeAjuda) textoDeAjuda.SetActive(true);

            // Se apertar a tecla de interação
            if (Input.GetKeyDown(teclaInteracao))
            {
                AlternarTV();
            }
        }
        else
        {
            // Esconde o texto se se afastar
            if (textoDeAjuda) textoDeAjuda.SetActive(false);
        }
    }

    void AlternarTV()
    {
        estaLigada = !estaLigada; // Inverte o estado (se era true vira false e vice-versa)

        // Liga ou Desliga o objeto visual da tela
        if (objetoDaTV) objetoDaTV.SetActive(estaLigada);
        
        // Controla os áudios
        if (estaLigada)
        {
            if (somAmbiente1) somAmbiente1.Play();
            if (somAmbiente2) somAmbiente2.Play();
            Debug.Log("TV Ligada");
        }
        else
        {
            if (somAmbiente1) somAmbiente1.Stop();
            if (somAmbiente2) somAmbiente2.Stop();
            Debug.Log("TV Desligada");
        }
    }
}