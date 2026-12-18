using System.Collections.Generic;
using UnityEngine;

public class InteractionsManager : MonoBehaviour
{
    //Cada agente reservado tiene a su compannero
    [HideInInspector] public Dictionary<GameObject, GameObject> reservedAgents = new();

    //Referencia a la pareja del Agente
    public GameObject partnerAgent;
    public GameObject mainAgent;

    //Funcion para reservar una pareja
    public bool TryReservePair(GameObject agentA, GameObject agentB)
    {
        //Comprobaciones basica
        if (agentA == null || agentB == null || agentA == agentB)
        {
            if(agentA == null)
            {
                Debug.Log("A es null");
            }

            if (agentB == null)
            {
                Debug.Log("B es null");
            }

            if (agentA == agentB)
            {
                Debug.Log("A es B"); 
            }
            return false;
        }
            

        //Primero comprobamos si alguno ya participa en otra interaccion
        if(reservedAgents.ContainsKey(agentA) || reservedAgents.ContainsKey(agentB))
        {
            Debug.Log("Uno de los agentes ya esta reservado");
            return false;
        }

        mainAgent = agentA.gameObject;
        partnerAgent = agentB.gameObject;

        //Reservamos a los dos simultaneamente
        reservedAgents.Add(agentA, agentB);
        reservedAgents.Add(agentB, agentA);

        Debug.Log("Pareja reservada correctamente");
        return true;
    }

    public bool IsReserved(GameObject agent)
    {
        return agent != null && reservedAgents.ContainsKey(agent);
    }

    //Funcion para liberar una pareja
    public void ReleasePair(GameObject agent)
    {
        if (!reservedAgents.TryGetValue(agent, out GameObject partner))
            return;

        reservedAgents.Remove(agent);

        if (partner != null)
            reservedAgents.Remove(partner);

        partnerAgent = null;
        mainAgent = null;
    }
    //socialInteractionManager.ReleasePair(agentA);
}
