using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GestionPartie : MonoBehaviour
{
    private const int Objectif = 5;
    private const float Duree = 90f;

    [SerializeField] private ApparitionBatteries apparitionBatteries;
    [SerializeField] private ZoneLivraison zoneLivraison;
    [SerializeField] private DeplacementRobot deplacement;
    [SerializeField] private PortageBatterie portage;
    [SerializeField] private Text texteTemps;
    [SerializeField] private Text texteLivraisons;
    [SerializeField] private Image barreProgression;
    [SerializeField] private Text texteResultat;
    [SerializeField] private Text texteConsigne;

    [Header("Sons")]
    [SerializeField] private AudioSource sourceAudio;
    [SerializeField] private AudioClip sonRamassage;
    [SerializeField] private AudioClip sonLivraison;
    [SerializeField] private AudioClip sonVictoire;
    [SerializeField] private AudioClip sonDefaite;

    private float tempsRestant = Duree;
    private bool partieTerminee;
    private int secondesAffichees = -1;
    private bool portageAffiche;

    private void OnEnable()
    {
        zoneLivraison.BatterieLivree += ApresLivraison;
        portage.BatterieRougeRamassee += ApresBatterieRouge;
    }

    private void OnDisable()
    {
        zoneLivraison.BatterieLivree -= ApresLivraison;
        portage.BatterieRougeRamassee -= ApresBatterieRouge;
    }

    private void Awake()
    {
        if (barreProgression == null)
        {
            GameObject objetBarre = GameObject.Find("BarreProgressionRemplissage");
            if (objetBarre != null)
                barreProgression = objetBarre.GetComponent<Image>();
        }
    }

    private void Start()
    {
        ActualiserTemps();
        ActualiserLivraisons(0);
        ActualiserConsigne();
        apparitionBatteries.FaireApparaitre(0);
    }

    private void Update()
    {
        if (partieTerminee)
        {
            if (Input.GetKeyDown(KeyCode.R))
                Recommencer();
            return;
        }

        tempsRestant = Mathf.Max(0f, tempsRestant - Time.deltaTime);
        ActualiserTemps();
        if (portageAffiche != portage.PorteBatterie)
        {
            ActualiserConsigne();
            if (portageAffiche)
                sourceAudio.PlayOneShot(sonRamassage);
        }

        if (tempsRestant <= 0f)
            Terminer(false);
    }

    private void ActualiserTemps()
    {
        int secondes = Mathf.CeilToInt(tempsRestant);
        if (secondes == secondesAffichees)
            return;

        secondesAffichees = secondes;
        texteTemps.text = $"Temps  {secondes / 60:00}:{secondes % 60:00}";
        texteTemps.color = secondes <= 10 ? new Color32(233, 92, 101, 255) : Color.white;
    }

    private void ActualiserConsigne()
    {
        portageAffiche = portage.PorteBatterie;
        texteConsigne.text = portageAffiche
            ? "Retournez au générateur"
            : "Trouvez la batterie";
    }

    private void ActualiserLivraisons(int nombre)
    {
        texteLivraisons.text = $"Batteries  {nombre} / {Objectif}";
        if (barreProgression != null)
            barreProgression.fillAmount = (float)nombre / Objectif;
    }

    private void ApresLivraison(int nombre)
    {
        ActualiserLivraisons(nombre);
        if (nombre >= Objectif)
            Terminer(true);
        else
        {
            sourceAudio.PlayOneShot(sonLivraison);
            apparitionBatteries.FaireApparaitre(nombre);
        }
    }

    private void ApresBatterieRouge()
    {
        int nombre = zoneLivraison.RetirerBatterieLivree();
        ActualiserLivraisons(nombre);
        apparitionBatteries.DefinirProgression(nombre);
    }

    private void Terminer(bool victoire)
    {
        partieTerminee = true;
        apparitionBatteries.Arreter();
        sourceAudio.PlayOneShot(victoire ? sonVictoire : sonDefaite);
        texteConsigne.transform.parent.gameObject.SetActive(false);
        zoneLivraison.GetComponent<BoxCollider>().enabled = false;
        portage.enabled = false;
        deplacement.enabled = false;
        deplacement.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;

        if (victoire)
            zoneLivraison.RestaurerEnergie();

        texteResultat.text = victoire
            ? "Énergie rétablie\nR pour recommencer"
            : "Temps écoulé\nR pour recommencer";
        texteResultat.transform.parent.gameObject.SetActive(true);
    }

    private void Recommencer()
    {
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }
}
