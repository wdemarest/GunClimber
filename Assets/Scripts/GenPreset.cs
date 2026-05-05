[System.Serializable]
public class GenPreset
{
    public string Name;

    public float TerrainDensity;// = 0.1f; // Number of terrains per unit area
    public float NoiseThreshold;// = 0.8f; // Threshold for terrain placement
    public float NoiseScaleA;// = 10f;
    public float NoiseScaleBX;// = 40f;
    public float NoiseScaleBY;// = 40f;

    public float TerSizeMax;
    public float TerSizeMin;


    public float BoostDensity;

    public bool PlaceVoidSpheres = false;

    public string RotCurve = "default";

}

[System.Serializable]
public class Data
{ 
    public string usingPreset;
    public GenPreset[] genPresets;
}