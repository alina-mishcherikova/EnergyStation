using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Batterie : MonoBehaviour
{
    [SerializeField] private bool estRouge;
    private const float DureeVie = 10f;
    private BoxCollider colliderBatterie;
    private Vector2 zoneMin;
    private Vector2 zoneMax;
    private float intervalleChangementPosition;
    private float tempsAvantChangement;

    public event Action<Batterie> Expiree;
    public event Action<Batterie> Ramassee;
    public bool EstRouge => estRouge;

    private void Start()
    {
        colliderBatterie = GetComponent<BoxCollider>();
        tempsAvantChangement = intervalleChangementPosition;
        Invoke(nameof(Expirer), DureeVie);
    }

    private void Update()
    {
        if (estRouge || intervalleChangementPosition <= 0f || !colliderBatterie.enabled)
            return;

        tempsAvantChangement -= Time.deltaTime;
        if (tempsAvantChangement > 0f)
            return;

        ChangerPosition();
        tempsAvantChangement = intervalleChangementPosition;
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
        Ramassee?.Invoke(this);
    }

    public void ConfigurerMouvement(float intervalle, Vector2 min, Vector2 max)
    {
        intervalleChangementPosition = intervalle;
        zoneMin = min;
        zoneMax = max;
    }

    private void ChangerPosition()
    {
        for (int essai = 0; essai < 20; essai++)
        {
            Vector3 position = new Vector3(
                UnityEngine.Random.Range(zoneMin.x, zoneMax.x),
                transform.position.y,
                UnityEngine.Random.Range(zoneMin.y, zoneMax.y));

            colliderBatterie.enabled = false;
            bool emplacementLibre = !Physics.CheckBox(position, new Vector3(0.3f, 0.35f, 0.25f),
                Quaternion.identity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
            colliderBatterie.enabled = true;

            if (emplacementLibre && (position - transform.position).sqrMagnitude > 4f)
            {
                transform.position = position;
                return;
            }
        }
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
