using UnityEngine;
using UnityEngine.UI; 

public class IconManager : MonoBehaviour
{
    public Image ak47Icon;
    public Image m4Icon;

    public Color activeColor = new Color(1f, 1f, 1f, 1f); 
    public Color inactiveColor = new Color(1f, 1f, 1f, 0.3f); 

    public void UpdateIcons(int activeWeaponIndex)
    {
        if (activeWeaponIndex == 0)
        {
            ak47Icon.color = activeColor;
            m4Icon.color = inactiveColor;
        }
        else
        {
            ak47Icon.color = inactiveColor;
            m4Icon.color = activeColor;
        }
    }
    void Start()
    {
        UpdateIcons(0);
    }
}