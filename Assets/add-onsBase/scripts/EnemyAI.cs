using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform player;
    public Animator anim;

    [Header("Visão Normal (No Escuro)")]
    public float raioSentidoCurto = 2f; // Reduzi para 2 metros (quase encostar)

    [Header("Deteção por Lanterna")]
    public float raioDeteccaoLanterna = 25f; 
    public float anguloDeCorte = 25f; // Ficou mais difícil dele ver (mais focado)

    [Header("Patrulha")]
    public Transform[] pontosPatrulha;
    private int pontoAtual = 0;

    [Header("Ajustes de Patrulha")]
    public float tempoEsperaNoPonto = 2f; // Quanto tempo ele fica parado em cada ponto
    private float cronometroEspera;
    private bool esperando = false;

    private enum Estado { Patrulhando, Perseguindo, Atacando }
    [SerializeField] private Estado estadoAtual = Estado.Patrulhando;

    void Start()
    {
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;
        if (anim == null) anim = GetComponent<Animator>();
        
        estadoAtual = Estado.Patrulhando; // Garante que começa patrulhando
        IrParaProximoPonto();
    }

    void Update()
    {
        float distancia = Vector3.Distance(player.position, transform.position);
        bool playerUsandoLanterna = ChecarLanternaDoPlayer();

        // --- LÓGICA DE DETECÇÃO (MUDANÇA AQUI) ---
        
        // 1. Se o player chegar MUITO perto, o monstro sente (independente de luz)
        if (distancia < raioSentidoCurto) 
        {
            if(estadoAtual != Estado.Perseguindo) Debug.Log("O monstro te sentiu pelo cheiro!");
            estadoAtual = Estado.Perseguindo;
        }
        // 2. Se o player usar a lanterna E apontar para o monstro
        else if (playerUsandoLanterna && distancia < raioDeteccaoLanterna)
        {
            if (EstaSendoIluminado())
            {
                if(estadoAtual != Estado.Perseguindo) Debug.Log("O monstro viu sua LANTERNA!");
                estadoAtual = Estado.Perseguindo;
            }
        }

        // MAQUINA DE ESTADOS
        switch (estadoAtual)
        {
            case Estado.Patrulhando:
                Patrulhar();
                break;
            case Estado.Perseguindo:
                Perseguir(distancia);
                break;
            case Estado.Atacando:
                Atacar(distancia);
                break;
        }

        ActualizarAnimacoes();
    }

    bool ChecarLanternaDoPlayer()
    {
        // Verifica se o jogador está com o item "Lanterna" selecionado no inventário
        bool estaComLanternaNaMao = InventoryManager.instance.GetItemNaMao() == "Lanterna";
        
        if (estaComLanternaNaMao && InventoryManager.instance.modeloLanternaNaMao != null)
        {
            // Verifica se a luz física (Spotlight) está ligada (Botão F)
            Light luz = InventoryManager.instance.modeloLanternaNaMao.GetComponentInChildren<Light>();
            return luz != null && luz.enabled;
        }
        return false;
    }

    bool EstaSendoIluminado()
    {
        Vector3 direcaoParaMonstro = (transform.position - player.position).normalized;
        float angulo = Vector3.Angle(Camera.main.transform.forward, direcaoParaMonstro);

        // Se o monstro estiver dentro do cone de visão da câmera
        if (angulo < anguloDeCorte)
        {
            RaycastHit hit;
            // Atira um raio da câmera para o monstro para ver se não tem parede no meio
            if (Physics.Raycast(Camera.main.transform.position, direcaoParaMonstro, out hit, raioDeteccaoLanterna))
            {
                if (hit.collider.gameObject == this.gameObject || hit.collider.transform.IsChildOf(this.transform))
                {
                    return true;
                }
            }
        }
        return false;
    }

   void Patrulhar()
{
    agent.speed = 2f;

    // Verifica se o agente chegou perto do destino OU se parou de se mover
    if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.5f)
    {
        if (!esperando)
        {
            esperando = true;
            cronometroEspera = tempoEsperaNoPonto;
            Debug.Log("Cheguei no ponto, esperando...");
        }
    }

    if (esperando)
    {
        cronometroEspera -= Time.deltaTime;
        if (cronometroEspera <= 0)
        {
            esperando = false;
            IrParaProximoPonto();
        }
    }
}

void IrParaProximoPonto()
{
    if (pontosPatrulha.Length == 0) return;

    // Define o destino
    agent.destination = pontosPatrulha[pontoAtual].position;
    
    Debug.Log("Indo para o Ponto: " + pontoAtual + " (Objeto: " + pontosPatrulha[pontoAtual].name + ")");

    // Aumenta o índice para o próximo ponto
    pontoAtual = (pontoAtual + 1) % pontosPatrulha.Length;
}

    void Perseguir(float distancia)
    {
        agent.speed = 5.5f;
        agent.SetDestination(player.position);

        if (distancia <= 2f) estadoAtual = Estado.Atacando;
        
        // Se desligar a lanterna e se afastar, o monstro perde o rastro e volta a patrulhar
        if (!ChecarLanternaDoPlayer() && distancia > 12f)
        {
            Debug.Log("O monstro te perdeu no escuro...");
            estadoAtual = Estado.Patrulhando;
            IrParaProximoPonto();
        }
    }

    void Atacar(float distancia)
    {
        agent.velocity = Vector3.zero;
        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));

        if (distancia > 2.5f) estadoAtual = Estado.Perseguindo;
        else anim.SetTrigger("Attack");
    }

    void ActualizarAnimacoes()
    {
        // Se o monstro estiver se movendo, a animação Speed será maior que 0
        anim.SetFloat("Speed", agent.velocity.magnitude);
    }
}