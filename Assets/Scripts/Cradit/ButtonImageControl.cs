using UnityEngine;
using UnityEngine.UI;

public class ButtonImageControl : MonoBehaviour
{
    public GameObject targetImage; // 제어할 이미지 오브젝트

    public void OnButtonClick()
    {
        // 현재 활성화 상태를 반전시킴 (true -> false, false -> true)
        targetImage.SetActive(!targetImage.activeSelf);
    }
}