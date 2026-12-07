#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Adds a menu: Tools > Dakota Puzzle > Build Puzzle Room
// It creates all the puzzle objects, the on-screen UI, and wires everything together.
// Everything it makes is placeholder cubes: move them around and swap in your warehouse models.
public static class PuzzleRoomBuilder
{
    const string MatFolder = "Assets/Dakotas shi/Puzzle/Materials";
    static Font font;

    [MenuItem("Tools/Dakota Puzzle/Build Puzzle Room")]
    public static void Build()
    {
        if (GameObject.Find("PUZZLE ROOM") != null &&
            !EditorUtility.DisplayDialog("Puzzle Room", "There's already a PUZZLE ROOM in this scene. Build another one anyway?", "Build", "Cancel"))
            return;

        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Build around wherever you're looking in the Scene view
        Vector3 center = Vector3.zero;
        if (SceneView.lastActiveSceneView != null)
        {
            center = SceneView.lastActiveSceneView.pivot;
            center.y = 0f;
        }

        // ---------- Managers + UI ----------
        GameObject system = new GameObject("PUZZLE SYSTEM");
        Undo.RegisterCreatedObjectUndo(system, "Build Puzzle Room");

        PuzzleManager pm = new GameObject("PuzzleManager").AddComponent<PuzzleManager>();
        pm.transform.SetParent(system.transform);
        pm.audioSource = pm.gameObject.AddComponent<AudioSource>();
        pm.audioSource.playOnAwake = false;

        Canvas canvas = MakeCanvas(system.transform);
        Text prompt;
        BuildHud(canvas.transform, pm, out prompt);
        BuildNotePanel(canvas.transform, pm);

        Button[] switches;
        Text switchStatus;
        GameObject switchPanel = BuildSwitchPanel(canvas.transform, out switches, out switchStatus);

        Button[] digits;
        Button clr, ent;
        Text display;
        GameObject keypadPanel = BuildKeypadPanel(canvas.transform, out digits, out clr, out ent, out display);

        EnsureEventSystem();

        // ---------- World objects ----------
        GameObject room = new GameObject("PUZZLE ROOM");
        Undo.RegisterCreatedObjectUndo(room, "Build Puzzle Room");
        room.transform.position = center;

        Material paper = Mat("Puzzle_Paper", new Color(0.9f, 0.87f, 0.75f));
        Material metal = Mat("Puzzle_Metal", new Color(0.25f, 0.27f, 0.27f));
        Material wood = Mat("Puzzle_Crate", new Color(0.45f, 0.33f, 0.2f));
        Material rust = Mat("Puzzle_Door", new Color(0.4f, 0.22f, 0.15f));
        Material red = Mat("Puzzle_Red", new Color(0.8f, 0.1f, 0.1f));
        Material yellow = Mat("Puzzle_Yellow", new Color(0.9f, 0.75f, 0.1f));
        Material green = Mat("Puzzle_Green", new Color(0.1f, 0.7f, 0.2f));

        // Puzzle 1: a note on a crate that just gives you the first digit
        Cube("Crate", room.transform, new Vector3(-3f, 0.5f, 2f), Vector3.one, wood);
        NoteClue note1 = Cube("Note_FirstDigit", room.transform, new Vector3(-3f, 1.01f, 2f), new Vector3(0.4f, 0.02f, 0.3f), paper)
            .AddComponent<NoteClue>();
        note1.prompt = "Read note";
        note1.revealsDigit = 0;
        note1.noteText =
            "Hello, employee of the month.\n\nI want to play a game.\n\n" +
            "The first number is 3.\n\n" +
            "I was going to make this one harder, but the budget for traps got cut.\n\n- Management";

        // Puzzle 2: fuse box (on-screen switches) + a hint note next to it
        SwitchPanelPuzzle fuse = Cube("FuseBox", room.transform, new Vector3(0f, 1.5f, 4f), new Vector3(0.8f, 1f, 0.3f), metal)
            .AddComponent<SwitchPanelPuzzle>();
        fuse.prompt = "Open fuse box";
        fuse.revealsDigit = 1;
        fuse.solution = new[] { true, false, true, true };
        fuse.panel = switchPanel;
        fuse.switchButtons = switches;
        fuse.statusText = switchStatus;

        NoteClue fuseHint = Cube("Note_FuseHint", room.transform, new Vector3(0.75f, 1.5f, 4.13f), new Vector3(0.3f, 0.4f, 0.02f), paper)
            .AddComponent<NoteClue>();
        fuseHint.prompt = "Read note";
        fuseHint.noteText =
            "MAINTENANCE LOG\n\n" +
            "If the power goes out again, set the fuses to:\n\n" +
            "ON - OFF - ON - ON\n\n" +
            "And PLEASE stop hiding the exit code in the fuse box. This is a workplace.\n\n- Gary";

        // Puzzle 3: three buttons, pressed in the right order
        GameObject buttonPanel = new GameObject("ButtonPanel");
        buttonPanel.transform.SetParent(room.transform, false);
        buttonPanel.transform.localPosition = new Vector3(3f, 1.4f, 4f);
        Cube("Backing", buttonPanel.transform, Vector3.zero, new Vector3(1.2f, 0.5f, 0.1f), metal);

        SequencePuzzle seq = buttonPanel.AddComponent<SequencePuzzle>();
        seq.revealsDigit = 2;
        SequenceButton bRed = SeqButton("Button_Red", buttonPanel.transform, -0.35f, red, seq);
        SequenceButton bYellow = SeqButton("Button_Yellow", buttonPanel.transform, 0f, yellow, seq);
        SequenceButton bGreen = SeqButton("Button_Green", buttonPanel.transform, 0.35f, green, seq);
        seq.correctOrder = new[] { bGreen, bYellow, bRed }; // Go, slow down, stop

        NoteClue seqHint = Cube("Note_ButtonHint", room.transform, new Vector3(3f, 1.95f, 4.03f), new Vector3(0.4f, 0.3f, 0.02f), paper)
            .AddComponent<NoteClue>();
        seqHint.prompt = "Read note";
        seqHint.noteText =
            "Go.\n\nSlow down.\n\nStop.\n\n" +
            "(It's a traffic light. You've seen one before. I believe in you.)";

        // Final: exit door + keypad
        PuzzleDoor door = Cube("ExitDoor", room.transform, new Vector3(0f, 1.5f, 7f), new Vector3(3f, 3f, 0.2f), rust)
            .AddComponent<PuzzleDoor>();
        door.audioSource = door.gameObject.AddComponent<AudioSource>();
        door.audioSource.playOnAwake = false;

        KeypadPuzzle keypad = Cube("Keypad", room.transform, new Vector3(2f, 1.3f, 6.85f), new Vector3(0.3f, 0.4f, 0.1f), metal)
            .AddComponent<KeypadPuzzle>();
        keypad.prompt = "Use keypad";
        keypad.panel = keypadPanel;
        keypad.digitButtons = digits;
        keypad.clearButton = clr;
        keypad.enterButton = ent;
        keypad.displayText = display;
        keypad.doorToOpen = door;

        // ---------- Player ----------
        Camera cam = SetUpPlayer(center);
        PuzzleInteractor interactor = cam.GetComponent<PuzzleInteractor>();
        if (interactor == null) interactor = Undo.AddComponent<PuzzleInteractor>(cam.gameObject);
        interactor.promptText = prompt;

        // ---------- Save ----------
        foreach (var c in new UnityEngine.Object[] { pm, fuse, keypad, seq, interactor, note1, fuseHint, seqHint, door })
            EditorUtility.SetDirty(c);
        EditorSceneManager.MarkSceneDirty(room.scene);
        Selection.activeGameObject = room;

        Debug.Log("[Dakota Puzzle] Built! Code is 3-7-1. Press Play, walk up to things and press E. Remember to Ctrl/Cmd+S to save the scene.");
    }

