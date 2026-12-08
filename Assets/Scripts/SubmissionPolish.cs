using System.Collections;
using UnityEngine;

public class SubmissionPolish : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (GameObject.Find("SubmissionPolish") != null)
            return;

        GameObject runner = new GameObject("SubmissionPolish");
        runner.AddComponent<SubmissionPolish>();
    }

    private IEnumerator Start()
    {
        yield return null;

        AddSafetyFloor();
        AddExitLanding();
        PolishCards();

        Destroy(gameObject);
    }

    private void AddSafetyFloor()
    {
        if (GameObject.Find("SubmissionSafetyFloor") != null)
            return;

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "SubmissionSafetyFloor";
        floor.transform.position = new Vector3(0f, -0.28f, -24f);
        floor.transform.localScale = new Vector3(22f, 0.35f, 70f);

        Renderer r = floor.GetComponent<Renderer>();
        if (r != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                Material m = new Material(shader);
                m.color = new Color(0.10f, 0.12f, 0.14f);
                r.material = m;
            }
        }
    }

    private void AddExitLanding()
    {
        if (GameObject.Find("SubmissionExitLanding") != null)
            return;

        GameObject landing = GameObject.CreatePrimitive(PrimitiveType.Cube);
        landing.name = "SubmissionExitLanding";
        landing.transform.position = new Vector3(0f, -0.05f, -62f);
        landing.transform.localScale = new Vector3(8f, 0.1f, 10f);

        Renderer r = landing.GetComponent<Renderer>();
        if (r != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                Material m = new Material(shader);
                m.color = new Color(0.12f, 0.14f, 0.16f);
                r.material = m;
            }
        }

        CreateWall(new Vector3(-4f, 1.75f, -62f), new Vector3(0.3f, 3.5f, 10f));
        CreateWall(new Vector3(4f, 1.75f, -62f), new Vector3(0.3f, 3.5f, 10f));
        CreateWall(new Vector3(0f, 1.75f, -67f), new Vector3(8f, 3.5f, 0.3f));
    }

    private void CreateWall(Vector3 position, Vector3 scale)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "SubmissionBoundary";
        wall.transform.position = position;
        wall.transform.localScale = scale;

        Renderer r = wall.GetComponent<Renderer>();
        if (r != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                Material m = new Material(shader);
                m.color = new Color(0.22f, 0.25f, 0.27f);
                r.material = m;
            }
        }
    }

    private void PolishCards()
    {
        PickUpKey[] cards = Object.FindObjectsByType<PickUpKey>(FindObjectsSortMode.None);

        Vector3[] roomPositions =
        {
            new Vector3(-5.2f, 1.0f, -12.4f),
            new Vector3(5.2f, 1.0f, -23.6f),
            new Vector3(-5.0f, 1.0f, -36.2f)
        };

        for (int i = 0; i < cards.Length && i < roomPositions.Length; i++)
        {
            PickUpKey card = cards[i];
            card.transform.position = roomPositions[i];

            Transform visual = card.transform.Find("CardVisual");
            if (visual != null)
                visual.localScale = new Vector3(0.38f, 0.045f, 0.24f);

            Transform beacon = card.transform.Find("Beacon");
            if (beacon != null)
                Object.Destroy(beacon.gameObject);

            Light light = card.GetComponentInChildren<Light>();
            if (light != null)
            {
                light.range = 2.5f;
                light.intensity = 1.2f;
            }
        }
    }
}
