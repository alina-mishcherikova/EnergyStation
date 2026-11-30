using UnityEngine;

public class ApparitionBatteries : MonoBehaviour
{
    [SerializeField] private Batterie prefabBatterie;
    [SerializeField] private Transform[] pointsApparition;

    public void FaireApparaitre(int index)
    {
        Transform point = pointsApparition[index];
        Instantiate(prefabBatterie, point.position, point.rotation, transform);
    }
}
