using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Header(" Settings ")]
    [SerializeField] private string nextLevel;
    [SerializeField] private float waitToEndLevel;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            GameManager.Instance.levelEnding = true;

            AudioManager.Instance.PlaySound(9);

            StartCoroutine(EndLevelCoroutine());
        }
    }

    IEnumerator EndLevelCoroutine()
    {
        if (nextLevel == "GameComplete")
            PlayerPrefs.DeleteKey("CurrentLevel");

        else PlayerPrefs.SetString("CurrentLevel", nextLevel);

        yield return new WaitForSeconds(waitToEndLevel);

        SceneManager.LoadScene(nextLevel);
    }
}
