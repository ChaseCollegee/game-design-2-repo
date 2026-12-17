using UnityEngine;
using System.Text;

[DisallowMultipleComponent]
public class UniqueID : MonoBehaviour
{
    [SerializeField]private string id;

    // Built on first use, e.g. "Scene2/Enemies#0/Goblin (3)#3"
    public string ID => id ??= BuildID();

    private string BuildID()
    {
        var sb = new StringBuilder();
        for (Transform t = transform; t != null; t = t.parent)
            sb.Insert(0, "/" + t.name + "#" + t.GetSiblingIndex());
        return gameObject.scene.name + sb;
    }
}