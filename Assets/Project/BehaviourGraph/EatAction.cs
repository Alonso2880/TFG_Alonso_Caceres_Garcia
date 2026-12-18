using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Eat", story: "[Agente] come [recurso]", category: "Action", id: "596da149ebeb2b103d28598d0290ee99")]
public partial class EatAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agente;
    [SerializeReference] public BlackboardVariable<int> Recurso;

    protected override Status OnStart()
    {
        Debug.Log("========== EAT ACTION INICIADA ==========");

        //Comprobar que tenemos los datos necesarios
        if (Agente == null || Agente.Value == null)
        {
            Debug.LogError("Eat, no se ha asignado el agente");
            return Status.Failure; //En los nodos se devuelve Status.Failure para indicar que el sistema ha fallado
        }

        //Buscar las necesidades del agente
        AgentsNeeds needs = Agente.Value.GetComponent<AgentsNeeds>();
        
        if(needs == null)
        {
            Debug.LogError("Eat, el agente no tiene AgentNeeds");
            return Status.Failure;
        }

        //Buscar el recursos por su ID
        ResourceNode[] resources = UnityEngine.Object.FindObjectsOfType<ResourceNode>();

        ResourceNode selectedResource = null;

        foreach (ResourceNode resource in resources)
        {
            if(resource.ID == Recurso.Value)
            {
                selectedResource = resource;
                break;
            }
        }

        //Comprobamos que se ha encontrado el recurso
        if(selectedResource == null)
        {
            Debug.LogWarning("Eat, no se ha encontrado el recursos");
            return Status.Failure;
        }

        //Comprobamos que es del tipo comida
        if(selectedResource.type != "Food")
        {
            Debug.LogWarning("Eat, el recurso no es comida");
            return Status.Failure;
        }

        //Comprobamos que no esta agotado
        if(selectedResource.IsDepleted || selectedResource.amountLeft <= 0)
        {
            Debug.LogWarning("Eat, el recurso esta agotado");
            return Status.Failure;
        }

        // Comprobar que este agente tiene la reserva.
        if (!selectedResource.IsReservedBy(Agente.Value))
        {
            Debug.LogWarning("Eat, el agente no tiene reservado este recurso");
            return Status.Failure;
        }


        //Cosume una unidad
        bool consumed = selectedResource.Consume();

        if (!consumed)
        {
            Debug.LogWarning("Eat, no se ha podido consumir el recurso");
            return Status.Failure;
        }

        //Aplicar los efectos de la comida
        needs.ApplyResourcesEffects(selectedResource.Definition, selectedResource.gameObject);
        Debug.Log("El agente ha comido correctamente");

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