    // ================= Player =================

    static Camera SetUpPlayer(Vector3 center)
    {
        // Use the group's FirstPersonController if it's in the project (it is once you merge main)
        Type fpcType = TypeCache.GetTypesDerivedFrom<MonoBehaviour>()
            .Where(t => t.Name == "FirstPersonController")
            .OrderBy(t => t.Namespace == null ? 0 : 1)
            .FirstOrDefault();

        bool hasPlayer = fpcType != null && UnityEngine.Object.FindAnyObjectByType(fpcType) != null;
        Camera cam = Camera.main;

        if (fpcType != null && !hasPlayer)
        {
            GameObject player = new GameObject("Player");
            Undo.RegisterCreatedObjectUndo(player, "Build Puzzle Room");
            player.tag = "Player";
            player.transform.position = center + Vector3.up * 0.05f;

            CharacterController cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);

            if (cam == null)
            {
                GameObject camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                camGo.tag = "MainCamera";
                cam = camGo.GetComponent<Camera>();
            }
            Undo.SetTransformParent(cam.transform, player.transform, "Move camera into player");
            cam.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            cam.transform.localRotation = Quaternion.identity;

            Component fpc = player.AddComponent(fpcType);
            SerializedObject so = new SerializedObject(fpc);
            SerializedProperty camProp = so.FindProperty("cameraTransform");
            if (camProp != null)
            {
                camProp.objectReferenceValue = cam.transform;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            Debug.Log("[Dakota Puzzle] Made a Player with the FirstPersonController and put the Main Camera inside it.");
        }
        else if (fpcType == null)
        {
            Debug.LogWarning("[Dakota Puzzle] No FirstPersonController in the project yet, so I didn't make a player. " +
                             "Update your branch from main (it has one), then run this menu again or add a player yourself.");
        }

        if (cam == null)
        {
            GameObject camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            Undo.RegisterCreatedObjectUndo(camGo, "Build Puzzle Room");
            camGo.tag = "MainCamera";
            camGo.transform.position = center + new Vector3(0f, 1.6f, 0f);
            cam = camGo.GetComponent<Camera>();
        }
        return cam;
    }

