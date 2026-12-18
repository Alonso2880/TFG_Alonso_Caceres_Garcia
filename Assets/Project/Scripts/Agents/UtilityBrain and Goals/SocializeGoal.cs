using System.Linq;
using UnityEngine;

public class SocializeGoal : IUtilityGoal
{
    private KnowledgeCommunicator knowledge;

    //Mejor Opcion
    private float bestScore;
    private int bestAgentID;
    private GameObject bestAgent;
    private Vector3 middlePoint;


    public GoalType Type => GoalType.Socialize;

    public float Score(AgentContext context)
    {
        //Reiniciamos las mejores opciones
        bestAgent = null;
        bestScore = 0f;
        bestAgentID = -1;
        middlePoint = Vector3.zero;

        //Valores del agente actual
        float socializeCurrentAgent = context.agentTraits.Sociability;
        float timeWithoutSocial = context.TimeWithoutSocial;

        float scoreSociability = 0;

        //El score del trait es la suma de los dos entre 2
        foreach (GameObject agents in context.GetAgents())
        {
            if (agents == context.Agent || agents == null)
                continue;

            //Referencias a componentes de los demas agentes
            AgentTraits agentTraits = agents.GetComponent<AgentTraits>();
            Character character = agents.GetComponent<Character>();
            AgentContext agentContext = agents.GetComponent<AgentContext>();

            //Score basado en el trait de sociabilidad de ambos agentes
            float scoreSocialComparation = (socializeCurrentAgent + agentTraits.Sociability) / 2;

            //Score basado en el tiempo que llevan los agentes sin sociabilizar
            float scoreTimeNoSocial = (timeWithoutSocial + agentContext.TimeWithoutSocial) / 2;

            //Score total
            float scoreSocialFinal = scoreSocialComparation + scoreTimeNoSocial;
            scoreSocialFinal = Mathf.Clamp01(scoreSocialFinal);
            
            if (scoreSocialFinal > bestScore)
            {
                bestScore = scoreSocialFinal;
                bestAgentID = character.ID;
                bestAgent = agents.gameObject;
            }
                
        }

        if (bestAgent == null)
            return 0f;

        //middlePoint = Vector3.Lerp(bestAgent.gameObject.transform.position, context.Agent.gameObject.transform.position, 0.5f);
        Vector3 AgentBCord = bestAgent.gameObject.transform.position;
        middlePoint = new Vector3((AgentBCord.x + 2), AgentBCord.y, (AgentBCord.z + 2));

        return bestScore;
    }

    public bool IsValid(AgentContext context)
    {
        //Comprobar que existe al menos un compañero valido
        return context.GetAgents().Any(agent =>
            agent != null && agent != context.Agent);
    }

    public bool IsCritic(AgentContext context)
    {
        if (context.GetAgents().Count() >= 2)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public ActionRequest BuildRequest(AgentContext context)
    {
        return new ActionRequest
        {
            Goal = GoalType.Socialize,

            //Poner aqui el lugar para a donde mandar 
            TargetPosition = middlePoint,

            SocialPartner = bestAgent
        };
    }
}
