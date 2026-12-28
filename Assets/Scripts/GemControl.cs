using System;
using System.Security.Cryptography;
using UnityEngine;

public class GemControl : MonoBehaviour
{
    [SerializeField] int rotateSpeed = 2;
    [SerializeField] AudioSource gemCollect;
    [SerializeField] int gemScore=100; //adaugam 100 daca luam un bluegem

    void Update()
    {
        transform.Rotate(0, rotateSpeed, 0, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        ScoreControl.totalScore += gemScore;
        gemCollect.Play();
        Destroy(gameObject);
    }
}
