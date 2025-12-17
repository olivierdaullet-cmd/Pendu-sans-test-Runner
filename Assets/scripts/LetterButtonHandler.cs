using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class LetterButtonHandler : MonoBehaviour
{
    private UIDocument uiDocument;
    private Label wordLabel;
    private Label messageLabel;
    // SUPPRESSION: private HangmanGameLogic gameLogic;
    private HangmanUI hangmanUI; // NOTE: On pourrait aussi faire de HangmanUI un singleton, mais le laisser comme composant est acceptable ici car il est sur le même GameObject.

    private Coroutine blinkRoutine = null;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        // SUPPRESSION: gameLogic = GetComponent<HangmanGameLogic>();
        hangmanUI = GetComponent<HangmanUI>();
       
        // Vérification de l'existence du Singleton
        if (HangmanGameLogic.Instance == null)
        {
             Debug.LogError("Le Singleton HangmanGameLogic est manquant !");
             return;
        }


        VisualElement root = uiDocument.rootVisualElement;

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

                // UTILISATION du Singleton
                string newMasked = HangmanGameLogic.Instance.RevealLetter(letter);
                wordLabel.text = newMasked;

                // Si la lettre est absente → erreur → pendu avance + opacité
                // UTILISATION du Singleton
                if (!HangmanGameLogic.Instance.secretWord.Contains(letter.ToString()))
                {
                    hangmanUI.AdvanceStage();
                    UpdateWarningOpacity();
                }

                // Met à jour message (gagné / perdu) et éventuellement lock les boutons
                UpdateMessageAndMaybeLock(root);

                // Le désactive (important pour la couleur grisée par défaut et l'interaction)
               btn.SetEnabled(false); 
               // Le rend totalement transparent (mais il occupe toujours sa place)
               btn.style.opacity = 0f; 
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
        // UTILISATION du Singleton
        if (messageLabel == null || HangmanGameLogic.Instance == null)
            return;

        // Victoire
        // UTILISATION du Singleton
        if (HangmanGameLogic.Instance.isWon)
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
        // UTILISATION du Singleton
        else if (HangmanGameLogic.Instance.isLost)
        {
            messageLabel.text = "PERDU...";
            messageLabel.style.color = new StyleColor(Color.red);
            // Afficher le mot secret
            char[] secretChars = HangmanGameLogic.Instance.secretWord.ToCharArray();
            wordLabel.text = string.Join(" ", secretChars);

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
    // UTILISATION du Singleton
    if (HangmanGameLogic.Instance == null || hangmanUI == null)
        return;

    // Stopper le clignotement s'il est en cours
    if (blinkRoutine != null)
    {
        StopCoroutine(blinkRoutine);
        blinkRoutine = null;
    }

    // Relancer une nouvelle partie côté logique
    // UTILISATION du Singleton
    HangmanGameLogic.Instance.StartNewGame();

    // Mettre à jour l'affichage du mot
    if (wordLabel != null)
        // UTILISATION du Singleton
        wordLabel.text = HangmanGameLogic.Instance.currentMasked;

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
            b.SetEnabled(true);  // Le rend à nouveau utilisable
            b.style.opacity = 1f; // Le rend totalement visible
    }
}


    private void UpdateWarningOpacity()
    {
        // UTILISATION du Singleton
        if (messageLabel == null || HangmanGameLogic.Instance == null)
            return;

        // errors va de 0 à maxErrors (par ex. 7)
        // UTILISATION du Singleton
        float ratio = Mathf.Clamp01((float)HangmanGameLogic.Instance.errors / HangmanGameLogic.Instance.maxErrors);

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