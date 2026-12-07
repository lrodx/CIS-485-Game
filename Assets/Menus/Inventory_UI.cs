using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Inventory_UI : MonoBehaviour
{
    public Transform listContent;      // the Scroll View's Content object
    public Button itemButtonPrefab;    // your row prefab
    public Image detailImage;          // FishImage
    public TMP_Text detailName;        // FishName

    void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        foreach (Transform child in listContent)
            Destroy(child.gameObject);

        detailImage.enabled = false;   // nothing selected yet
        detailName.text = "";

        foreach (int id in Player_Inventory.Items)
        {
            int fishId = id; // copy so each button keeps its own ID
            Button row = Instantiate(itemButtonPrefab, listContent);
            row.GetComponentInChildren<TMP_Text>().text = FishDatabase.Names[fishId];
            row.onClick.AddListener(() => Show(fishId));
        }
    }

    void Show(int id)
    {
        detailImage.sprite = FishDatabase.GetSprite(id);
        detailImage.enabled = true;
        detailName.text = FishDatabase.Names[id];
    }
}