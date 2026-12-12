using UnityEngine;
using UnityEngine.SceneManagement;


public class Timer : MonoBehaviour
{
    public static Timer Instance;

    const string BestKey = "IEC_ESCAPE_BEST";

    float startTime;
    float finishTime;
    bool finished;
    GUIStyle timerStyle, titleStyle, textStyle;

    void Awake()
    {
        Instance = this;
        startTime = Time.time;
    }

    public void Finish()
    {
        if (finished) return;
        finished = true;
        finishTime = Time.time - startTime;
        float best = PlayerPrefs.GetFloat(BestKey, float.MaxValue);
        if (finishTime < best)
        {
            PlayerPrefs.SetFloat(BestKey, finishTime);
            PlayerPrefs.Save();
        }
    }

    void Update()
    {
        // ESC : 게임 종료 (에디터에서는 플레이 모드 중지)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        if (finished && Input.GetKeyDown(KeyCode.F5))
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    static string Format(float t)
    {
        int m = (int)(t / 60f);
        float s = t - m * 60f;
        return m.ToString("00") + ":" + s.ToString("00.00");
    }

    void EnsureStyles()
    {
        if (timerStyle != null) return;
        timerStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold };
        timerStyle.normal.textColor = new Color(0.6f, 1f, 1f);
        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 48, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        titleStyle.normal.textColor = new Color(0.4f, 1f, 0.6f);
        textStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter };
        textStyle.normal.textColor = Color.white;
    }

    void OnGUI()
    {
        EnsureStyles();
        float t = finished ? finishTime : Time.time - startTime;
        GUI.Label(new Rect(20f, 14f, 400f, 40f), Format(t), timerStyle);

        if (!finished) return;

        float w = 640f, h = 260f;
        var r = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
        GUI.color = new Color(0f, 0f, 0f, 0.8f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUI.Label(new Rect(r.x, r.y + 20f, w, 70f), "탈출 성공!", titleStyle);
        GUI.Label(new Rect(r.x, r.y + 100f, w, 40f), "기록  " + Format(finishTime), textStyle);
        float best = PlayerPrefs.GetFloat(BestKey, finishTime);
        GUI.Label(new Rect(r.x, r.y + 140f, w, 40f), "최고 기록  " + Format(best), textStyle);
        GUI.Label(new Rect(r.x, r.y + 195f, w, 40f), "F5 : 다시 도전", textStyle);
    }
}
