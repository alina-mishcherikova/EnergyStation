using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Batterie : MonoBehaviour
{
    [SerializeField] private bool estRouge;
    private const float DureeVie = 10f;

    public event Action<Batterie> Expiree;
    public bool EstRouge => estRouge;

    private void Start()
    {
        Invoke(nameof(Expirer), DureeVie);
    }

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
        CancelInvoke(nameof(Expirer));
        GetComponent<BoxCollider>().enabled = false;
        transform.SetParent(support, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    private void Expirer()
    {
        Expiree?.Invoke(this);
        PortageBatterie portage = GetComponentInParent<PortageBatterie>();
        if (portage != null)
            portage.OublierBatterie(this);
        Destroy(gameObject);
    }
}
