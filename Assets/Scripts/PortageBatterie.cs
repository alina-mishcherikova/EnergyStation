using UnityEngine;
using System;

public class PortageBatterie : MonoBehaviour
{
    [SerializeField] private Transform supportBatterie;

    private Batterie batteriePortee;

    public event Action BatterieRougeRamassee;

    public bool PorteBatterie => batteriePortee != null;

    public void EssayerRamasser(Batterie batterie)
    {
        if (!isActiveAndEnabled)
            return;

        if (batterie.EstRouge)
        {
            Destroy(batterie.gameObject);
            BatterieRougeRamassee?.Invoke();
            return;
        }

        if (PorteBatterie)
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
