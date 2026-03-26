using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Referências")]
    public NavMeshAgent agent;
    public Transform player;
    public Animator anim;

    [Header("Configurações de Visão")]
    public float raioSentidoCurto = 10f; 
    public float raioDeteccaoLanterna = 25f; 
    public float anguloDeCorte = 30f; 

    [Header("Ajustes de Patrulha")]
    public Transform[] pontosPatrulha;
    public float tempoEsperaNoPonto = 2f;
    private int pontoAtual = 0;
    private float cronometroEspera;
    private bool esperando = false;

    [Header("Ajustes de Ataque")]
    public float raioAtaque = 3.5f;       
    public float intervaloAtaque = 1.5f; 
    private float tempoUltimoAtaque;

    private enum Estado { Patrulhando, Perseguindo, Atacando }
    [SerializeField] private Estado estadoAtual = Estado.Patrulhando;

    void Start()
    {
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;
        if (anim == null) anim = GetComponent<Animator>();

        if (agent != null) 
        {
            // COLOCAMOS ZERO AQUI para o NavMesh nunca achar que o trabalho acabou
            agent.stoppingDistance = 0f; 
            agent.acceleration = 15f; 
        }

        estadoAtual = Estado.Patrulhando;
        IrParaProximoPonto();
    }

    void Update()
    {
        if (SimpleEmoteManager.instance != null && SimpleEmoteManager.instance.estaDancando)
        {
            PararMonstro();
            return;
        }

        float distancia = Vector3.Distance(player.position, transform.position);
        bool playerUsandoLanterna = ChecarLanternaDoPlayer();

        // --- LÓGICA DE SENSORES (Sempre ativa) ---
        if (distancia < raioSentidoCurto) 
        {
            // Se estiver perto, ele SEMPRE persegue, a menos que já esteja perto o suficiente para bater
            if (distancia <= raioAtaque) {
                estadoAtual = Estado.Atacando;
            } else {
                estadoAtual = Estado.Perseguindo;
            }
        }
        else if (playerUsandoLanterna && distancia < raioDeteccaoLanterna)
        {
            if (EstaSendoIluminado()) estadoAtual = Estado.Perseguindo;
        }

        // --- MÁQUINA DE ESTADOS ---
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

        // Sincroniza animação com a velocidade real do corpo
        if (anim != null && agent != null)
        {
            anim.SetFloat("Speed", agent.velocity.magnitude);
        }
    }

    void Patrulhar()
    {
        agent.isStopped = false;
        agent.speed = 2.5f;

        if (!agent.pathPending && agent.remainingDistance <= 0.5f)
        {
            if (!esperando) { esperando = true; cronometroEspera = tempoEsperaNoPonto; }
        }

        if (esperando)
        {
            cronometroEspera -= Time.deltaTime;
            if (cronometroEspera <= 0) { esperando = false; IrParaProximoPonto(); }
        }
    }

    void IrParaProximoPonto()
    {
        if (pontosPatrulha.Length == 0) return;
        agent.SetDestination(pontosPatrulha[pontoAtual].position);
        pontoAtual = (pontoAtual + 1) % pontosPatrulha.Length;
    }

    void Perseguir(float distancia)
    {
        agent.isStopped = false;
        agent.speed = 5.5f;
        agent.SetDestination(player.position);

        // Se o player entrar no raio de ataque, troca de estado imediatamente
        if (distancia <= raioAtaque)
        {
            estadoAtual = Estado.Atacando;
        }

        if (!ChecarLanternaDoPlayer() && distancia > 15f)
        {
            estadoAtual = Estado.Patrulhando;
            IrParaProximoPonto();
        }
    }

    void Atacar(float distancia)
    {
        // Se o player fugiu e ficou mais longe que o raio de ataque, volta a correr
        if (distancia > raioAtaque)
        {
            estadoAtual = Estado.Perseguindo;
            return;
        }

        // Freia o monstro totalmente para ele não "atravessar" o player
        agent.speed = 0.1f; 
        agent.velocity = Vector3.zero;

        // OBRIGA o monstro a encarar você, mesmo que você não se mexa
        Vector3 direcaoOlhar = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(direcaoOlhar);

        // DISPARA O ATAQUE (Independente da distância ser 0.5 ou 3.0)
        if (Time.time >= tempoUltimoAtaque + intervaloAtaque)
        {
            anim.SetTrigger("Attack"); 
            tempoUltimoAtaque = Time.time;
        }
    }

    void PararMonstro()
    {
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        anim.SetFloat("Speed", 0);
    }

    bool ChecarLanternaDoPlayer()
    {
        if (InventoryManager.instance == null) return false;
        bool estaComLanternaNaMao = InventoryManager.instance.GetItemNaMao() == "Lanterna";
        if (estaComLanternaNaMao && InventoryManager.instance.modeloLanternaNaMao != null)
        {
            if (InventoryManager.instance.modeloLanternaNaMao.activeSelf)
            {
                Light luz = InventoryManager.instance.modeloLanternaNaMao.GetComponentInChildren<Light>();
                return luz != null && luz.enabled;
            }
        }
        return false;
    }

    bool EstaSendoIluminado()
    {
        Vector3 direcaoParaMonstro = (transform.position - player.position).normalized;
        float angulo = Vector3.Angle(Camera.main.transform.forward, direcaoParaMonstro);
        if (angulo < anguloDeCorte)
        {
            RaycastHit hit;
            if (Physics.Raycast(Camera.main.transform.position, direcaoParaMonstro, out hit, raioDeteccaoLanterna))
            {
                if (hit.collider.gameObject == this.gameObject || hit.collider.transform.IsChildOf(this.transform)) return true;
            }
        }
        return false;
    }
}