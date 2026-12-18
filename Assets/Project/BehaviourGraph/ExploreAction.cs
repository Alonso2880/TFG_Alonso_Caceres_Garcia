using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ExploreAction", story: "[Agent] explore a [TargetPosition] in a [Radio]", category: "Action", id: "ba7f261595be71a5a8036d6d304ba4d2")]
public partial class ExploreAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Vector3> TargetPosition;
    [SerializeReference] public BlackboardVariable<float> Radio;
    protected override Status OnStart()
    {
        //Obtenemos la referencia a AgentTraits y a curiosity
        AgentTraits agentTraits = Agent.Value.GetComponent<AgentTraits>();
        float curiosity = agentTraits.Curiosity;

        Debug.Log("========== EXPLORE ACTION INICIADA ==========");
        //Comprobamos que el agente no es null
        if (Agent == null || Agent.Value == null)
        {
            Debug.LogError("Exploration: no se ha asignado el agente");
            return Status.Failure;
        }

        //Comprobamos que tenemos dónde guardar el destino
        if (TargetPosition == null)
        {
            Debug.LogError("Exploration: falta TargetPosition");
            return Status.Failure;
        }

        float radMin = curiosity >= 0.76f ? 60f : 20f;
        float extraMax = curiosity >= 0.76f ? 20f : 0f;

        //Le damos un valor al radio aleatorio entre 20 y 100
        float radio = Radio != null ? UnityEngine.Random.Range(radMin, (Radio + extraMax)) : 10f;

        //Intentamos encontrar un destino valido
        for (int i = 0; i < 15; i++)
        {
            // Dirección aleatoria en el plano horizontal
            Vector2 direction = UnityEngine.Random.insideUnitCircle.normalized;

            //Direccion aleatoria
            float distance = UnityEngine.Random.Range(radio * 0.4f, radio);

            Vector3 candidate = Agent.Value.transform.position + new Vector3(direction.x, 0f, direction.y) * distance;

            //Comprobar que el punto esta sobre el NavMesh
            if(NavMesh.SamplePosition (candidate, out NavMeshHit hit, 3f, NavMesh.AllAreas))
            {
                if(Vector3.Distance(Agent.Value.transform.position, hit.position) < 2f)
                {
                    continue;
                }

                TargetPosition.Value = hit.position;
                Debug.Log("Nuevo destiono de exploracion: " + hit.position);
                return Status.Success;
            }
        }
        Debug.LogWarning("Exploration, no se ha encontrado un destino valido");
        return Status.Failure;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

