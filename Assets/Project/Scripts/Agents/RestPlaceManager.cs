using UnityEngine;
/*
 Script que va a contralar el lugar en el que descansara el agente
 */

public class RestPlaceManager : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "BaseInicial")
        {
            MeshRenderer mesh = this.gameObject.GetComponent<MeshRenderer>();
            mesh.enabled = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "BaseInicial")
        {
            MeshRenderer mesh = this.gameObject.GetComponent<MeshRenderer>();
            mesh.enabled = true;
        }
    }
}
