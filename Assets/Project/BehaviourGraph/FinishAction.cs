using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FinishAction", story: "[Agente]", category: "Action", id: "788ce8175d545e7468bf85cfb6c07cd8")]
public partial class FinishAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agente;

    protected override Status OnStart()
    {
        Debug.Log("========== FINISH ACTION INICIADA ==========");
        //Comprobamos que agente no es null
        if (Agente == null || Agente.Value == null)
            return Status.Failure;

        //Obtenemos la referencia al BehaviourGraphAgent
        BehaviorGraphAgent bridge = Agente.Value.GetComponent<BehaviorGraphAgent>();

        //Nos aseguramos que bridge no sea null
        if (bridge == null)
            return Status.Failure;

        bridge.FinishAction(true);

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