    static void EnsureEventSystem()
    {
        EventSystem es = UnityEngine.Object.FindAnyObjectByType<EventSystem>();
        if (es == null)
        {
            GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            Undo.RegisterCreatedObjectUndo(go, "Build Puzzle Room");
            return;
        }
        // The old input module throws errors in this project (it uses the new Input System only)
        StandaloneInputModule old = es.GetComponent<StandaloneInputModule>();
        if (old != null) Undo.DestroyObjectImmediate(old);
        if (es.GetComponent<InputSystemUIInputModule>() == null)
            Undo.AddComponent<InputSystemUIInputModule>(es.gameObject);
    }

    // ================= World helpers =================

    static GameObject Cube(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static SequenceButton SeqButton(string name, Transform parent, float x, Material mat, SequencePuzzle seq)
    {
        // sits in front of the backing; pushes "in" along +Z toward the backing
        SequenceButton b = Cube(name, parent, new Vector3(x, 0f, -0.08f), new Vector3(0.2f, 0.2f, 0.08f), mat)
            .AddComponent<SequenceButton>();
        b.prompt = "Press button";
        b.puzzle = seq;
        return b;
    }

    static Material Mat(string name, Color color)
    {
        string path = MatFolder + "/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;

        if (!AssetDatabase.IsValidFolder("Assets/Dakotas shi")) AssetDatabase.CreateFolder("Assets", "Dakotas shi");
        if (!AssetDatabase.IsValidFolder("Assets/Dakotas shi/Puzzle")) AssetDatabase.CreateFolder("Assets/Dakotas shi", "Puzzle");
        if (!AssetDatabase.IsValidFolder(MatFolder)) AssetDatabase.CreateFolder("Assets/Dakotas shi/Puzzle", "Materials");

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        m = new Material(shader);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        m.color = color;
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    // ================= UI helpers =================

    static Canvas MakeCanvas(Transform parent)
    {
        GameObject go = new GameObject("PuzzleCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(parent, false);
        Canvas c = go.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 10;
        CanvasScaler s = go.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920, 1080);
        s.matchWidthOrHeight = 0.5f;
        return c;
    }

    static RectTransform MakeUI(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    static Image Img(string name, Transform parent, Color color)
    {
        Image i = MakeUI(name, parent).gameObject.AddComponent<Image>();
        i.color = color;
        return i;
    }

    static Text Txt(string name, Transform parent, string text, int size, TextAnchor align, Color color, bool shadow = false)
    {
        Text t = MakeUI(name, parent).gameObject.AddComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = size;
        t.alignment = align;
        t.color = color;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        if (shadow)
        {
            Shadow sh = t.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0, 0, 0, 0.9f);
            sh.effectDistance = new Vector2(2, -2);
        }
        return t;
    }

    static Button Btn(string name, Transform parent, string label, Vector2 pos, Vector2 size, Color color, int fontSize = 40)
    {
        Image img = Img(name, parent, color);
        Place(img.rectTransform, new Vector2(0.5f, 0.5f), pos, size);
        Button b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        Navigation nav = b.navigation;
        nav.mode = Navigation.Mode.None;
        b.navigation = nav;

        Text t = Txt("Label", img.transform, label, fontSize, TextAnchor.MiddleCenter, Color.white);
        Stretch(t.rectTransform);
        return b;
    }

    // dark see-through background + a box in the middle
    static RectTransform Panel(string name, Transform parent, Vector2 boxSize, Color boxColor, out GameObject root)
    {
        Image dim = Img(name, parent, new Color(0, 0, 0, 0.6f));
        Stretch(dim.rectTransform);
        root = dim.gameObject;

        Image box = Img("Box", dim.transform, boxColor);
        Place(box.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, boxSize);

        Text hint = Txt("CloseHint", box.transform, "Esc to close", 22, TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.5f));
        Place(hint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 15), new Vector2(boxSize.x, 30));
        return box.rectTransform;
    }

