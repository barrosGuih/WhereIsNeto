using UnityEngine;

public class CandelabraSpot : MonoBehaviour
{
    [Header("Configurações")]
    public int idDoPonto; 
    public bool jaColocado = false;
    public bool estaAceso = false;

    [Header("Referências Visuais")]
    public GameObject modeloReal;    
    public GameObject modeloFantasma; 
    public GameObject efeitoFogo;
    public Sprite iconeCandelabro; // Arraste o ícone do candelabro aqui para poder pegar de volta

    void Start()
    {
        if (modeloReal) modeloReal.SetActive(false);
        if (modeloFantasma) modeloFantasma.SetActive(false);
        if (efeitoFogo) efeitoFogo.SetActive(false);
    }

    public void SetFantasma(bool estado)
    {
        if (jaColocado) return;
        if (modeloFantasma != null) modeloFantasma.SetActive(estado);
    }

    public void ColocarCandelabro()
    {
        if (jaColocado) return;
        jaColocado = true;
        if (modeloReal) modeloReal.SetActive(true);
        if (modeloFantasma) modeloFantasma.SetActive(false);
        
        InventoryManager.instance.RemoverItemAtual(); 
    }

    public void RetirarCandelabro()
    {
        if (!jaColocado) return;

        // Tenta devolver para o inventário
        bool conseguiuPegar = InventoryManager.instance.AdicionarItem("Candelabro", iconeCandelabro);

        if (conseguiuPegar)
        {
            jaColocado = false;
            estaAceso = false;
            if (modeloReal) modeloReal.SetActive(false);
            if (efeitoFogo) efeitoFogo.SetActive(false);
            
            // Avisa o Manager para resetar o progresso do ritual (segurança)
            PuzzleRitualManager.instance.ResetarRitual();
            Debug.Log("Candelabro retirado do ponto " + idDoPonto);
        }
        else
        {
            Debug.Log("Inventário cheio! Não pode retirar.");
        }
    }

    public void TentarAcender()
    {
        if (!jaColocado || estaAceso) return;
        PuzzleRitualManager.instance.ProcessarCliqueVela(this);
    }

    public void AcenderVela()
    {
        estaAceso = true;
        if (efeitoFogo != null) efeitoFogo.SetActive(true);
    }

    public void ApagarVela()
{
    estaAceso = false;
    if (efeitoFogo != null) efeitoFogo.SetActive(false);
    Debug.Log("Vela " + idDoPonto + " apagada por erro na ordem.");
}
}