using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class KnowledgeCommunicator : MonoBehaviour, ISimulationTickable
{
    //Referencias a otros sistemas
    private CivilizationManager civilizationManager;
    private InteractionsManager interactions;
    private SimulationManager simulationManager;

    [SerializeField] public List<GameObject> agentsObserved = new();

    private Character character;
    
    private int civilizationID;

    private void OnEnable()
    {
        character = this.gameObject.GetComponent<Character>();
        civilizationID = character.CivilizationID;

        civilizationManager = FindAnyObjectByType<CivilizationManager>();
        simulationManager = FindAnyObjectByType<SimulationManager>();
        interactions = FindAnyObjectByType<InteractionsManager>();

        if (simulationManager != null)
        {
            simulationManager.RegisterKnowledgeCommunicator(this);
        }
        else
        {
            Debug.LogError("No se ha encontrado SimulationContext");
        }
    }


    public void SimulationTick(float dt)
    {
        DetectOtherAgents();
    }

    private void DetectOtherAgents()
    {
        foreach(GameObject Agent in civilizationManager.civilizations[civilizationID].poblacion)
        {
            float distancia = Vector3.Distance(Agent.gameObject.transform.position, this.gameObject.transform.position);

            if(distancia <= 40)
            {
                if (!agentsObserved.Contains(Agent.gameObject))
                {
                    agentsObserved.Add(Agent.gameObject);
                }
                
            }
            else
            {
                agentsObserved.Remove(Agent.gameObject);
            }
        }
    }

    public void ObteinKnowledge()
    {
        
        //Obtenemos el componente AgentMemory 
        AgentMemory partnerMemory = interactions.partnerAgent.GetComponent<AgentMemory>();
        AgentMemory mainMemory = interactions.mainAgent.GetComponent<AgentMemory>();


        //Comprobamos que los agentes tenga el componente
        if(partnerMemory == null || mainMemory == null)
        {
            Debug.LogWarning("Los agentes no tiene AgentMemory");
            return;
        }

        //Accedemos a la memoria de uno u otro dependiendo de quien
        if(this.gameObject != interactions.partnerAgent.gameObject)
        {
            Debug.Log("Soy " + this.gameObject + " y voy a recibir informacion de " + interactions.partnerAgent.gameObject);
            //Obtenemos sus beliefs
            foreach (Belief belief in partnerMemory.GetAllBeliefs())
            {
                if (belief.kind == BeliefKind.Location)
                {
                    mainMemory.UpdateBeliefLocation(belief.subjectId, belief.estimatedValue, belief.confidence, belief.lastUpdateTime, EvidenceSource.Report, belief.sourceAgentId);
                }
            }

            //Obtenemos todos sus ResourceKnowledge
            foreach (ResourceKnowledge resource in partnerMemory.GetKnownResources())
            {
                mainMemory.UpdateResourceKnowledge(resource.resourceID, resource.estimaedQuantity, resource.lastObersvationTime, resource.type);
            }
        }


        if(this.gameObject != interactions.mainAgent.gameObject)
        {
            Debug.Log("Soy " + this.gameObject + " y voy a recibir informacion de " + interactions.mainAgent.gameObject);
            //Obtenemos sus beliefs
            foreach (Belief belief in mainMemory.GetAllBeliefs())
            {
                if (belief.kind == BeliefKind.Location)
                {
                    partnerMemory.UpdateBeliefLocation(belief.subjectId, belief.estimatedValue, belief.confidence, belief.lastUpdateTime, EvidenceSource.Report, belief.sourceAgentId);
                }
            }

            //Obtenemos todos sus ResourceKnowledge
            foreach (ResourceKnowledge resource in mainMemory.GetKnownResources())
            {
                partnerMemory.UpdateResourceKnowledge(resource.resourceID, resource.estimaedQuantity, resource.lastObersvationTime, resource.type);
            }
        }


    }
}
