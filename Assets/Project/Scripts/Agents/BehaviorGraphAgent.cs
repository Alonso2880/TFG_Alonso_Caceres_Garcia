using UnityEngine;
using Unity.Behavior;
using System;

public class BehaviorGraphAgent : MonoBehaviour
{
    [Header("Unity Behavior")]
    [SerializeField]
    private Unity.Behavior.BehaviorGraphAgent behaviorAgent; //Referencia al behaviour graph

    public GameObject baseGam;
    public Transform baseTransform;

    private bool graphStarted = false;
    private bool isActionRunning = false;

    public bool IsActionRunning => isActionRunning;

    private GoalType activeGoal;
    public GoalType ActiveGoal => activeGoal;

    private void Awake()
    {
        baseGam = GameObject.Find("CampInicial");

        if (baseGam == null)
            Debug.LogError("Campamento no encontrado");

        baseTransform = baseGam.gameObject.transform;
        Debug.Log("Coordenadas base: " + baseTransform.position);
    }
    public bool StartAction(ActionRequest request)
    {
        if (isActionRunning)
            return false;

        if (request == null || behaviorAgent == null)
        {
            Debug.LogError("Request o BehaviorGraphAgent no asignado");
            return false;
        }

        int goalValue; //0 = Eat, 1 = Drink, 2 = Rest, 3 = Explore

        switch (request.Goal)
        {
            case GoalType.Eat: goalValue = 0; break;
            case GoalType.Drink: goalValue = 1; break;
            case GoalType.Rest: goalValue = 2; break;
            case GoalType.Explore: goalValue = 3; break;
            default:
                Debug.LogWarning("Objetivo no soportado");
                return false;
        }

        Vector3 targetPosition = request.TargetPosition;

        if(request.Goal == GoalType.Rest)
        {
            if(baseTransform == null)
            {
                Debug.LogError("No se ha asignado la base");
                return false;
            }

            targetPosition = baseTransform.position;
        }

        //Asignamos las variables del blackboard
        bool goalSet = behaviorAgent.SetVariableValue<int>("CurrentGoal", goalValue);
        bool resourceSet = behaviorAgent.SetVariableValue<int>("TargentResourceId", request.ResourceID);

        bool positionSet = true;

        //Para explorar y descansar la posicion se calcula y se da respectivamente
        if (request.Goal != GoalType.Explore)
        {
            positionSet = behaviorAgent.SetVariableValue<Vector3>("TargetPosition", targetPosition);
        }

        bool statusSet = behaviorAgent.SetVariableValue<int>("ActionStatus", 1);

        if(!goalSet || !resourceSet || !positionSet || !statusSet)
        {
            Debug.LogError("No se han podido configurar todas las variables del Blackboard. Comprueba sus nombres y tipos ");
            return false;

        }
        
        //Guardamos el objetivo y bloqueamos nuevas acciones
        activeGoal = request.Goal;
        isActionRunning = true;

        Debug.Log("Iniciando acción: " + request.Goal);

        if (!graphStarted)
        {
            behaviorAgent.Start();
            graphStarted = true;
        }
        else
        {
            behaviorAgent.Restart();
        }

        return true;
    }

    //Metodo que llama al grafo cuando se termina
    public void FinishAction(bool success)
    {
        if (!isActionRunning)
            return;

        int finalStatus = success ? 2 : 3; //Asigna a finalStatus un valor dependiendo si success es true (si lo es le da 2, si no 3)

        behaviorAgent.SetVariableValue<int>("ActionStatus", finalStatus);

        //Establecemos CurrentGoal a -1 para reiniciar la variable
        bool goalSet = behaviorAgent.SetVariableValue<int>("CurrentGoal", -1);

        isActionRunning = false;

        Debug.Log(success ? "Accion terminada correctamente" : "La accion ha fallado");
    }

    public void CancelAction()
    {
        if (!isActionRunning)
            return;

        // Detiene la ejecución actual del grafo
        behaviorAgent.End();

        // Indicamos que la acción ha sido interrumpida
        behaviorAgent.SetVariableValue<int>("ActionStatus", 3);

        isActionRunning = false;

        Debug.Log("Acción interrumpida: " + activeGoal);
    }
}
