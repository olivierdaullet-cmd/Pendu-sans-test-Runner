using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System.Collections;

public class HangmanFinalPlayModeTests
{
    [UnityTest]
    public IEnumerator Engine_FrameUpdate_Works()
    {
        // 1. Création d'un objet de test
        GameObject testObject = new GameObject("TestTimer");
        float startFrameCount = Time.frameCount;

        // 2. On attend 3 frames réelles du moteur Unity
        yield return null;
        yield return null;
        yield return null;

        // 3. Assertion : Le compteur de frames doit avoir avancé
        Assert.Greater(Time.frameCount, startFrameCount, "Le moteur Unity doit avancer dans le temps en PlayMode.");
        
        GameObject.Destroy(testObject);
    }
}