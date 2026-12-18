using Unity.VisualScripting;
using UnityEngine;

public class PopulationManager : MonoBehaviour
{
    public GameObject AgentPrefab;
    public GameObject Spawner;

    [SerializeField] private CivilizationManager civManager;
    private int AgenteID = 1; //Variable donde se guarda el ID de los agentes

    //Metodo que crea un agente
    public void CreateAgent()
    {
        if (civManager.civilizations.Count == 0)
        {
            Debug.LogError("No hay ninguna civilizacion creada");
            return;
        }

        int CivID = civManager.civilizations[0].Civid; //Almaceno el ID de la civilizacion

        GameObject NewAgent = Instantiate(AgentPrefab, Spawner.transform.position, Spawner.transform.rotation); //Instancio el nuevo agente

        civManager.civilizations[0].poblacion.Add(NewAgent); //Guardo al agente en el CivilizationContext

        Character newCharacter = NewAgent.GetComponent<Character>(); //Obtengo referencia al componente character

        newCharacter.ID = AgenteID; //Asigno el ID personal
        newCharacter.CivilizationID = CivID; //Asigno el ID de la civilizacion
        AgenteID++; //Aumentamos el ID para el siguiente agente que se cree

        Debug.Log("Creado agente de ID " + newCharacter.ID + " y civilization id " + newCharacter.CivilizationID);

        //Obtenemos la referencia de AgentLife para subscribirnos al evento de muerto
        AgentLife agentlife = NewAgent.GetComponent<AgentLife>();

        if (agentlife != null)
        {
            agentlife.AgentDied += DeathAgent; //Nos subscribimos al evento
        }
        else
            Debug.LogError("El agente no tiene AgentLife");

        /*
         La siguiente parte es para asignar los traits, actualmente para probar el juego los traits se generaran de forma aleatoria. Mas adelante sera una mezcla entre
        herencia e influencia del jugador
         */

        AgentTraits agentTrait = NewAgent.GetComponent<AgentTraits>();

        agentTrait.Curiosity = GenerateGaussianTrait();
        agentTrait.Sociability = GenerateGaussianTrait();
        agentTrait.Caution = GenerateGaussianTrait();
        agentTrait.Lazyness = GenerateGaussianTrait();
    }


    //Metodo que elimina al agente y lo saca de las listas y los ticks
    public void DeathAgent(GameObject Agente)
    {
        //Recorremos la lista en busca del agente a eliminiar y lo eliminamos
        foreach(var civilization in civManager.civilizations)
        {
            civilization.poblacion.Remove(Agente);
        }

        Destroy(Agente); //Destruimos el agente
    }

    //Mediante la funcion gaussiana y la expresion Box-Muller calcularemos los valores de los traits mediante una distribucion estandar
    private float GenerateGaussianTrait()
    {
        //Definimos los parametros de la campana
        float media = 0.5f;
        float desviacion = 0.15f;

        float valor;

        //Generamos valores hasta obtener uno entre 0 y 1
        do
        {
            //Dos numeros aleatorios
            float u1 = Mathf.Max(1f - UnityEngine.Random.value, 0.000001f);
            float u2 = 1f - UnityEngine.Random.value;

            //Expresion de Box-Muller
            float z = Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Cos(2f * Mathf.PI * u2);

            valor = media + desviacion * z;

        } while (valor < 0f || valor > 1f);

        return valor;
    }
}
