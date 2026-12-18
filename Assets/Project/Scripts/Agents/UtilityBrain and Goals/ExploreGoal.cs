using UnityEngine;

/*
 Componente que define la puntuacion que resultara en explorar
 */

public class ExploreGoal : IUtilityGoal
{
    [Header("Peso de las consideraciones")]
    private float weightExplore = 0.4f;
    private float weightCuriosity;

    //Mejor opcion
    private float scoreExplore = 0;

    public GoalType Type => GoalType.Explore;

    //Funcion para calcular la puntuacion
    public float Score (AgentContext context)
    {
        //Reiniciamos el candidato
        scoreExplore = 0;
        weightCuriosity = 0;

        //Puntuacion para explorar
        scoreExplore = GetweightCuriosity(context.agentTraits.Curiosity, context.agentTraits.Lazyness) + weightExplore;


        return scoreExplore;
    }

    //Funcion que comprueba si tiene sentido que el agente se plantee explorar ahora mismo
    public bool IsValid(AgentContext context)
    {
        return true;
    }

    public bool IsCritic(AgentContext context)
    {
        return true;
    }

    private float GetweightCuriosity(float curiosity, float lazyness)
    {
        float curiosityWeight = 0.15f + (curiosity * 0.35f);
        float lazynessWeight = 1f - (lazyness * 0.6f);

        weightCuriosity = curiosityWeight * lazynessWeight;

        return weightCuriosity;
    }

    public ActionRequest BuildRequest(AgentContext context)
    {

        ActionRequest request = new ActionRequest
        {
            Goal = GoalType.Explore
        };

        return request;
    }

}
