using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
using StarterAssets;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Configurações de Vidas")]
    public int vidas = 3;
    public Image[] iconesCamas;
    public Color corCamaUsada = Color.black;

    [Header("Painéis de UI")]
    public GameObject painelTelaPreta;
    public GameObject textoLevantar; 

    [Header("Respawn")]
    public Transform pontoDaCama; // Objeto vazio EM CIMA da cama
    public GameObject player;
    public Animator playerAnim;

    [Header("Estado")]
    public bool estaNaCama = false;
    private bool processandoMorte = false;

    void Awake() { instance = this; }

    void Update()
    {
        // Voltou para ESPAÇO como você pediu
        if (estaNaCama && Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(LevantarDaCama());
        }
    }

    public void JogadorMorreu(Transform rostoInimigo)
    {
        if (vidas > 0 && !processandoMorte)
        {
            StartCoroutine(SequenciaMorte(rostoInimigo));
        }
    }

    IEnumerator SequenciaMorte(Transform alvoRosto)
    {
        processandoMorte = true;
        
        // Desativa o controle do player
        ThirdPersonController controller = player.GetComponent<ThirdPersonController>();
        controller.enabled = false;

        // Foco no rosto do inimigo
        float t = 0;
        while (t < 1.5f) {
            t += Time.deltaTime;
            Quaternion dir = Quaternion.LookRotation(alvoRosto.position - Camera.main.transform.position);
            Camera.main.transform.rotation = Quaternion.Slerp(Camera.main.transform.rotation, dir, t * 5f);
            yield return null;
        }

        painelTelaPreta.SetActive(true);
        vidas--;
        AtualizarCamasUI();

        yield return new WaitForSeconds(3.0f);

        if (vidas > 0) RespawnNaCama();
        else SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void RespawnNaCama()
    {
        // 1. Posiciona o player
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.transform.position = pontoDaCama.position;
        player.transform.rotation = pontoDaCama.rotation;
        cc.enabled = true;

        // 2. Animação de deitado
        playerAnim.Play("Cama_Idle");

        // 3. CORREÇÃO DA CÂMERA (Chama a função que criamos no Passo 1)
        ThirdPersonController controller = player.GetComponent<ThirdPersonController>();
        
        // Faz olhar para cima (Pitch -45) e na direção da cama (Yaw)
        float currentYaw = pontoDaCama.eulerAngles.y;
        controller.ForceCameraRotation(currentYaw, -45f);

        estaNaCama = true;
        painelTelaPreta.SetActive(false);
        if (textoLevantar != null) {
            textoLevantar.SetActive(true);
            // Se tiver um componente de texto, avisa que é Espaço
            var txt = textoLevantar.GetComponent<TMPro.TMP_Text>();
            if(txt != null) txt.text = "Aperte [ESPAÇO] para levantar";
        }
    }

    IEnumerator LevantarDaCama()
    {
        estaNaCama = false;
        if (textoLevantar != null) textoLevantar.SetActive(false);

        // Dispara o Trigger no Animator (Ajuste a transição para 1.5s ou 2s como conversamos)
        playerAnim.SetTrigger("Acordar");

        yield return new WaitForSeconds(2.0f);

        // Devolve o controle
        ThirdPersonController controller = player.GetComponent<ThirdPersonController>();
        controller.enabled = true;
        
        // Reseta a visão para o horizonte (0) para o mouse não bugar
        controller.ForceCameraRotation(player.transform.eulerAngles.y, 0f);

        processandoMorte = false;
    }

    void AtualizarCamasUI()
    {
        for (int i = 0; i < iconesCamas.Length; i++)
        {
            if (i >= vidas) iconesCamas[i].color = corCamaUsada;
        }
    }
}