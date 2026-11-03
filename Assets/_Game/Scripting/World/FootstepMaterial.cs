using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FootstepMaterial
{
    public List<Material> materials;
    public List<TerrainLayer> terrainLayers;
    public AudioClip[] footstepSounds;
}