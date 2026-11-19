using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Artifact Database", menuName = "Artifact Database")]
public class ArtifactDatabase : ScriptableObject
{
    public List<AbilityDefinition> abilities;
}
