using UnityEngine;
using StarterAssets; // Para conversar com o ThirdPersonController

public class SimpleEmoteManager : MonoBehaviour
{
    public static SimpleEmoteManager instance;

    [Header("Câmeras")]
    public GameObject cameraPrincipal; // Arraste a Main Camera aqui
    public GameObject camera3Pessoa;   // Arraste a Camera_3Pessoa aqui
    public Transform pivotEmote;   
    public AudioSource macarena;    // Arraste o Pivot_Emote aqui

    [Header("Referências")]
    public Animator animator;
    public StarterAssetsInputs inputs; // Script de inputs da Unity

    [Header("Configurações de Giro")]
    public float sensibilidadeMouse = 2f;
    public float duracaoEmote = 5f;

    public bool estaDancando = false;
    private float rotacaoX = 0f;
    private float rotacaoY = 0f;

    void Awake() { instance = this; }

    void Update()
    {
        // Aperta 5 para começar
        if (Input.GetKeyDown(KeyCode.Alpha5) && !estaDancando)
        {
            StartCoroutine(RodarEmote());
        }

        // Se estiver dançando, controla o giro da câmera manual
        if (estaDancando)
        {
            ControlarCameraLivre();
            // Trava o movimento do Starter Assets
            inputs.move = Vector2.zero;
            inputs.sprint = false;
        }
    }

    void ControlarCameraLivre()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadeMouse;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadeMouse;

        rotacaoY += mouseX;
        rotacaoX -= mouseY;
        rotacaoX = Mathf.Clamp(rotacaoX, -20f, 45f); // Limita o ângulo de olhar para cima/baixo

        pivotEmote.localRotation = Quaternion.Euler(rotacaoX, rotacaoY, 0f);
    }

    System.Collections.IEnumerator RodarEmote()
    {
        estaDancando = true;

        // 1. Troca de câmeras
        cameraPrincipal.SetActive(false);
        camera3Pessoa.SetActive(true);
        macarena.Play();

        // 2. Toca animação
        animator.SetTrigger("Dance");

        // 3. Espera o tempo da dança
        yield return new WaitForSeconds(duracaoEmote);

        // 4. Volta ao normal
        camera3Pessoa.SetActive(false);
        cameraPrincipal.SetActive(true);
        macarena.Stop();
        
        // Reseta rotação do pivot para a próxima vez
        pivotEmote.localRotation = Quaternion.identity;
        rotacaoX = 0; rotacaoY = 0;

        estaDancando = false;
    }
}