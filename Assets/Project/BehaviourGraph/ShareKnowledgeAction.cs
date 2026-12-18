using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ShareKnowledgeAction", story: "[Agent] share knowledge", category: "Action", id: "b656ffec9298782d4a98e996e01c5319")]
public partial class ShareKnowledgeAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    private KnowledgeCommunicator knowledgeCom;

    protected override Status OnStart()
    {
        knowledgeCom = Agent.Value.GetComponent<KnowledgeCommunicator>();
        knowledgeCom.ObteinKnowledge();
        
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

