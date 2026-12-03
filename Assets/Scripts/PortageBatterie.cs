using UnityEngine;

public class PortageBatterie : MonoBehaviour
{
    [SerializeField] private Transform supportBatterie;

    private Batterie batteriePortee;

    public bool PorteBatterie => batteriePortee != null;

    public void EssayerRamasser(Batterie batterie)
    {
        if (!isActiveAndEnabled || PorteBatterie)
            return;

        batterie.Attacher(supportBatterie);
        batteriePortee = batterie;
    }

    public bool EssayerLivrer()
    {
        if (!PorteBatterie)
            return false;

        Destroy(batteriePortee.gameObject);
        batteriePortee = null;
        return true;
    }

    public void OublierBatterie(Batterie batterie)
    {
        if (batteriePortee == batterie)
            batteriePortee = null;
    }
}
