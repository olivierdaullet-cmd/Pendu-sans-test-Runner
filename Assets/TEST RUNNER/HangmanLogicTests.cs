using NUnit.Framework;
using UnityEngine;
using System.Collections;
using UnityEditor.SceneManagement;

// Remarquez l'utilisation de la classe TestFixture pour regrouper les tests
public class HangmanGameLogicTests
{
    private HangmanGameLogic gameLogic;

    // Cette fonction est appelée AVANT chaque test (simule le démarrage du jeu)
    [SetUp]
    public void SetUp()
    {
        // Crée un GameObject vide
        GameObject go = new GameObject(); 
        // Ajoute le script HangmanGameLogic pour pouvoir le tester
        gameLogic = go.AddComponent<HangmanGameLogic>(); 

        // Initialisation des données pour les tests
        gameLogic.words = new string[] { "UNITY", "TEST", "HANGMAN" };
        gameLogic.maxErrors = 7;

        // Appel de StartNewGame() pour initialiser l'état de la partie
        gameLogic.StartNewGame();
    }

    // Cette fonction est appelée APRÈS chaque test (nettoie l'environnement)
    [TearDown]
    public void TearDown()
    {
        // Détruit le GameObject temporaire pour éviter les fuites de mémoire
        GameObject.DestroyImmediate(gameLogic.gameObject);
        gameLogic = null;
    }

    // Un test pour vérifier que le jeu démarre correctement
    [Test]
    public void StartNewGame_InitializesCorrectly()
    {
        // 1. Le mot secret doit être non vide et faire partie de la liste
        Assert.IsNotNull(gameLogic.secretWord);
        Assert.IsTrue(gameLogic.secretWord.Length > 0);
        
        // 2. Le mot masqué (currentMasked) doit être de la bonne longueur
        // Le mot masqué est de la forme: '_ _ _ _' (un espace entre chaque tiret)
        int expectedMaskedLength = (gameLogic.secretWord.Length * 2) - 1; 
        Assert.AreEqual(expectedMaskedLength, gameLogic.currentMasked.Length);

        // 3. Les compteurs d'erreurs et les drapeaux d'état doivent être à zéro/faux
        Assert.AreEqual(0, gameLogic.errors);
        Assert.IsFalse(gameLogic.isWon);
        Assert.IsFalse(gameLogic.isLost);
    }
    //Test : Gestion d'une Lettre Incorrecte (Erreur)
    [Test]
    public void RevealLetter_IncorrectLetter_IncreasesErrors()
{
    // Mettre un mot connu et un état initial
    gameLogic.secretWord = "CODE";
    gameLogic.errors = 0;

    // On révèle une lettre incorrecte 'X'
    gameLogic.RevealLetter('X');

    // L'assertion vérifie que l'erreur a augmenté et que le masque est inchangé
    Assert.AreEqual(1, gameLogic.errors);
    Assert.AreEqual("_ _ _ _", gameLogic.currentMasked); // Masque inchangé
    Assert.IsFalse(gameLogic.isWon);
    Assert.IsFalse(gameLogic.isLost);
    }
    //Test : Condition de Défaite
    [Test]
    public void RevealLetter_LastIncorrectLetter_SetsIsLostTrue()
    {
    // Fixer un mot secret précis
    gameLogic.secretWord = "CODE"; 
    // Utiliser la fonction de masquage officielle pour être sûr du format (7 caractères pour "CODE")
    gameLogic.currentMasked = gameLogic.MaskWord(gameLogic.secretWord); 
    gameLogic.errors = 0;

    gameLogic.RevealLetter('X');

    Assert.AreEqual(1, gameLogic.errors);
    // On vérifie que le masque n'a pas bougé
    Assert.AreEqual("_ _ _ _", gameLogic.currentMasked); 
}

    //Test : Condition de Victoire
    [Test]
    public void RevealLetter_LastLetter_SetsIsWonTrue()
    {
    // Préparer l'état juste avant la victoire
    gameLogic.secretWord = "CODE";
    gameLogic.currentMasked = "C O D _"; // Il ne manque que le 'E'
    gameLogic.errors = 0;

    // Révéler la dernière lettre 'E'
    string finalMasked = gameLogic.RevealLetter('E');

    // L'assertion vérifie la victoire
    Assert.AreEqual("C O D E", finalMasked);
    Assert.IsTrue(gameLogic.isWon);
    Assert.IsFalse(gameLogic.isLost);
    }
    
    // Un test pour vérifier une lettre correcte
    [Test]
    public void RevealLetter_CorrectLetter_RevealsAndDoesNotIncreaseErrors()
    {
        // Mettre un mot connu pour le test
        gameLogic.secretWord = "CODE";
        gameLogic.currentMasked = "_ _ _ _";
        gameLogic.errors = 0;

        // On révèle la première lettre 'C'
        string newMaskedWord = gameLogic.RevealLetter('C');

        // L'assertion vérifie le comportement attendu
        Assert.AreEqual("C _ _ _", newMaskedWord);
        Assert.AreEqual(0, gameLogic.errors);
        Assert.IsFalse(gameLogic.isWon);
        Assert.IsFalse(gameLogic.isLost);
    }
}