using UnityEngine;

[DisallowMultipleComponent]
public class UniqueID : MonoBehaviour
{
    [SerializeField] private string id;
    public string ID => id;

#if UNITY_EDITOR
    private void OnValidate()
    {
        // Don't bake an ID into the prefab asset itself, or every goblin would share it
        if (UnityEditor.PrefabUtility.IsPartOfPrefabAsset(this)) { id = ""; return; }
        var stage = UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage();
        if (stage != null && stage.IsPartOfPrefabContents(gameObject)) { id = ""; return; }

        // Make a new ID if this one is empty or a Ctrl+D copy of another goblin
        if (string.IsNullOrEmpty(id) || IsDuplicate())
        {
            id = System.Guid.NewGuid().ToString();
            UnityEditor.EditorUtility.SetDirty(this);
        }
    }

    private bool IsDuplicate()
    {
        foreach (var other in FindObjectsByType<UniqueID>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (other != this && other.id == id) return true;
        return false;
    }
#endif
}