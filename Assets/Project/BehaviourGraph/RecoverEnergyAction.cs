using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RecoverEnergy", story: "[Agente]", category: "Action", id: "34b0e7f35865ad189aefa3403cf1c079")]
public partial class RecoverEnergyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agente;

    protected override Status OnStart()
    {
        //Nos aseguramos que el agente es valido
        if (Agente == null || Agente.Value == null)
            return Status.Failure;

        //Referencia a agent need
        AgentsNeeds needs = Agente.Value.GetComponent<AgentsNeeds>();

        if (needs == null)
            return Status.Failure;

        //Recupera energia
        needs.RecoverEnergy(0.65f);

        Debug.Log("El agente ha recuperado energia");

        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

