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

    void Start()
    {
        if (modeloReal) modeloReal.SetActive(false);
        if (modeloFantasma) modeloFantasma.SetActive(false);
        if (efeitoFogo) efeitoFogo.SetActive(false);
    }

    // Liga ou desliga a sombra (fantasma)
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
        Debug.Log("Candelabro colocado no ponto " + idDoPonto);
    }

    public void TentarAcender()
    {
        if (!jaColocado || estaAceso) return;

        // Pergunta ao PuzzleRitualManager se é a vez deste ID
        if (PuzzleRitualManager.instance != null)
        {
            PuzzleRitualManager.instance.ProcessarCliqueVela(this);
        }
    }

    public void AcenderVela()
    {
        estaAceso = true;
        if (efeitoFogo != null) efeitoFogo.SetActive(true);
        Debug.Log("Vela acesa via Manager!");
    }
}