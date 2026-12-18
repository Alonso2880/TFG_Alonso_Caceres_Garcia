using System;
using UnityEngine;

public class ResourceNode : MonoBehaviour
{
    public ResourceDefinition Definition;
    public string type;
    public float amountLeft;
    public bool IsDepleted = false;

    public int ID;

    public event Action<ResourceNode> ResourceConsumed;

    [Header("Reserva del recurso")]
    [SerializeField] private GameObject reservedBy;
    public bool IsTaken => reservedBy != null;

    private void Awake()
    {
        type = Definition.kind.ToString();
    }
    public bool Consume()
    {
        if (IsDepleted || amountLeft <= 0)
            return false;

        amountLeft -= 1;

        if(amountLeft <= 0)
        {
            amountLeft = 0;
            IsDepleted = true;
            ResourceConsumed?.Invoke(this);
        }
        return true;
    }

    public bool TryReserve(GameObject agent)
    {
        if(agent == null || IsDepleted)
        {
            return false;
        }

        //Si ya esta reservado, no se puede reservar
        if (reservedBy != null && reservedBy != agent)
            return false;

        reservedBy = agent;
        return true;
    }

    public bool IsReservedBy(GameObject agent)
    {
        return reservedBy == agent && agent != null;
    }

    public void ReleaseReservation(GameObject agent)
    {
        //Solo libera la reserva a quien la haya realizado
        if (reservedBy == agent)
            reservedBy = null;
    }
}
