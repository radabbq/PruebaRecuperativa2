using UnityEngine;

public class KeyCounter : MonoBehaviour
{
    int keysDestroyed;

    void OnEnable()//Las llaves no se reinician por el tema de que Start ejecuta esto una sola vez mientras que OnEnable se ejecuta mientras exista un OnDisable y ambos se ejecutan intercaladamente.
    {
        GameEvents.OnTargetDestroyed += TargetDestroyedHandler;
    }

    void OnDisable()
    {
        GameEvents.OnTargetDestroyed -= TargetDestroyedHandler;
    }

    void TargetDestroyedHandler(GameItem gameItem)
    {
        if (gameItem == GameItem.Key)
        {
            keysDestroyed++;
            Debug.Log($"Llaves destruidas: {keysDestroyed}");
        }
    }
}
