using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class universalObjects_script : ScriptableObject
{
    public List<objects> Object;
    public string NEVER = "DELETE THIS SCRIPTABLE OBJECT!";

    [System.Serializable]
    public struct objects
    {
        public objectData mainOrDefaultObjectData;
        public List<objectPerPlace> ObjectPerPlace;
        public bool hasSpecificObjectPerPlace;
    }
    [System.Serializable]
    public struct objectPerPlace
    {
        public string PlaceID;
        public objectData PlaceData;
    }
}
