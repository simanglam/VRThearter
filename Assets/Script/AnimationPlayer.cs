using System;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;
using System.IO.Pipes;

public class AnimationPlayer : MonoBehaviour
{
    [SerializeField] public Animator animator;
    [SerializeField] public Animation[] animations;
    [SerializeField] public String nextScene;
    private void Start()
    {
        StartCoroutine(PlayAnimation());
        
    }

    IEnumerator PlayAnimation()
    {
        foreach (var animation in animations)
        {
            animation.Play();
            yield return null;
            yield return new WaitUntil(() =>
            !animation.IsPlaying(animation.name)
        );
        }

        if (nextScene != "")
            SceneManager.LoadScene(nextScene);
    }

    private void Update()
    {
        
    }
}
