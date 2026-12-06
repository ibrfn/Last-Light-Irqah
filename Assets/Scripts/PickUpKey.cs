using UnityEngine;

public class PickUpKey : MonoBehaviour
{
    public static int CardsCollected { get; private set; }
    public const int RequiredCards = 3;

    [SerializeField] private GameObject keyOB;
    [SerializeField] private GameObject invOB;
    [SerializeField] private GameObject pickUpText;
    [SerializeField] private AudioSource keySound;

    private static readonly Vector3[] CardPositions =
    {
        new Vector3(-6.5f, 0.7f, -14f),
        new Vector3(6.5f, 0.7f, -26f),
        new Vector3(-6.5f, 0.7f, -38f)
    };

    private static bool extraCardsSpawned;
    private static PickUpKey hudOwner;

    private bool inReach;
    private bool collected;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ResetProgress()
    {
        CardsCollected = 0;
        extraCardsSpawned = false;
        hudOwner = null;
    }

    private void Start()
    {
        gameObject.name = "AccessCard";
        pickUpText?.SetActive(false);

        if (hudOwner == null)
        {
            hudOwner = this;
            transform.position = CardPositions[0];
        }

        CreateCardVisual();

        if (!extraCardsSpawned)
        {
            extraCardsSpawned = true;
            SpawnExtraCard(CardPositions[1]);
            SpawnExtraCard(CardPositions[2]);
        }
    }

    private void CreateCardVisual()
    {
        if (transform.Find("CardVisual") != null)
            return;

        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            r.enabled = false;

        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visual.name = "CardVisual";
        visual.transform.SetParent(transform, false);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localRotation = Quaternion.Euler(0f, 0f, 8f);
        visual.transform.localScale = new Vector3(0.45f, 0.04f, 0.28f);

        Collider visualCollider = visual.GetComponent<Collider>();
        if (visualCollider != null)
            Object.Destroy(visualCollider);

        Renderer renderer = visual.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                Material mat = new Material(shader);
                mat.color = new Color(0.08f, 0.45f, 0.8f);
                renderer.material = mat;
            }
        }
    }

    private void SpawnExtraCard(Vector3 worldPosition)
    {
        GameObject clone = Instantiate(gameObject, worldPosition, transform.rotation);
        clone.name = "AccessCard";
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!collected && other.CompareTag("Reach"))
        {
            inReach = true;
            pickUpText?.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Reach"))
        {
            inReach = false;
            pickUpText?.SetActive(false);
        }
    }

    private void Update()
    {
        if (!collected && inReach && Input.GetButtonDown("Interact"))
            CollectCard();
    }

    private void CollectCard()
    {
        collected = true;
        inReach = false;
        CardsCollected = Mathf.Min(CardsCollected + 1, RequiredCards);

        keySound?.Play();
        invOB?.SetActive(true);
        pickUpText?.SetActive(false);

        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            r.enabled = false;

        foreach (Collider c in GetComponentsInChildren<Collider>())
            c.enabled = false;

        Debug.Log($"Access Card collected: {CardsCollected}/{RequiredCards}");

        if (this != hudOwner)
            gameObject.SetActive(false);
    }

    private void OnGUI()
    {
        if (this != hudOwner)
            return;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 22;
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(20, 20, 280, 40),
            $"Access Cards: {CardsCollected}/{RequiredCards}", style);
    }
}
