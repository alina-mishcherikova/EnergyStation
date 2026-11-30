using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class DeplacementRobot : MonoBehaviour
{
    [SerializeField, Min(0f)] private float vitesse = 5f;
    [SerializeField, Min(0f)] private float vitesseSaut = 6f;

    private Rigidbody corps;
    private CapsuleCollider capsule;
    private Vector3 direction;
    private bool sautDemande;

    private void Awake()
    {
        corps = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
    }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        direction = Vector3.ClampMagnitude(new Vector3(horizontal, 0f, vertical), 1f);
        sautDemande |= Input.GetButtonDown("Jump");
    }

    private void FixedUpdate()
    {
        float vitesseVerticale = corps.linearVelocity.y;
        if (sautDemande && vitesseVerticale <= 0.1f && EstAuSol())
            vitesseVerticale = vitesseSaut;

        // La gravité conserve le contrôle de l'axe vertical après le départ du saut.
        corps.linearVelocity = new Vector3(direction.x * vitesse, vitesseVerticale, direction.z * vitesse);

        if (direction.sqrMagnitude > 0f)
            corps.MoveRotation(Quaternion.LookRotation(direction));

        sautDemande = false;
    }

    private bool EstAuSol()
    {
        // Le rayon part de l'intérieur de la capsule et dépasse légèrement ses pieds.
        Vector3 centre = corps.position + corps.rotation * capsule.center;
        float distance = capsule.height * 0.5f + 0.05f;
        return Physics.Raycast(centre, Vector3.down, out RaycastHit contact,
            distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
            contact.normal.y > 0.5f;
    }
}
