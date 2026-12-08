using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LastLightHospitalBuilder
{
    private static Material wallMat;
    private static Material floorMat;
    private static Material ceilingMat;
    private static Material propMat;
    private static Material accentMat;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BuildHospital()
    {
        if (SceneManager.GetActiveScene().name != "Game")
            return;

        if (GameObject.Find("GeneratedHospital") != null)
            return;

        PrepareScene();

        GameObject root = new GameObject("GeneratedHospital");

        wallMat = MakeMaterial("Hospital Wall", new Color(0.22f, 0.25f, 0.27f));
        floorMat = MakeMaterial("Hospital Floor", new Color(0.12f, 0.14f, 0.16f));
        ceilingMat = MakeMaterial("Hospital Ceiling", new Color(0.08f, 0.09f, 0.10f));
        propMat = MakeMaterial("Hospital Props", new Color(0.32f, 0.35f, 0.37f));
        accentMat = MakeMaterial("Hospital Accent", new Color(0.08f, 0.32f, 0.38f));

        BuildSafetyFoundation(root.transform);
        BuildReception(root.transform);
        BuildMainCorridor(root.transform);
        BuildPatientRooms(root.transform);
        BuildEmergencyArea(root.transform);
        BuildMaintenanceArea(root.transform);
        BuildFinalArea(root.transform);
        AddLights(root.transform);
        PositionGameplayObjects();

        Debug.Log("Last Light: Irqah hospital generated.");
    }

    private static void PrepareScene()
    {
        string[] legacyObjects =
        {
            "AttackShadowStalker",
            "Monster",
            "Monster_Disabled",
            "Wall",
            "Wall (1)",
            "Wall (2)",
            "Room",
            "Door",
            "DoorWithKeyPad",
            "KeypadOB",
            "LightSwitches02",
            "(Prb)Lamp",
            "Note"
        };

        HashSet<string> names = new HashSet<string>(legacyObjects);

        foreach (GameObject obj in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (!obj.scene.IsValid())
                continue;

            if (names.Contains(obj.name))
                obj.SetActive(false);
        }

        GameObject oldGround = GameObject.Find("Ground");
        if (oldGround != null)
            oldGround.SetActive(false);

        Light sun = null;
        GameObject directional = GameObject.Find("Directional Light");
        if (directional != null)
            sun = directional.GetComponent<Light>();

        if (sun != null)
        {
            sun.intensity = 0.08f;
            sun.color = new Color(0.55f, 0.65f, 0.8f);
        }
    }

    private static Material MakeMaterial(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");

        if (shader == null)
            return null;

        Material mat = new Material(shader);
        mat.name = name;
        mat.color = color;
        return mat;
    }

    private static GameObject Cube(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(parent);
        obj.transform.position = position;
        obj.transform.localScale = scale;

        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null && material != null)
            renderer.material = material;

        return obj;
    }

    private static void BuildSafetyFoundation(Transform root)
    {
        Transform area = new GameObject("00_SafetyFoundation").transform;
        area.SetParent(root);

        // Continuous floor under the entire playable map so the player cannot fall
        // through small gaps between corridor and room sections.
        Cube("Hospital Foundation", new Vector3(0f, -0.18f, -24f),
            new Vector3(22f, 0.25f, 70f), floorMat, area);

        // Outer boundary walls keep the player inside the prototype.
        Wall("Outer Boundary Left", -10.8f, -24f, 0.35f, 70f, area);
        Wall("Outer Boundary Right", 10.8f, -24f, 0.35f, 70f, area);
    }

    private static void BuildReception(Transform root)
    {
        Transform area = new GameObject("01_Reception").transform;
        area.SetParent(root);

        Cube("Reception Floor", new Vector3(0f, -0.05f, 2f), new Vector3(18f, 0.1f, 14f), floorMat, area);
        Cube("Reception Ceiling", new Vector3(0f, 3.5f, 2f), new Vector3(18f, 0.15f, 14f), ceilingMat, area);

        Wall("Reception Left Wall", -9f, 2f, 0.3f, 14f, area);
        Wall("Reception Right Wall", 9f, 2f, 0.3f, 14f, area);

        Cube("Reception Front Wall", new Vector3(0f, 1.75f, 9f), new Vector3(18f, 3.5f, 0.3f), wallMat, area);
        Cube("Reception Back Left", new Vector3(-6f, 1.75f, -5f), new Vector3(6f, 3.5f, 0.3f), wallMat, area);
        Cube("Reception Back Right", new Vector3(6f, 1.75f, -5f), new Vector3(6f, 3.5f, 0.3f), wallMat, area);

        Cube("Reception Desk", new Vector3(0f, 0.55f, 3f), new Vector3(5f, 1.1f, 1f), accentMat, area);
        Cube("Reception Desk Top", new Vector3(0f, 1.15f, 3f), new Vector3(5.4f, 0.12f, 1.3f), propMat, area);

        AddBench(new Vector3(-5.8f, 0.45f, 5.5f), area);
        AddBench(new Vector3(5.8f, 0.45f, 5.5f), area);
    }

    private static void BuildMainCorridor(Transform root)
    {
        Transform area = new GameObject("02_MainCorridor").transform;
        area.SetParent(root);

        Cube("Corridor Floor", new Vector3(0f, -0.05f, -26f), new Vector3(6f, 0.1f, 42f), floorMat, area);
        Cube("Corridor Ceiling", new Vector3(0f, 3.5f, -26f), new Vector3(6f, 0.15f, 42f), ceilingMat, area);

        float[] segmentCenters = { -8f, -20f, -32f, -44f };
        float[] segmentLengths = { 6f, 5f, 5f, 6f };

        for (int i = 0; i < segmentCenters.Length; i++)
        {
            Wall("Corridor Left " + i, -3f, segmentCenters[i], 0.3f, segmentLengths[i], area);
            Wall("Corridor Right " + i, 3f, segmentCenters[i], 0.3f, segmentLengths[i], area);
        }

        for (int z = -8; z >= -44; z -= 6)
            Cube("Ceiling Strip " + z, new Vector3(0f, 3.32f, z), new Vector3(2.2f, 0.08f, 0.25f), accentMat, area);
    }

    private static void BuildPatientRooms(Transform root)
    {
        Transform area = new GameObject("03_PatientRooms").transform;
        area.SetParent(root);

        BuildSideRoom("Patient Room A", -6.5f, -14f, true, area);
        BuildSideRoom("Patient Room B", 6.5f, -14f, false, area);

        AddBed(new Vector3(-7.0f, 0.45f, -15.0f), area);
        AddBed(new Vector3(7.0f, 0.45f, -15.0f), area);
        AddCabinet(new Vector3(-8.8f, 0.8f, -11.5f), area);
        AddCabinet(new Vector3(8.8f, 0.8f, -11.5f), area);
    }

    private static void BuildEmergencyArea(Transform root)
    {
        Transform area = new GameObject("04_EmergencyOperation").transform;
        area.SetParent(root);

        BuildSideRoom("Emergency Room", -6.5f, -26f, true, area);
        BuildSideRoom("Operation Room", 6.5f, -26f, false, area);

        AddBed(new Vector3(-6.8f, 0.45f, -26f), area);
        Cube("Operation Table", new Vector3(6.5f, 0.55f, -26f), new Vector3(3.2f, 0.65f, 1.2f), propMat, area);
        Cube("Emergency Cart", new Vector3(-8.6f, 0.7f, -23.5f), new Vector3(1f, 1.4f, 0.6f), accentMat, area);
    }

    private static void BuildMaintenanceArea(Transform root)
    {
        Transform area = new GameObject("05_StorageMaintenance").transform;
        area.SetParent(root);

        BuildSideRoom("Storage Room", -6.5f, -38f, true, area);
        BuildSideRoom("Maintenance Room", 6.5f, -38f, false, area);

        AddShelf(new Vector3(-8.8f, 1.2f, -38f), area);
        AddShelf(new Vector3(-6.2f, 1.2f, -40.5f), area);
        AddShelf(new Vector3(8.8f, 1.2f, -38f), area);

        Cube("Maintenance Box 1", new Vector3(6f, 0.4f, -40f), new Vector3(1.2f, 0.8f, 1.2f), propMat, area);
        Cube("Maintenance Box 2", new Vector3(7.3f, 0.3f, -40.2f), new Vector3(0.8f, 0.6f, 0.8f), accentMat, area);
    }

    private static void BuildFinalArea(Transform root)
    {
        Transform area = new GameObject("06_FinalExitArea").transform;
        area.SetParent(root);

        Cube("Final Floor", new Vector3(0f, -0.05f, -52f), new Vector3(18f, 0.1f, 10f), floorMat, area);
        Cube("Final Ceiling", new Vector3(0f, 3.5f, -52f), new Vector3(18f, 0.15f, 10f), ceilingMat, area);

        Wall("Final Left Wall", -9f, -52f, 0.3f, 10f, area);
        Wall("Final Right Wall", 9f, -52f, 0.3f, 10f, area);

        // Close the wide gaps where the narrow corridor enters the final area.
        // Leave only the 6-unit corridor opening in the center.
        Cube("Final Front Left", new Vector3(-6f, 1.75f, -47f), new Vector3(6f, 3.5f, 0.3f), wallMat, area);
        Cube("Final Front Right", new Vector3(6f, 1.75f, -47f), new Vector3(6f, 3.5f, 0.3f), wallMat, area);

        Cube("Final Back Left", new Vector3(-5.5f, 1.75f, -57f), new Vector3(7f, 3.5f, 0.3f), wallMat, area);
        Cube("Final Back Right", new Vector3(5.5f, 1.75f, -57f), new Vector3(7f, 3.5f, 0.3f), wallMat, area);

        Cube("Exit Sign", new Vector3(0f, 2.85f, -56.75f), new Vector3(2.4f, 0.35f, 0.12f), accentMat, area);
        AddBench(new Vector3(-5.5f, 0.45f, -50f), area);

        // Safe landing after the final door so winning does not drop the player into the void.
        Cube("Exit Landing", new Vector3(0f, -0.05f, -61f), new Vector3(8f, 0.1f, 8f), floorMat, area);
        Wall("Exit Landing Left", -4f, -61f, 0.3f, 8f, area);
        Wall("Exit Landing Right", 4f, -61f, 0.3f, 8f, area);
        Cube("Exit Landing End", new Vector3(0f, 1.75f, -65f), new Vector3(8f, 3.5f, 0.3f), wallMat, area);
    }

    private static void BuildSideRoom(string name, float centerX, float centerZ, bool leftSide, Transform parent)
    {
        Transform room = new GameObject(name).transform;
        room.SetParent(parent);

        Cube(name + " Floor", new Vector3(centerX, -0.05f, centerZ), new Vector3(7f, 0.1f, 8f), floorMat, room);
        Cube(name + " Ceiling", new Vector3(centerX, 3.5f, centerZ), new Vector3(7f, 0.15f, 8f), ceilingMat, room);

        float outerX = leftSide ? -10f : 10f;
        Wall(name + " Outer Wall", outerX, centerZ, 0.3f, 8f, room);

        Cube(name + " Front Wall", new Vector3(centerX, 1.75f, centerZ + 4f), new Vector3(7f, 3.5f, 0.3f), wallMat, room);
        Cube(name + " Back Wall", new Vector3(centerX, 1.75f, centerZ - 4f), new Vector3(7f, 3.5f, 0.3f), wallMat, room);
    }

    private static void Wall(string name, float x, float z, float thickness, float length, Transform parent)
    {
        Cube(name, new Vector3(x, 1.75f, z), new Vector3(thickness, 3.5f, length), wallMat, parent);
    }

    private static void AddBed(Vector3 position, Transform parent)
    {
        Cube("Hospital Bed", position, new Vector3(2.5f, 0.5f, 1.2f), propMat, parent);
        Cube("Bed Pillow", position + new Vector3(0f, 0.32f, -0.35f), new Vector3(0.9f, 0.18f, 0.45f), ceilingMat, parent);
    }

    private static void AddBench(Vector3 position, Transform parent)
    {
        Cube("Waiting Bench", position, new Vector3(2.8f, 0.35f, 0.7f), propMat, parent);
        Cube("Waiting Bench Back", position + new Vector3(0f, 0.55f, 0.3f), new Vector3(2.8f, 0.9f, 0.15f), propMat, parent);
    }

    private static void AddCabinet(Vector3 position, Transform parent)
    {
        Cube("Medical Cabinet", position, new Vector3(1.4f, 1.6f, 0.6f), propMat, parent);
    }

    private static void AddShelf(Vector3 position, Transform parent)
    {
        Cube("Storage Shelf", position, new Vector3(2.4f, 2.4f, 0.45f), propMat, parent);
        Cube("Shelf Bar", position + new Vector3(0f, 0.6f, -0.3f), new Vector3(2.2f, 0.12f, 0.8f), accentMat, parent);
        Cube("Shelf Bar", position + new Vector3(0f, -0.2f, -0.3f), new Vector3(2.2f, 0.12f, 0.8f), accentMat, parent);
    }

    private static void AddLights(Transform root)
    {
        Vector3[] positions =
        {
            new Vector3(0f, 2.9f, 5f),
            new Vector3(0f, 2.9f, -4f),
            new Vector3(0f, 2.9f, -14f),
            new Vector3(0f, 2.9f, -26f),
            new Vector3(0f, 2.9f, -38f),
            new Vector3(0f, 2.9f, -50f),
            new Vector3(-6.5f, 2.8f, -14f),
            new Vector3(6.5f, 2.8f, -26f),
            new Vector3(-6.5f, 2.8f, -38f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject lightObject = new GameObject("Hospital Light " + (i + 1));
            lightObject.transform.SetParent(root);
            lightObject.transform.position = positions[i];

            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 9f;
            light.intensity = i % 3 == 0 ? 0.9f : 0.55f;
            light.color = new Color(0.68f, 0.78f, 0.9f);
            light.shadows = LightShadows.Soft;
        }
    }

    private static void PositionGameplayObjects()
    {
        GameObject player = GameObject.Find("PlayerCapsule");
        if (player != null)
        {
            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null)
                controller.enabled = false;

            player.transform.position = new Vector3(0f, 0.55f, 7f);
            player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            if (controller != null)
                controller.enabled = true;
        }

        GameObject battery = GameObject.Find("Battery");
        if (battery != null)
        {
            battery.SetActive(true);
            battery.transform.position = new Vector3(7.5f, 0.65f, -18f);
        }

        GameObject finalExit = GameObject.Find("FinalExit");
        if (finalExit != null)
        {
            finalExit.SetActive(true);
            finalExit.transform.position = new Vector3(0f, 1.75f, -57f);
            finalExit.transform.rotation = Quaternion.identity;
        }
    }
}
