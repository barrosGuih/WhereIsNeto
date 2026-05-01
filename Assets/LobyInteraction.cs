using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LobbyInteraction : MonoBehaviour
{
    [Header("Distâncias")]
    public float distanciaAvistamento = 7f; // Aparece a bolinha vazia
    public float distanciaInteracao = 3f;   // Fica preenchida para interagir

    [Header("Referências da UI")]
    public GameObject grupoBolinhaVazia;
    public GameObject grupoBolinhaPreenchida;
    public GameObject startGame;
    
    [Header("Ação")]
    public UnityEngine.Events.UnityEvent acaoAoInteragir;

    private Transform player;
    private Canvas canvas;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        canvas = GetComponentInChildren<Canvas>();
        
        // Garante que comecem escondidos
        grupoBolinhaVazia.SetActive(false);
        grupoBolinhaPreenchida.SetActive(false);
        startGame.SetActive(false);
    }

    void Update()
    {
        if (player == null) return;

        float distancia = Vector3.Distance(transform.position, player.position);

        // 1. Lógica Visual
        if (distancia <= distanciaInteracao)
        {
            // Muito perto: Mostra preenchida
            grupoBolinhaVazia.SetActive(false);
            grupoBolinhaPreenchida.SetActive(true);
            startGame.SetActive(true);

            // Se apertar o botão de interação
            if (Input.GetKeyDown(KeyCode.E))
            {
                acaoAoInteragir.Invoke();
            }
        }
        else if (distancia <= distanciaAvistamento)
        {
            // Distância média: Mostra apenas o contorno
            grupoBolinhaVazia.SetActive(true);
            grupoBolinhaPreenchida.SetActive(false);
            startGame.SetActive(false);
        }
        else
        {
            // Longe demais: Esconde tudo
            grupoBolinhaVazia.SetActive(false);
            grupoBolinhaPreenchida.SetActive(false);
            startGame.SetActive(false);
        }

        // 2. Fazer a bolinha sempre olhar para o jogador (Billboard)
        if (canvas.gameObject.activeSelf)
        {
            canvas.transform.LookAt(canvas.transform.position + Camera.main.transform.rotation * Vector3.forward,
                                   Camera.main.transform.rotation * Vector3.up);
        }
    }
}