using UnityEngine;

public class LevelMenuManager : MonoBehaviour
{
    public int levelCount = 20;
    public int firstLockedLevel = 16;

    public int[] levelStars;

    public GameObject levelButtonPrefab;
    public Transform levelsContainer;

    public GameObject playButton;
    public GameObject levelMenu;

    private void Start()
    {
        levelMenu.SetActive(false);
        GenerateLevels();
    }

    public void OpenLevelMenu()
    {
        playButton.SetActive(false);
        levelMenu.SetActive(true);
    }

    public void CloseLevelMenu()
    {
        levelMenu.SetActive(false);
        playButton.SetActive(true);
    }

    private void GenerateLevels()
    {
        for (int i = 0; i < levelCount; i++)
        {
            GameObject newLevel =
                Instantiate(levelButtonPrefab, levelsContainer);

            LevelButtonUI levelUI =
                newLevel.GetComponent<LevelButtonUI>();

            int levelNumber = i + 1;

            bool locked =
                levelNumber >= firstLockedLevel;

            int stars = 0;

            if (levelStars != null &&
                i < levelStars.Length)
            {
                stars = Mathf.Clamp(levelStars[i], 0, 3);
            }

            levelUI.Setup(
                levelNumber,
                stars,
                locked
            );
        }
    }
}