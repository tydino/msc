using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjectButtonStore : MonoBehaviour
{
    public objectData ThisObject;
    int ObjectIDOnPlace;

    public Text objectName;
    public Image objectImage;
    public Text coinText;
    public Text diamondText;

    public void IClicked()
    {
        if (ThisObject.worthInCoins <= Currency.coins && ThisObject.coins == true)
        {
            Currency.coins = Currency.coins - ThisObject.worthInCoins;
            GridBuildingSystem.current.InitializeWithBuilding(objectHandler.current.objectObjects[ObjectIDOnPlace].PrefabObj);
            GridBuildingSystem.current.temp.setClickedToThisObject();
            SaveData.current.save();
        }
        else if (ThisObject.worthInDiamonds <= Currency.diamonds && ThisObject.diamonds == true)
        {
            Currency.diamonds = Currency.diamonds - ThisObject.worthInDiamonds;
            GridBuildingSystem.current.InitializeWithBuilding(objectHandler.current.objectObjects[ObjectIDOnPlace].PrefabObj);
            GridBuildingSystem.current.temp.setClickedToThisObject();
            SaveData.current.save();
        }
        interactionHandler.current.shopUI.SetActive(false);
    }

    public void SetupButton(objectData ObjectData)
    {
        ThisObject = ObjectData;
        ObjectIDOnPlace = ThisObject.objectID;

        objectName.text = ThisObject.objectName;
        objectImage.sprite = ThisObject.psd;

        if (ThisObject.coins)
        {
            coinText.gameObject.SetActive(true);
            diamondText.gameObject.SetActive(false);
            coinText.text = "Coins: " + ThisObject.worthInCoins.ToString();
        }
        if (ThisObject.diamonds)
        {
            coinText.gameObject.SetActive(false);
            diamondText.gameObject.SetActive(true);
            diamondText.text = "Diamonds: " + ThisObject.worthInDiamonds.ToString();
        }
    }
}
