using UnityEngine;

public class ApparitionBatteries : MonoBehaviour
{
    [SerializeField] private Batterie prefabBatterie;
    [SerializeField] private Transform[] pointsApparition;
    [SerializeField] private Vector2 zoneMin = new Vector2(-8f, -8f);
    [SerializeField] private Vector2 zoneMax = new Vector2(8f, 8f);

    private const float HauteurApparition = 0.42f;
    private static readonly Vector3 DemiTailleBatterie = new Vector3(0.3f, 0.35f, 0.25f);
    private Vector3 dernierePosition;
    private bool aPositionPrecedente;
    private int dernierIndex;

    public void FaireApparaitre(int index)
    {
        dernierIndex = index;
        Vector3 position = TrouverPositionAleatoire();
        dernierePosition = position;
        aPositionPrecedente = true;
        Batterie batterie = Instantiate(prefabBatterie, position, Quaternion.identity, transform);
        batterie.Expiree += ApresExpiration;
    }

    private void ApresExpiration(Batterie batterie)
    {
        batterie.Expiree -= ApresExpiration;
        FaireApparaitre(dernierIndex);
    }

    private Vector3 TrouverPositionAleatoire()
    {
        Vector3 positionAleatoire = Vector3.zero;
        for (int essai = 0; essai < 30; essai++)
        {
            positionAleatoire = new Vector3(
                Random.Range(zoneMin.x, zoneMax.x),
                HauteurApparition,
                Random.Range(zoneMin.y, zoneMax.y));

            bool emplacementLibre = !Physics.CheckBox(positionAleatoire, DemiTailleBatterie,
                Quaternion.identity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            bool positionDifferente = !aPositionPrecedente ||
                (positionAleatoire - dernierePosition).sqrMagnitude > 4f;

            if (emplacementLibre && positionDifferente)
                return positionAleatoire;
        }

        // Even when the arena is crowded, keep using a fresh random position instead of
        // repeatedly falling back to one of the same few preset points.
        return positionAleatoire;
    }
}
