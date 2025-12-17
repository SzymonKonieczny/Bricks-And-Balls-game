using System;
using System.Collections;
using Unity.Collections;
using Unity.Entities;
using UnityEditor.Search;
using UnityEngine;
public struct GameState
{
    //data
}
public class GameManager : MonoBehaviour
{
    EntityManager entityManager;

    public Action<GameState> onGameEnd;
    bool isGameOver = false;
    bool wasGameStarted = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    EntityQuery ballQuery;
    EntityQuery brickQuery;
    void Start()
    {
        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        ballQuery = entityManager.CreateEntityQuery(typeof(BallComponentData));
        brickQuery = entityManager.CreateEntityQuery(typeof(BrickComponentData));
        
       // StartCoroutine(WaitForECS());
    }
    IEnumerator EndGameIn(float time)
    {
        yield return new WaitForSeconds(time);
        onGameEnd?.Invoke(new GameState());
    }

     public int GetCurrentScore()
    {
        var query = entityManager.CreateEntityQuery(typeof(PlayerComponentData));
        if (!query.IsEmpty)
        {
            var score = query.GetSingleton<PlayerComponentData>().Score;
            return score;
        }
        return -1;
    }


    void Update()
    {
        if (isGameOver)
            return;


        using NativeArray<Entity> ballsInMotion = ballQuery.ToEntityArray(Allocator.Temp); //using coz nativearrays dont fw GC

        if(ballsInMotion.Length > 0 && !wasGameStarted) //if the game wasnt started and a ball appears, the game officially started
        {
            wasGameStarted = true;
            return;
        }
        using NativeArray<Entity> bricksExistent = brickQuery.ToEntityArray(Allocator.Temp); //using coz nativearrays dont fw GC

        if (bricksExistent.Length <1 && wasGameStarted) 
        {
            StartCoroutine(EndGameIn(2));
            isGameOver = true;  
        }
        if (ballsInMotion.Length < 1 && wasGameStarted) 
        {
            StartCoroutine(EndGameIn(2));
            isGameOver = true;
        }
    }
}
