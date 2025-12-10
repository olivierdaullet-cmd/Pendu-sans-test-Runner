using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class LetterButtonHandler : MonoBehaviour
{
    private UIDocument uiDocument;
    private Label wordLabel;
    private Label messageLabel;
    private HangmanGameLogic gameLogic;
    private HangmanUI hangmanUI;

    private Coroutine blinkRoutine = null;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        gameLogic = GetComponent<HangmanGameLogic>();
        hangmanUI = GetComponent<HangmanUI>();
       

        var root = uiDocument.rootVisualElement;

        // Label pour afficher le mot
        wordLabel = root.Q<Label>("WordLabel");
        

        // Label pour le message
        messageLabel = root.Q<Label>("MessageLabel");
        if (messageLabel != null)
        {
            // complètement transparent au début
            messageLabel.style.opacity = 0f;
        }

        // On récupère tous les boutons d’un coup
        var allButtons = root.Query<Button>().ToList();

        foreach (var btn in allButtons)
        {
            // On ne garde que ceux qui commencent par “Btn”
          if (!btn.name.StartsWith("Btn") || btn.name == "BtnRestart")
        continue;

            btn.clicked += () =>
            {
                // On récupère la lettre écrite sur le bouton
                string letterString = btn.text;
                if (string.IsNullOrEmpty(letterString))
                    return;

                char letter = letterString[0];

                Debug.Log("Lettre cliquée : " + letter);

                // On révèle la lettre dans le mot
                string newMasked = gameLogic.RevealLetter(letter);
                wordLabel.text = newMasked;

                // Si la lettre est absente → erreur → pendu avance + opacité
                if (!gameLogic.secretWord.Contains(letter.ToString()))
                {
                    hangmanUI.AdvanceStage();
                    UpdateWarningOpacity();
                }

                // Met à jour message (gagné / perdu) et éventuellement lock les boutons
                UpdateMessageAndMaybeLock(root);

                // IMPORTANT : on désactive ce bouton après utilisation
                btn.SetEnabled(false);
            };
        }
         // Bouton Restart
         Button btnRestart = root.Q<Button>("BtnRestart");
        if (btnRestart != null)
        {
            btnRestart.clicked += () =>
            {
                RestartGame(root);
            };
        }
    }

    private void UpdateMessageAndMaybeLock(VisualElement root)
    {
        if (messageLabel == null || gameLogic == null)
            return;

        // Victoire
        if (gameLogic.isWon)
        {
            messageLabel.text = "GAGNÉ !";
            messageLabel.style.color = new StyleColor(Color.green);
            messageLabel.style.opacity = 1f; // apparition instantanée

            // Désactiver tous les boutons
           var buttons = root.Query<Button>().ToList();
foreach (var b in buttons)
{
    // On ne désactive PAS BtnRestart
    if (b.name.StartsWith("Btn") && b.name != "BtnRestart")
        b.SetEnabled(false);
}


            // Lancer clignotement (coroutine)
            if (blinkRoutine == null)
                blinkRoutine = StartCoroutine(BlinkMessage());

            return;
        }
        // Défaite
        else if (gameLogic.isLost)
        {
            messageLabel.text = "PERDU...";
            messageLabel.style.color = new StyleColor(Color.red);

           var buttons = root.Query<Button>().ToList();
foreach (var b in buttons)
{
    if (b.name.StartsWith("Btn") && b.name != "BtnRestart")
        b.SetEnabled(false);
}

        }
    }
    private void RestartGame(VisualElement root)
{
    if (gameLogic == null || hangmanUI == null)
        return;

    // Stopper le clignotement s'il est en cours
    if (blinkRoutine != null)
    {
        StopCoroutine(blinkRoutine);
        blinkRoutine = null;
    }

    // Relancer une nouvelle partie côté logique
    gameLogic.StartNewGame();

    // Mettre à jour l'affichage du mot
    if (wordLabel != null)
        wordLabel.text = gameLogic.currentMasked;

    // Réinitialiser le message
    if (messageLabel != null)
    {
        messageLabel.text = "";
        messageLabel.style.opacity = 0f;
    }

    // Réinitialiser le pendu
    hangmanUI.ResetStage();

    // Réactiver tous les boutons de lettres
    var buttons = root.Query<Button>().ToList();
    foreach (var b in buttons)
    {
        if (b.name.StartsWith("Btn") && b.name != "BtnRestart")
            b.SetEnabled(true);
    }
}


    private void UpdateWarningOpacity()
    {
        if (messageLabel == null || gameLogic == null)
            return;

        // errors va de 0 à maxErrors (par ex. 7)
        float ratio = Mathf.Clamp01((float)gameLogic.errors / gameLogic.maxErrors);

        // UI Toolkit : 0 = transparent, 1 = opaque
        messageLabel.style.opacity = ratio;
    }

    private IEnumerator BlinkMessage()
    {
        bool visible = true;

        while (true)
        {
            // alterne visible / invisible
            visible = !visible;

            // Mettre l’opacité à 1 ou 0
            messageLabel.style.opacity = visible ? 1f : 0f;

            // Attendre 0.5 secondes
            yield return new WaitForSeconds(0.5f);
        }
    }
}
