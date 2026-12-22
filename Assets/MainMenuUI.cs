using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuUI : MonoBehaviour
{
    private Button playButton;
    private Button editButton;
    void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        playButton = root.Q<Button>("PlayBoardButton");
        editButton = root.Q<Button>("EditBoardButton");

        playButton.RegisterCallback<ClickEvent>(OnPlayButtonClicked);
        editButton.RegisterCallback<ClickEvent>(OnEditButtonClicked);

    }

    private void OnPlayButtonClicked(ClickEvent clickEvent)
    {
        Debug.Log("Play Button Pressed");
    }
    private void OnEditButtonClicked(ClickEvent clickEvent)
    {
        Debug.Log("Edit Button Pressed");
        SceneManager.LoadSceneAsync("Board");
    }

}
