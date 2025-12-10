using UnityEngine;
using UnityEngine.UIElements;

public class HangmanUI : MonoBehaviour
{
    // Mets tes sprites ici dans l'inspecteur (poteau, tête, etc.)
    public Sprite[] penduSprites;

    private VisualElement imgPendue;
    private int currentStage = 0;

    private void OnEnable()
    {
        // Récupère l'UIDocument sur le même GameObject
        UIDocument uiDoc = GetComponent<UIDocument>();
        if (uiDoc == null)
        {
            Debug.LogError("HangmanUI : pas de UIDocument sur ce GameObject.");
            return;
        }

        // Récupère la racine et l'élément ImgPendue
        VisualElement root = uiDoc.rootVisualElement;
        imgPendue = root.Q<VisualElement>("ImgPendue");

        if (imgPendue == null)
        {
            Debug.LogError("HangmanUI : impossible de trouver 'ImgPendue' dans l'UI.");
            return;
        }

        // Affiche la première image (si elle existe)
        UpdateImage();
    }

    private void UpdateImage()
    {
        if (imgPendue == null || penduSprites == null || penduSprites.Length == 0)
            return;

        currentStage = Mathf.Clamp(currentStage, 0, penduSprites.Length - 1);
        Sprite sprite = penduSprites[currentStage];

        imgPendue.style.backgroundImage = new StyleBackground(sprite);
    }
    public void AdvanceStage()
{
    currentStage++;
    if (currentStage >= penduSprites.Length)
        currentStage = penduSprites.Length - 1;

    UpdateImage();
}


    // Juste pour TESTER : appuie sur ESPACE pour passer à l'étape suivante du pendu
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            currentStage++;
            if (currentStage >= penduSprites.Length)
                currentStage = penduSprites.Length - 1; // reste sur la dernière image

            UpdateImage();
        }
    }
    public void ResetStage()
{
    currentStage = 0;
    UpdateImage();
}
}
