using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ZoneLivraison : MonoBehaviour
{
    [SerializeField] private Renderer voyant;
    [SerializeField] private Material materiauActif;

    public int NombreBatteriesLivrees { get; private set; }

    private void OnTriggerEnter(Collider autre)
    {
        if (autre.attachedRigidbody == null ||
            !autre.attachedRigidbody.TryGetComponent(out PortageBatterie portage) ||
            !portage.EssayerLivrer())
        {
            return;
        }

        NombreBatteriesLivrees++;
        voyant.sharedMaterial = materiauActif;
    }
}
