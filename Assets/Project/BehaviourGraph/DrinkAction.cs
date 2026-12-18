using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Drink", story: "[Agente] bebe [recurso]", category: "Action", id: "20b3616dffb61e146f1e69215915aeda")]
public partial class DrinkAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agente;
    [SerializeReference] public BlackboardVariable<int> Recurso;

    protected override Status OnStart()
    {
        Debug.Log("========== DRINK ACTION INICIADA ==========");

        //Comprobar que tenemos los datos necesarios
        if (Agente == null || Agente.Value == null)
        {
            Debug.LogError("Drink, no se ha asignado el agente");
            return Status.Failure;
        }

        //Buscar las necesidades del agente
        AgentsNeeds needs = Agente.Value.GetComponent<AgentsNeeds>();

        if (needs == null)
        {
            Debug.LogError("Drink, el agente no tiene AgentsNeeds");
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
        if (selectedResource == null)
        {
            Debug.LogWarning("Drink, no se ha encontrado el recurso");
            return Status.Failure;
        }

        //Comprobamos que es del tipo bebida
        if (selectedResource.type != "Water")
        {
            Debug.LogWarning("Drink, el recurso seleccionado no es agua");
            return Status.Failure;
        }

        //Comprobamos que no esta agotado
        if (selectedResource.IsDepleted || selectedResource.amountLeft <= 0)
        {
            Debug.LogWarning("Drink, el recurso esta agotado");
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
            Debug.LogWarning("Drink, no se ha podido consumir el recurso");
            return Status.Failure;
        }

        //Aplicar los efectos de la comida
        needs.ApplyResourcesEffects(selectedResource.Definition, selectedResource.gameObject);

        Debug.Log("El agente ha bebido correctamente");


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

