using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FootstepMaterial
{
    public string name;
    public List<Material> materials;
    public List<TerrainLayer> terrainLayers;
    public AudioClip footstepSoundA;
    public AudioClip footstepSoundB;
}