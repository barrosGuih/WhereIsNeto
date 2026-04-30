using UnityEngine;
using System.Collections.Generic;

public class PuzzleRitualManager : MonoBehaviour
{
    public static PuzzleRitualManager instance;

    [Header("Ordem Correta (IDs dos Pontos)")]
    public List<int> ordemCorreta = new List<int>();
    
    [Header("Referências")]
    // Arraste os 8 objetos de ponto de candelabro para esta lista no Inspector
    public List<CandelabraSpot> todosOsSpots = new List<CandelabraSpot>();

    private int passoAtual = 0;

    void Awake() { instance = this; }

    public void ProcessarCliqueVela(CandelabraSpot spot)
    {
        if (ordemCorreta.Count == 0) return;

        // VERIFICA SE ACERTOU A ORDEM
        if (ordemCorreta[passoAtual] == spot.idDoPonto)
        {
            spot.AcenderVela(); 
            passoAtual++;
            Debug.Log("<color=green>Sucesso!</color> Passo: " + passoAtual);

            if (passoAtual >= ordemCorreta.Count)
            {
                Debug.Log("<color=gold>RITUAL COMPLETADO!</color>");
                // Evento de vitória aqui
            }
        }
        else
        {
            // --- ERROU A ORDEM ---
            Debug.Log("<color=red>ERRO!</color> Ordem quebrada. Resetando velas...");
            ApagarTodasAsVelas();
            
            // =============================================================
            // COMENTÁRIO PARA FUTURO:
            // O monstro pode aparecer aqui por causa do erro.
            // =============================================================
        }
    }

    public void ApagarTodasAsVelas()
    {
        passoAtual = 0; // Volta o puzzle para o início

        foreach (CandelabraSpot spot in todosOsSpots)
        {
            spot.ApagarVela();
        }
    }

    public void ResetarRitual()
    {
        ApagarTodasAsVelas();
        Debug.Log("Ritual reiniciado completamente.");
    }
}