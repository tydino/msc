using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class timer : MonoBehaviour
{
    public float tempo;
    public static float Tempo;

    public List<t_creaturesNeeded> creaturesNeededForEachTime;
    [Header("limit is 1 less then song's true end")]
    public int limit;
    public Animator a;
    public static int Timer;

    private void Awake()
    {
        Tempo = tempo;
    }

    void Start()
    {
        if(tempo == 0)
        {
            Debug.LogError("FORGOT TO SET TEMPO IN timer SCRIPT");
        }
        Timer = -2;
    }

    void Update()
    {
        if(limit < Timer)
        {
            Timer = 0;
        }
    }

    public void Tick()
    {
        if(Hotel_universal.current.Hotel.GetComponent<Hotel_widget>().maxBeds == 0)
        {
            Hotel_universal.current.Hotel.GetComponent<Hotel_widget>().setMaxBeds();
        }
        Timer++;
        if (Timer > -1)
        {
            bool contains = false;
            while (contains == false)
            {
                foreach (int ID in creaturesNeededForEachTime[Timer].creatureIdNeeded)
                {
                    foreach (sd_CreatureHandler sdh in creatureHandler.current.creatureInformation)
                    {
                        if (sdh.CreatureID == ID && sdh.asleep == false)
                        {
                            contains = true;
                        }
                    }
                }
                if (Remarvv())
                {
                    contains = true;
                }
                if (contains == false)
                {
                    Timer++;
                }
                if (limit < Timer)
                {
                    Timer = 0;
                    break;
                }
            }
        }
    }

    public bool Remarvv()
    {
        foreach(sd_ObjectHandler sdoh in objectHandler.current.objectInformation)
        {
            if(sdoh.ObjectID == 5)
            {
                return true;
            }
        }
        return false;
    }
}

[System.Serializable]
public class t_creaturesNeeded
{
    public List<int> creatureIdNeeded;
    public bool CanHaveRemarvv;
}
