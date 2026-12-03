using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ZoneLivraison : MonoBehaviour
{
    [SerializeField] private Renderer voyant;
    [SerializeField] private Material materiauActif;

    private Material materiauRepos;

    public event Action<int> BatterieLivree;

    public int NombreBatteriesLivrees { get; private set; }

    private void Awake()
    {
        materiauRepos = voyant.sharedMaterial;
    }

    public void ReinitialiserNiveau()
    {
        NombreBatteriesLivrees = 0;
        voyant.sharedMaterial = materiauRepos;
    }

    public int RetirerBatterieLivree()
    {
        NombreBatteriesLivrees = Mathf.Max(0, NombreBatteriesLivrees - 1);
        return NombreBatteriesLivrees;
    }

    private void OnTriggerEnter(Collider autre)
    {
        if (autre.attachedRigidbody == null ||
            !autre.attachedRigidbody.TryGetComponent(out PortageBatterie portage) ||
            !portage.EssayerLivrer())
        {
            return;
        }

        NombreBatteriesLivrees++;
        BatterieLivree?.Invoke(NombreBatteriesLivrees);
    }

    public void RestaurerEnergie()
    {
        voyant.sharedMaterial = materiauActif;
    }
}
