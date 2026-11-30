using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Batterie : MonoBehaviour
{
    private void OnTriggerEnter(Collider autre)
    {
        if (autre.attachedRigidbody != null &&
            autre.attachedRigidbody.TryGetComponent(out PortageBatterie portage))
        {
            portage.EssayerRamasser(this);
        }
    }

    public void Attacher(Transform support)
    {
        GetComponent<BoxCollider>().enabled = false;
        transform.SetParent(support, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }
}
