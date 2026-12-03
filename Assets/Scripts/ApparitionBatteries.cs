using UnityEngine;

public class ApparitionBatteries : MonoBehaviour
{
    [SerializeField] private Batterie prefabBatterie;
    [SerializeField] private Batterie prefabBatterieRouge;
    [SerializeField] private Transform[] pointsApparition;
    [SerializeField] private Vector2 zoneMin = new Vector2(-8f, -8f);
    [SerializeField] private Vector2 zoneMax = new Vector2(8f, 8f);

    private const float HauteurApparition = 0.42f;
    private static readonly Vector3 DemiTailleBatterie = new Vector3(0.3f, 0.35f, 0.25f);
    private Vector3 dernierePosition;
    private bool aPositionPrecedente;
    private bool prochainePositionOpposee;
    private Vector3 positionExpiree;
    private int dernierIndex;
    private float tempsAvantBatterieRouge = 5f;
    private float intervalleChangementBleue = 7f;
    private bool apparitionsArretees;
    private Batterie batterieBleueActive;

    private void Awake()
    {
        if (prefabBatterieRouge == null)
            prefabBatterieRouge = Resources.Load<Batterie>("BatterieRouge");

        if (prefabBatterieRouge == null)
            Debug.LogError("Impossible de charger le prefab BatterieRouge depuis Assets/Resources.", this);
    }

    private void Update()
    {
        if (apparitionsArretees || prefabBatterieRouge == null)
            return;

        tempsAvantBatterieRouge -= Time.deltaTime;
        if (tempsAvantBatterieRouge > 0f)
            return;

        CreerBatterieRouge();
        float intervalle = Mathf.Max(2f, 5f - dernierIndex * 0.5f);
        tempsAvantBatterieRouge = Random.Range(intervalle, intervalle + 2f);
    }

    public void DefinirProgression(int nombre)
    {
        dernierIndex = nombre;
    }

    public void Arreter()
    {
        apparitionsArretees = true;
        CancelInvoke(nameof(CreerBatterie));
    }

    public void FaireApparaitre(int index)
    {
        if (apparitionsArretees)
            return;

        dernierIndex = index;
        CancelInvoke(nameof(CreerBatterie));
        float delai = Mathf.Max(0.5f, 2.5f - index * 0.5f);
        Invoke(nameof(CreerBatterie), delai);
    }

    private void CreerBatterie()
    {
        if (apparitionsArretees || prefabBatterie == null)
            return;

        Vector3 position = TrouverPositionAleatoire(prochainePositionOpposee);
        prochainePositionOpposee = false;
        dernierePosition = position;
        aPositionPrecedente = true;
        batterieBleueActive = Instantiate(prefabBatterie, position, Quaternion.identity, transform);
        batterieBleueActive.Expiree += ApresExpiration;
        batterieBleueActive.Ramassee += ApresRamassageBleu;
        batterieBleueActive.ConfigurerMouvement(intervalleChangementBleue, zoneMin, zoneMax);

        // Make a red battery visible from the first wave, then keep spawning them on their own timer.
        CreerBatterieRouge();
    }

    private void CreerBatterieRouge()
    {
        if (apparitionsArretees)
            return;

        if (prefabBatterieRouge == null)
        {
            Debug.LogError("Le prefab de batterie rouge n'est pas assigné dans ApparitionBatteries.", this);
            return;
        }

        Vector3 position = TrouverPositionAleatoire(false);
        Instantiate(prefabBatterieRouge, position, Quaternion.identity, transform);
    }

    private void ApresExpiration(Batterie batterie)
    {
        batterie.Expiree -= ApresExpiration;
        batterie.Ramassee -= ApresRamassageBleu;
        if (batterieBleueActive == batterie)
            batterieBleueActive = null;
        positionExpiree = batterie.transform.position;
        prochainePositionOpposee = true;
        FaireApparaitre(dernierIndex);
    }

    private void ApresRamassageBleu(Batterie batterie)
    {
        intervalleChangementBleue = Mathf.Max(0.3f, intervalleChangementBleue - 0.2f);
        batterie.ConfigurerMouvement(intervalleChangementBleue, zoneMin, zoneMax);
    }

    private Vector3 TrouverPositionAleatoire(bool positionOpposee)
    {
        Vector2 min = zoneMin;
        Vector2 max = zoneMax;

        if (positionOpposee)
        {
            min.x = positionExpiree.x >= 0f ? zoneMin.x : Mathf.Max(zoneMin.x, 3f);
            max.x = positionExpiree.x >= 0f ? Mathf.Min(zoneMax.x, -3f) : zoneMax.x;
            min.y = positionExpiree.z >= 0f ? zoneMin.y : Mathf.Max(zoneMin.y, 3f);
            max.y = positionExpiree.z >= 0f ? Mathf.Min(zoneMax.y, -3f) : zoneMax.y;
        }

        Vector3 positionAleatoire = Vector3.zero;
        for (int essai = 0; essai < 30; essai++)
        {
            positionAleatoire = new Vector3(
                Random.Range(min.x, max.x),
                HauteurApparition,
                Random.Range(min.y, max.y));

            bool emplacementLibre = !Physics.CheckBox(positionAleatoire, DemiTailleBatterie,
                Quaternion.identity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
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
