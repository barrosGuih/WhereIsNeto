using UnityEngine;
using System.Collections.Generic;

public class PuzzleRitualManager : MonoBehaviour
{
    public static PuzzleRitualManager instance;

    [Header("Ordem Correta (IDs dos Pontos)")]
    public List<int> ordemCorreta = new List<int>();
    private int passoAtual = 0;

    void Awake() { instance = this; }

    public void ProcessarCliqueVela(CandelabraSpot spot)
    {
        // Verifica se o ID do candelabro clicado é o próximo da lista
        if (ordemCorreta[passoAtual] == spot.idDoPonto)
        {
            spot.AcenderVela(); // MUDADO AQUI PARA COMBINAR
            passoAtual++;

            if (passoAtual >= ordemCorreta.Count)
            {
                Debug.Log("RITUAL COMPLETADO!");
                // O ritual terminou. Aqui você pode abrir uma porta secreta, etc.
            }
        }
        else
        {
            Debug.Log("Ordem errada! O ritual falhou.");
            
            // =============================================================
            // COMENTÁRIO PARA FUTURO:
            // Chamar o inimigo aqui ou tocar um som de erro.
            // =============================================================
        }
    }
}