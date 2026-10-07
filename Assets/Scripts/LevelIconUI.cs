using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelButtonUI : MonoBehaviour
{
    public Button button;
    public TMP_Text levelNumber;

    public GameObject[] backgroundStars;
    public GameObject[] activeStars;

    public GameObject lockIcon;

    private int level;

    public void Setup(int levelNumberValue, int stars, bool locked)
    {
        level = levelNumberValue;

        levelNumber.text = level.ToString();

        if (locked)
        {
            button.interactable = false;

            levelNumber.gameObject.SetActive(false);

            foreach (GameObject star in backgroundStars)
                star.SetActive(false);

            foreach (GameObject star in activeStars)
                star.SetActive(false);

            lockIcon.SetActive(true);
        }
        else
        {
            button.interactable = true;

            levelNumber.gameObject.SetActive(true);

            foreach (GameObject star in backgroundStars)
                star.SetActive(true);

            lockIcon.SetActive(false);

            for (int i = 0; i < activeStars.Length; i++)
            {
                activeStars[i].SetActive(i < stars);
            }
        }
    }

    public void OpenLevel()
    {
        Debug.Log("Открыт уровень: " + level);
    }
}