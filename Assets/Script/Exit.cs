using UnityEngine;
using UnityEngine.SceneManagement;

public class Exit : MonoBehaviour
{
    public string sceneName = "";

    bool used;

    void OnTriggerEnter(Collider other)
    {
        if (used) return;
        if (other.GetComponentInParent<PlayerMovement>() == null) return;

        if (string.IsNullOrEmpty(sceneName))
        {
            if (Timer.Instance != null) Timer.Instance.Finish();
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("[Exit] '" + sceneName + "' 씬이 Build Settings 에 없습니다. File > Build Profiles 의 Scene List 에 추가하세요.");
            return;
        }
        used = true;
        SceneManager.LoadScene(sceneName);
    }
}
