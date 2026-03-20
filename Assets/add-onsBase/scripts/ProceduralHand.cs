using UnityEngine;

public class ProceduralHand : MonoBehaviour
{
    [Header("Configurações de Sway (Atraso)")]
    public float swayAmount = 0.02f;
    public float maxSwayAmount = 0.06f;
    public float swaySmoothing = 8f;

    [Header("Configurações de Respiração (Parado)")]
    public float idleBobSpeed = 2f;
    public float idleBobAmount = 0.01f;

    [Header("Configurações de Caminhada (Movimento)")]
    public float walkBobSpeed = 12f;
    public float walkBobAmount = 0.04f;
    public float strafeTiltAmount = 4f;

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private float timer;

    void Start()
    {
        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;
    }

    void Update()
    {
        // 1. PEGAR INPUTS
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        // 2. CÁLCULO DE SWAY (ATRASO AO OLHAR)
        float moveSwayX = -mouseX * swayAmount;
        float moveSwayY = -mouseY * swayAmount;
        moveSwayX = Mathf.Clamp(moveSwayX, -maxSwayAmount, maxSwayAmount);
        moveSwayY = Mathf.Clamp(moveSwayY, -maxSwayAmount, maxSwayAmount);

        Vector3 targetSwayPos = new Vector3(moveSwayX, moveSwayY, 0);

        // 3. CÁLCULO DE BOBBING (RESPIRAÇÃO E CAMINHADA)
        bool estaAndando = Mathf.Abs(moveX) > 0.1f || Mathf.Abs(moveY) > 0.1f;
        float speed = estaAndando ? walkBobSpeed : idleBobSpeed;
        float amount = estaAndando ? walkBobAmount : idleBobAmount;

        timer += Time.deltaTime * speed;
        
        // Movimento em onda (Seno para subir/descer, Cosseno para os lados)
        float bobX = estaAndando ? Mathf.Cos(timer) * amount : 0;
        float bobY = Mathf.Sin(timer) * amount;

        Vector3 targetBobPos = new Vector3(bobX, bobY, 0);

        // 4. CÁLCULO DE TILT (INCLINAÇÃO LATERAL)
        float tiltZ = -moveX * strafeTiltAmount;
        float tiltX = estaAndando ? Mathf.Sin(timer * 0.5f) * 2f : 0; // Balanço leve de rotação
        Quaternion targetRotation = initialRotation * Quaternion.Euler(tiltX, 0, tiltZ);

        // 5. APLICAR TUDO SUAVEMENTE
        // Posição: Posição Inicial + Atraso do Mouse + Balanço de Passo/Respiração
        transform.localPosition = Vector3.Lerp(transform.localPosition, initialPosition + targetSwayPos + targetBobPos, Time.deltaTime * swaySmoothing);
        
        // Rotação: Rotação Inicial + Inclinação de movimento
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * swaySmoothing);
    }
}