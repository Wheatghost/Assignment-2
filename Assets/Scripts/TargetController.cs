using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class TargetController : MonoBehaviour
{
   public ScoreboardController scoreboardController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        scoreboardController.Score++;
    }
}
