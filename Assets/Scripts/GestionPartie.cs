using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GestionPartie : MonoBehaviour
{
    private const int BatteriesParNiveau = 5;
    private const float Duree = 90f;
    private const float PenaliteBatterieRouge = 20f;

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
    [SerializeField] private AudioClip sonBatterieRouge;

    private float tempsRestant = Duree;
    private int niveau = 1;
    private int objectif = BatteriesParNiveau;
    private int totalLivrees;
    private bool nouveauNiveau;
    private bool partieTerminee;
    private int secondesAffichees = -1;
    private bool portageAffiche;
    private float tempsMessageNiveau;
    private RectTransform barreProgressionRect;
    private Vector2 tailleProgressionInitiale;
    private float ancreMaxProgressionInitiale;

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

        if (barreProgression != null)
        {
            // Le remplissage par ancres fonctionne même avec une Image sans sprite.
            barreProgression.type = Image.Type.Simple;
            barreProgressionRect = barreProgression.rectTransform;
            tailleProgressionInitiale = barreProgressionRect.sizeDelta;
            ancreMaxProgressionInitiale = barreProgressionRect.anchorMax.x;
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

        if (tempsMessageNiveau > 0f)
        {
            tempsMessageNiveau -= Time.deltaTime;
            if (tempsMessageNiveau <= 0f)
                texteResultat.transform.parent.gameObject.SetActive(false);
        }

        tempsRestant = Mathf.Max(0f, tempsRestant - Time.deltaTime);
        ActualiserTemps();
        ActualiserBarreProgression(zoneLivraison.NombreBatteriesLivrees);
        if (portageAffiche != portage.PorteBatterie)
        {
            ActualiserConsigne();
            if (portageAffiche)
                sourceAudio.PlayOneShot(sonRamassage);
        }

        if (tempsRestant <= 0f)
            Terminer();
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
        if (portageAffiche)
        {
            nouveauNiveau = false;
            texteConsigne.text = "Retournez au générateur";
        }
        else if (nouveauNiveau)
        {
            texteConsigne.text = $"Niveau {niveau} : livrez {objectif} batteries";
        }
        else
        {
            texteConsigne.text = "Trouvez la batterie";
        }
    }

    private void ActualiserLivraisons(int nombre)
    {
        texteLivraisons.text = $"Niveau {niveau}  {nombre} / {objectif}";
        ActualiserBarreProgression(nombre);
    }

    private void ActualiserBarreProgression(int nombre)
    {
        if (barreProgression != null)
        {
            float progression = Mathf.Clamp01((float)nombre / Mathf.Max(1, objectif));
            Vector2 ancreMax = barreProgressionRect.anchorMax;
            ancreMax.x = ancreMaxProgressionInitiale * progression;
            barreProgressionRect.anchorMax = ancreMax;

            Vector2 taille = tailleProgressionInitiale;
            taille.x *= progression;
            barreProgressionRect.sizeDelta = taille;
        }
    }

    private void ApresLivraison(int nombre)
    {
        totalLivrees++;
        ActualiserLivraisons(nombre);
        if (nombre >= objectif)
            CommencerNiveauSuivant();
        else
        {
            sourceAudio.PlayOneShot(sonLivraison);
            apparitionBatteries.FaireApparaitre(totalLivrees);
        }
    }

    private void CommencerNiveauSuivant()
    {
        sourceAudio.PlayOneShot(sonVictoire);
        niveau++;
        objectif += BatteriesParNiveau;
        nouveauNiveau = true;
        tempsRestant = Duree;
        secondesAffichees = -1;
        zoneLivraison.ReinitialiserNiveau();
        ActualiserTemps();
        ActualiserLivraisons(0);
        ActualiserConsigne();
        texteResultat.text = $"NIVEAU {niveau}\nObjectif : {objectif} batteries";
        texteResultat.transform.parent.gameObject.SetActive(true);
        tempsMessageNiveau = 3f;
        apparitionBatteries.DefinirProgression(totalLivrees);
        apparitionBatteries.FaireApparaitre(totalLivrees);
    }

    private void ApresBatterieRouge()
    {
        if (sonBatterieRouge != null)
            sourceAudio.PlayOneShot(sonBatterieRouge);

        int nombre = zoneLivraison.RetirerBatterieLivree();
        tempsRestant = Mathf.Max(0f, tempsRestant - PenaliteBatterieRouge);
        secondesAffichees = -1;
        ActualiserTemps();
        ActualiserLivraisons(nombre);
        apparitionBatteries.DefinirProgression(totalLivrees);

        if (tempsRestant <= 0f)
            Terminer();
    }

    private void Terminer()
    {
        partieTerminee = true;
        tempsMessageNiveau = 0f;
        apparitionBatteries.Arreter();
        sourceAudio.PlayOneShot(sonDefaite);
        texteConsigne.transform.parent.gameObject.SetActive(false);
        zoneLivraison.GetComponent<BoxCollider>().enabled = false;
        portage.enabled = false;
        deplacement.enabled = false;
        deplacement.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;

        texteResultat.text = $"Temps écoulé\nNiveau {niveau}\nR pour recommencer";
        texteResultat.transform.parent.gameObject.SetActive(true);
    }

    private void Recommencer()
    {
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }
}
