using UnityEngine;
using UnityEngine.AI;
using StarterAssets; // Namespace necessário para ler os dados do Player

public class EnemyAI : MonoBehaviour
{
    [Header("Referências")]
    public NavMeshAgent agent;
    public Transform player;
    public Animator anim;
    private ThirdPersonController playerController;
    public Transform pontoDoRosto;

    [Header("Configurações de Audição")]
    public float sensibilidadeAuditiva = 1f; // Aumente para um monstro com ouvido apurado
    public float raioSentidoMínimo = 2.0f;  // Distância onde ele te sente de qualquer jeito (cheiro/presença)

    [Header("Ajustes de Movimento")]
    public float velocidadePatrulha = 2.5f;
    public float velocidadePerseguicao = 6f;
    public float velocidadeRotacao = 10f; 

    [Header("Ajustes de Ataque")]
    public float raioAtaque = 3.2f;       
    public float intervaloEntreAtaques = 1.2f; 
    private float cronometroAtaque;

    [Header("Patrulha")]
    public Transform[] pontosPatrulha;
    private int pontoAtual = 0;
    public GameObject prefabFumaça; 

    private enum Estado { Patrulhando, Perseguindo, Atacando }
    [SerializeField] private Estado estadoAtual = Estado.Patrulhando;

    void Start()
    {
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;
        
        // Pega a referência do script de controle do jogador
        playerController = player.GetComponent<ThirdPersonController>();
        
        if (anim == null) anim = GetComponent<Animator>();

        if (agent != null) 
        {
            agent.stoppingDistance = 0f; 
            agent.acceleration = 60f; 
            agent.angularSpeed = 0f; 
        }

        estadoAtual = Estado.Patrulhando;
        IrParaProximoPonto();
    }

    void Update()
    {
        if (SimpleEmoteManager.instance != null && SimpleEmoteManager.instance.estaDancando)
        {
            PararTotalmente();
            return;
        }

        float distancia = Vector3.Distance(player.position, transform.position);
        
        // --- LÓGICA DE AUDIÇÃO ---
        bool ouviuJogador = ChecarAudição(distancia);

        // MÁQUINA DE DECISÃO
        if (distancia <= raioAtaque) 
        {
            estadoAtual = Estado.Atacando;
        }
        else if (ouviuJogador) 
        {
            if (estadoAtual == Estado.Atacando) AbortarAtaque();
            estadoAtual = Estado.Perseguindo;
        }
        else if (estadoAtual == Estado.Perseguindo && !ouviuJogador && distancia > 8f)
        {
            // Se ele não ouve mais e o player está longe, volta a patrulhar
            estadoAtual = Estado.Patrulhando;
            IrParaProximoPonto();
        }

        // EXECUÇÃO DOS ESTADOS
        switch (estadoAtual)
        {
            case Estado.Patrulhando: Patrulhar(); break;
            case Estado.Perseguindo: Perseguir(); break;
            case Estado.Atacando: LógicaAtaque(distancia); break;
        }

        anim.SetFloat("Speed", agent.velocity.magnitude);
    }

    bool ChecarAudição(float distancia)
    {
        // Se o player estiver colado, detecta de qualquer jeito
        if (distancia < raioSentidoMínimo) return true;

        // Se o script do player não for encontrado, usa detecção padrão
        if (playerController == null) return distancia < 5f;

        // Pega o raio de barulho que o player está emitindo agora
        // (Certifique-se de que o ThirdPersonController tenha a variável CurrentNoiseRadius)
        float barulhoDoJogador = playerController.CurrentNoiseRadius;

        // O monstro ouve se a distância dele até o player for menor que o barulho gerado
        return distancia < (barulhoDoJogador * sensibilidadeAuditiva);
    }

   
    void LógicaAtaque(float distancia)
    {
        // Se o player fugir enquanto ele tenta atacar
        if (distancia > raioAtaque)
        {
            AbortarAtaque();
            return;
        }

        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        VirarParaAlvo(player.position);

        if (Time.time >= cronometroAtaque)
        {
            anim.SetTrigger("Attack"); 
            cronometroAtaque = Time.time + intervaloEntreAtaques;

            // --- NOVIDADE: SE O ATAQUE PEGAR, CHAMA O JUMPSCARE ---
            // Chamamos o GameManager passando o ponto do rosto para a câmera focar
            if (GameManager.instance != null)
            {
                GameManager.instance.JogadorMorreu(pontoDoRosto);
            }
        }
    }

    void AbortarAtaque()
    {
        agent.isStopped = false;
        anim.ResetTrigger("Attack"); 
        anim.CrossFade("Movimentacao", 0.1f); 
    }

    void Perseguir()
    {
        agent.isStopped = false;
        agent.speed = velocidadePerseguicao;
        agent.SetDestination(player.position);
        VirarParaAlvo(agent.steeringTarget);
    }

    void Patrulhar()
    {
        agent.isStopped = false;
        agent.speed = velocidadePatrulha;
        VirarParaAlvo(agent.steeringTarget);

        if (!agent.pathPending && agent.remainingDistance <= 0.8f)
            IrParaProximoPonto();
    }

    void IrParaProximoPonto()
    {
        if (pontosPatrulha.Length == 0) return;
        agent.SetDestination(pontosPatrulha[pontoAtual].position);
        pontoAtual = (pontoAtual + 1) % pontosPatrulha.Length;
    }

    void VirarParaAlvo(Vector3 alvo)
    {
        Vector3 direcao = (alvo - transform.position).normalized;
        if (direcao != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direcao.x, 0, direcao.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * velocidadeRotacao);
        }
    }

    void PararTotalmente()
    {
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        anim.SetFloat("Speed", 0);
    }

    public void BanirInimigo()
{
    // 1. Cria a fumaça na posição atual do monstro
    if (prefabFumaça != null)
    {
        GameObject fumaça = Instantiate(prefabFumaça, transform.position, Quaternion.identity);
        Destroy(fumaça, 3f); // Remove a fumaça depois de 3 segundos
    }

    // 2. Escolhe um ponto de patrulha aleatório que esteja longe do player
    if (pontosPatrulha.Length > 0)
    {
        int indiceAleatorio = Random.Range(0, pontosPatrulha.Length);
        Vector3 novaPosicao = pontosPatrulha[indiceAleatorio].position;

        // 3. Teletransporta o NavMeshAgent (O comando Warp é essencial para NavMesh)
        agent.Warp(novaPosicao);
        
        // 4. Reseta o estado para patrulha
        estadoAtual = Estado.Patrulhando;
        Debug.Log("O monstro foi banido para: " + pontosPatrulha[indiceAleatorio].name);
    }
}
}