using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class screenmenu : MonoBehaviour
{
    public GameObject shopPanel;
    public Text appleText;

    public int appleCount = 10;

    // ===== PLAY =====
    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }

    // ===== SHOP =====
    public void OpenShop()
    {
        shopPanel.SetActive(true);
        UpdateUI();
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
    }

    // ===== CHECK ĐÃ MUA CHƯA =====
    public bool IsSkinBought(int index)
    {
        // skin 0 free
        return PlayerPrefs.GetInt("Skin_" + index, index == 0 ? 1 : 0) == 1;
    }

    // ===== MUA SKIN =====
    public void BuySkin(int index, int price)
    {
        if (IsSkinBought(index))
        {
            Debug.Log("Đã mua rồi!");
            return;
        }

        if (appleCount >= price)
        {
            appleCount -= price;
            PlayerPrefs.SetInt("Skin_" + index, 1); // mở khóa
            UpdateUI();

            Debug.Log("Mua skin " + index);
        }
        else
        {
            Debug.Log("Không đủ táo!");
        }
    }

    // ===== CHỌN SKIN =====
    public void SelectSkin(int index)
    {
        if (!IsSkinBought(index))
        {
            Debug.Log("Chưa mua skin này!");
            return;
        }

        PlayerPrefs.SetInt("Skin", index);
        Debug.Log("Đang dùng skin: " + index);
    }

    void UpdateUI()
    {
        if (appleText != null)
            appleText.text = "🍎 " + appleCount;
    }

    // ===== QUIT =====
    public void QuitGame()
    {
        Application.Quit();
    }
}