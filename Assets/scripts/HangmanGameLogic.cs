using UnityEngine;

public class HangmanGameLogic : MonoBehaviour
{
    // --- Singleton Pattern ---
    public static HangmanGameLogic Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this); // Détruit cette instance si une autre existe déjà
        }
        else
        {
            Instance = this; // Définit cette instance comme le Singleton
            // Optionnel: DontDestroyOnLoad(gameObject); si le script doit persister entre les scènes
        }
    }
    // -------------------------

    [Header("Liste de mots (tu peux les modifier dans l'Inspector)")]
    public string[] words = new string[]
    {
        "POMME", "BANANE", "ORANGE", "KIWI", "FRAISE",
        "ABRICOT", "CERISE", "ANANAS", "RAISIN", "MANGUE",
        "PATATE", "CAROTTE", "TOMATE", "SALADE", "OIGNON",
        "ORDINATEUR", "CLAVIER", "UNITY", "PENDU", "PATTERN"
    };

    [Header("Infos de la partie en cours")]
    public string secretWord;      // mot à deviner
    public string currentMasked;   // _ _ _ _ _
    public int errors = 0;
    public int maxErrors = 7;      // nombre d'erreurs avant défaite

    public bool isWon = false;
    public bool isLost = false;

    private void Start()
    {
        StartNewGame();
    }

    // 👇 C'EST CETTE MÉTHODE QUE LetterButtonHandler APPELLE
    public void StartNewGame()
    {
        // Choix du mot aléatoire
        if (words != null && words.Length > 0)
        {
            int index = Random.Range(0, words.Length);
            secretWord = words[index].ToUpper();
        }
        else
        {
            if (string.IsNullOrEmpty(secretWord))
                secretWord = "POMME";

            secretWord = secretWord.ToUpper();
        }

        currentMasked = MaskWord(secretWord);
        errors = 0;
        isWon = false;
        isLost = false;
    }

    public string MaskWord(string word)
    {
        string result = "";

        foreach (char c in word)
        {
            if (c == ' ')
                result += "  ";
            else
                result += "_ ";
        }

        return result.Trim();
    }

    public string RevealLetter(char letter)
    {
        if (isWon || isLost)
            return currentMasked;

        letter = char.ToUpper(letter);

        char[] maskedArray = currentMasked.Replace(" ", "").ToCharArray();
        char[] secretArray = secretWord.ToCharArray();

        bool found = false;

        for (int i = 0; i < secretArray.Length; i++)
        {
            if (secretArray[i] == letter)
            {
                maskedArray[i] = letter;
                found = true;
            }
        }

        currentMasked = string.Join(" ", maskedArray);

        if (!found)
        {
            errors++;
        }

        // Victoire
        if (!currentMasked.Contains("_"))
        {
            isWon = true;
        }

        // Défaite
        if (errors >= maxErrors)
        {
            isLost = true;
        }

        return currentMasked;
    }
}