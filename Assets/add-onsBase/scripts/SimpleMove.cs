using UnityEngine;

public class SimpleMove : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    public Vector3 deslocamento = new Vector3(0, 0, 0.5f); 
    public float velocidade = 5f;
    public string nomeObjeto = "Gaveta";

    private Vector3 posFechado;
    private Vector3 posAberto;
    private bool estaAberto = false;
    private Vector3 targetPos;

    void Start()
    {
        posFechado = transform.localPosition;
        posAberto = posFechado + deslocamento;
        targetPos = posFechado;
    }

    void Update()
    {
        // Move suavemente
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, Time.deltaTime * velocidade);
    }

    public void ToggleAcao()
    {
        estaAberto = !estaAberto;
        targetPos = estaAberto ? posAberto : posFechado;
    }
}