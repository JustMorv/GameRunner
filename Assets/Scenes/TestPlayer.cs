using System;
using UnityEngine;

public class TestPlayer : MonoBehaviour
{
    int lvl = 10;
    int scrore = 0;
    void Start()
    {
        if (lvl <= 18 )
        {
            Debug.Log("Оформят ипотеку");
        }
        //else if (name == "Вася" & age =18)
        //{
        //    то тогда что-тогда что-тогда 
        //}
        else
        {
            Debug.Log("НЕ оформим");
        }
        //есть имя, и есть возрас.
        //    если имя Вася и возраст 18 то можешь войти в клуб
        //если имя андрей  и возраст 22
        //    можешь пойти за хлебом;
        //если имя саня и возраст 10
        //    можешь пойди домой
        //писать через "&"  name  = "вася" & age <=18

    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            scrore = scrore + 1;
            Debug.Log("ваш счёт: " +  scrore);
        }

    }
}
