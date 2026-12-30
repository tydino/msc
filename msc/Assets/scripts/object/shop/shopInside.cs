using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class shopInside : MonoBehaviour
{
    public static shopInside current;
    public List<GameObject> Icons;
    public List<GameObject> ObjectIcons;
    public Slider slider;
    public Slider objectSlider;

    private void Awake()
    {
        current = this;
    }

    public void Open()
    {
        if (Icons.Count <= 0)
        {
            foreach (creatureData cd in creatureHandler.current.creatureObjects)
            {
                if (cd.creatureInIslandID != -1)//-1 is used by the null creature!
                {
                    GameObject temp = Instantiate(interactionHandler.current.StoreFront);
                    temp.transform.SetParent(interactionHandler.current.ShopObj.transform, false);
                    temp.GetComponent<CreatureButtonStore>().SetupButton(cd);
                    shopInside.current.Icons.Add(temp);
                }
            }

            for(int i = 0;i< objectHandler.current.objectObjects.Object.Count;i++)
            {
                if (objectHandler.current.objectObjects.Object[i].mainOrDefaultObjectData.canBeBought)
                {
                    GameObject temp = Instantiate(interactionHandler.current.ObjectStoreFront);
                    temp.transform.SetParent(interactionHandler.current.ShopObjectObj.transform, false);
                    temp.GetComponent<ObjectButtonStore>().SetupButton(objectHandler.current.objectObjects.Object[i].mainOrDefaultObjectData);
                    shopInside.current.ObjectIcons.Add(temp);
                }
            }

            slider.maxValue = Icons.Count - 1;
            objectSlider.maxValue = ObjectIcons.Count - 1;
        }
    }
    void Update()
    {
        if (interactionHandler.current.shopUI_creatures.activeSelf)
        {
            for (int i = 0; i < Icons.Count; i++)
            {
                if (slider.value == i)
                {
                    Icons[i].SetActive(true);
                }
                else
                {
                    Icons[i].SetActive(false);
                }
            }
        }
        if (interactionHandler.current.shopUI_objects.activeSelf)
        {
            for (int i = 0; i < ObjectIcons.Count; i++)
            {
                if (objectSlider.value == i)
                {
                    ObjectIcons[i].SetActive(true);
                }
                else
                {
                    ObjectIcons[i].SetActive(false);
                }
            }
        }
    }
}
