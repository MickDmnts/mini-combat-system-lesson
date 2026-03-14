using System;
using UnityEngine;

public class GameLogic : MonoBehaviour
{ 
    public Health health;
    [SerializeField] bool takeDmg;
    [SerializeField] bool heal;

    void Awake()
    {
        health= new Health(100);
    }

    void Update()
    {
        if (takeDmg)
        {
            health.TakeDmg(10);
            takeDmg =false;
        }

        if (heal)
        {
            health.Heal(15);
            heal = false;
        }
    }
}