    static void BuildHud(Transform canvas, PuzzleManager pm, out Text prompt)
    {
        Image dot = Img("Crosshair", canvas, new Color(1, 1, 1, 0.7f));
        dot.raycastTarget = false;
        Place(dot.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(6, 6));

        prompt = Txt("PromptText", canvas, "", 28, TextAnchor.MiddleCenter, Color.white, true);
        Place(prompt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -60), new Vector2(700, 50));

        pm.codeHudText = Txt("CodeHUD", canvas, "CODE:  _  _  _", 36, TextAnchor.UpperLeft, new Color(0.85f, 0.95f, 0.75f), true);
        Place(pm.codeHudText.rectTransform, new Vector2(0f, 1f), new Vector2(30, -30), new Vector2(600, 60));

        pm.messageText = Txt("MessageText", canvas, "", 30, TextAnchor.MiddleCenter, Color.white, true);
        Place(pm.messageText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 220), new Vector2(1100, 60));
    }

    static void BuildNotePanel(Transform canvas, PuzzleManager pm)
    {
        GameObject root;
        RectTransform box = Panel("NotePanel", canvas, new Vector2(700, 820), new Color(0.88f, 0.85f, 0.74f), out root);
        pm.notePanel = root;

        pm.noteText = Txt("NoteText", box, "", 30, TextAnchor.UpperLeft, new Color(0.15f, 0.12f, 0.1f));
        Place(pm.noteText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -50), new Vector2(600, 700));

        box.Find("CloseHint").GetComponent<Text>().color = new Color(0, 0, 0, 0.5f);
        root.SetActive(false);
    }

    static GameObject BuildSwitchPanel(Transform canvas, out Button[] switches, out Text status)
    {
        GameObject root;
        RectTransform box = Panel("SwitchPanel", canvas, new Vector2(900, 520), new Color(0.15f, 0.16f, 0.16f), out root);

        Text title = Txt("Title", box, "FUSE BOX", 44, TextAnchor.MiddleCenter, new Color(0.9f, 0.8f, 0.3f));
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -30), new Vector2(800, 60));

        switches = new Button[4];
        for (int i = 0; i < 4; i++)
        {
            float x = -270 + i * 180;
            switches[i] = Btn("Switch_" + (i + 1), box, (i + 1) + "\nOFF", new Vector2(x, 10), new Vector2(140, 200), new Color(0.35f, 0.1f, 0.1f), 36);
        }

        status = Txt("Status", box, "Click the switches", 28, TextAnchor.MiddleCenter, Color.white);
        Place(status.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 60), new Vector2(800, 40));

        root.SetActive(false);
        return root;
    }

    static GameObject BuildKeypadPanel(Transform canvas, out Button[] digits, out Button clr, out Button ent, out Text display)
    {
        GameObject root;
        RectTransform box = Panel("KeypadPanel", canvas, new Vector2(440, 680), new Color(0.18f, 0.19f, 0.19f), out root);

        Image screen = Img("Screen", box, Color.black);
        Place(screen.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -30), new Vector2(360, 100));
        display = Txt("Display", screen.transform, "_ _ _", 60, TextAnchor.MiddleCenter, new Color(0.3f, 1f, 0.4f));
        Stretch(display.rectTransform);

        digits = new Button[10];
        Color key = new Color(0.3f, 0.32f, 0.32f);
        Vector2 size = new Vector2(110, 90);
        // rows: 1 2 3 / 4 5 6 / 7 8 9 / CLR 0 ENT
        for (int n = 1; n <= 9; n++)
        {
            int row = (n - 1) / 3, col = (n - 1) % 3;
            digits[n] = Btn("Key_" + n, box, n.ToString(), new Vector2(-120 + col * 120, 120 - row * 100), size, key);
        }
        clr = Btn("Key_CLR", box, "CLR", new Vector2(-120, -180), size, new Color(0.5f, 0.2f, 0.15f), 32);
        digits[0] = Btn("Key_0", box, "0", new Vector2(0, -180), size, key);
        ent = Btn("Key_ENT", box, "ENT", new Vector2(120, -180), size, new Color(0.15f, 0.45f, 0.2f), 32);

        root.SetActive(false);
        return root;
    }
}
#endif
