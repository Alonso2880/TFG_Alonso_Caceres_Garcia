using NUnit.Framework;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
/*
Terminos:
-U_g: utilidad del objetivo. Es la puntuacion final que obtiene una accion. El agente elegira que hacer en base a estas puntuaciones
-c_i: consideracion individal. Es cada uno de los factores que influyen en la decision. Por ejemplo comer puede tener, hambre, confianza en el recurso, cercania...
-w_i: peso de cada consideracion. Indica cuanto importa cada consideracion (con el ejemplo de arriba el hambre tendra mas peso)
Estos tres son conceptos que forman la formula.

-c_dir: consideracion de la directiva del lider. Indica cuanto favorece una accion la orden/prioridad transmitida por el lider
-w_dir: peso de la directiva. Indica cuanto influye esa directiva en la puntuacion final. 
--La directiva nunca puede imponerse a una necesidad critica del agente--

La arquitectura es:
AgentContext
     |
     |
UtilityBrain (conectado a los cinco diferentes goals. Los goals consultaran AgentContext para saber las necesidades)
     |
     |
ActionRequest
     |
     |
ActionController/BehaviourGraphAgent
     |
     |
Agente en Unity
*/



public class UtilityBrain : MonoBehaviour, ISimulationTickable
{
    [Header("Referencias a sistemas")]
    [SerializeField] private AgentContext context;
    [SerializeField] private BehaviorGraphAgent behaviorGraphAgent;
    private SimulationManager simulationManager;

    [SerializeField] private InteractionsManager interactionsManager;

    private List<IUtilityGoal> goals = new List<IUtilityGoal>();

    private void Awake()
    {
        goals.Add(new EatGoal());
        goals.Add(new DrinkGoal());
        goals.Add(new RestGoal());
        goals.Add(new ExploreGoal());
        goals.Add(new SocializeGoal());
    }

    private void OnEnable()
    {
        simulationManager = FindAnyObjectByType<SimulationManager>();
        interactionsManager = FindAnyObjectByType<InteractionsManager>();

        if (simulationManager != null)
        {
            simulationManager.RegisterUtilityBrain(this);
        }
        else
        {
            Debug.LogError("No se ha encontrado SimulationContext");
        }
    }

    public void SimulationTick(float dt)
    {
        if (behaviorGraphAgent.IsActionRunning)
        {
            //Solo permitimos interrumpir la exploracion 
            if(behaviorGraphAgent.ActiveGoal == GoalType.Explore)
            {
                IUtilityGoal needGoal = GetBestNeedGoal(out ActionRequest needRequest);

                //Si hay una necesidad valida y un recurso disponible
                if(needGoal != null)
                {
                    behaviorGraphAgent.CancelAction();

                    behaviorGraphAgent.StartAction(needRequest);
                }
            }
            return;
        }

        //Si no hay ninguna accion en marcha, decidimos normalmente.
        EvaluateGoals();
    }

    //Codigo que evalua las diferentes acciones y devuelve la que tenga mayor puntuacion
    private void EvaluateGoals()
    {
        float bestScore = -1;
        IUtilityGoal bestGoal = null;

        foreach (IUtilityGoal goal in goals)
        {
            if (!goal.IsValid(context))
            {
                //Debug.Log(goal.Type + " no es válido");
                continue;
            }
                
            float score = goal.Score(context);

            Debug.Log(goal.Type + " tiene puntuación: " + score);

            if (score > bestScore)
            {
                bestScore = score;
                bestGoal = goal;
            }
        }

        if (bestGoal == null)
        {
            //Debug.Log("No hay ningún objetivo válido");
            return;
        }

        Debug.Log("Best goal es " + bestGoal);

        ActionRequest request = bestGoal.BuildRequest(context);

        if(bestGoal.Type == GoalType.Socialize)
        {
            interactionsManager.TryReservePair(this.gameObject, request.SocialPartner);
        }

        behaviorGraphAgent.StartAction(request);

        //actionController.ExecuteRequest(request);
    }

    //Codigo que se llama solo en caso de que se tenga que interrumpir una accion por necesidad mayor.
    //Lo que hace es comprobar si alguna accion es valida, si es necesaria para ejecutarse y si se conoce donde esta el recurso que puede cumplir este objetivo
    private IUtilityGoal GetBestNeedGoal(out ActionRequest bestRequest)
    {
        IUtilityGoal bestGoal = null;
        bestRequest = null;

        float bestScore = -1f;

        foreach (IUtilityGoal goal in goals)
        {
            //Comprobamos hambre y sed
            if(goal.Type != GoalType.Eat && goal.Type != GoalType.Drink)
            {
                continue;
            }

            if (!goal.IsCritic(context))
                continue;

            float score = goal.Score(context);

            ActionRequest request = goal.BuildRequest(context);

            //Si el agente no conoce un recurso no interrumpimos la exploracion
            if (request == null || request.ResourceID < 0)
                continue;

            if (score > bestScore)
            {
                bestScore = score;
                bestGoal = goal;
                bestRequest = request;
            }
        }
        return bestGoal;
    }

    
}
