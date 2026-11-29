using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    [Header("Settings")]
    private int StickCount;
    [Header("Prefabs")]
    public MainCircle mainCirclePrefab;
    public Stick stickPrefab;
    public Stick constantStickPrefab;
    [Header("Tiles")]
    public Transform circleTile;
    public Transform stickTile;
    [Header("Lists")]
    public List<Stick> Sticks;
    
    public void StartLevel(int levelNo)
    {
        var state = UnityEngine.Random.state;
        UnityEngine.Random.InitState(levelNo);
        GenerateMainCircle(levelNo);
        if (levelNo > 3)
        {
            GenerateConstantSticks();
        }

        int baseStickCount = 10;
        if (levelNo < 50)
        {
            StickCount = baseStickCount + levelNo/2+1;
        }
        else if(levelNo < 100)
        {
            int sticksAtLevel50 = baseStickCount + (50 / 2) + 1;
            StickCount = sticksAtLevel50 + ((levelNo - 50) / 6);
        }
        else if (levelNo < 200)
        {
            int sticksAtLevel100 = baseStickCount + (100 / 4) + 1;
            StickCount = sticksAtLevel100 + ((levelNo - 100) / 6);
        }
        
        GenerateSticks(StickCount);
        float baseSpinSpeed = 75;
        if (levelNo < 5)
        {
            mainCirclePrefab.SpinSpeed = baseSpinSpeed;
        }
        else if (levelNo < 10)
        {
            mainCirclePrefab.SpinSpeed = baseSpinSpeed * 1.20f;
        }
        else if (levelNo < 15)
        {
            mainCirclePrefab.SpinSpeed = baseSpinSpeed * 1.30f;
        }
        else if (levelNo < 20)
        {
            mainCirclePrefab.SpinSpeed = baseSpinSpeed * 1.40f;
        }
        else if (levelNo < 25)
        {
            mainCirclePrefab.SpinSpeed = baseSpinSpeed * 1.55f;
        }
        else if (levelNo < 30)
        {
            mainCirclePrefab.SpinSpeed = baseSpinSpeed * 1.70f;
        }
        else if (levelNo < 35)
        {
            mainCirclePrefab.SpinSpeed = baseSpinSpeed * 1.85f;
        }
        else if (levelNo >= 35)
        {
            mainCirclePrefab.SpinSpeed = baseSpinSpeed * 1.95f;
        }
        UnityEngine.Random.state = state;
    }
    public void GenerateMainCircle(int levelNo)
    {
        if (mainCirclePrefab == null) return;
        
        var newMainCircle = Instantiate(mainCirclePrefab);
        newMainCircle.transform.position = circleTile.position;
        mainCirclePrefab = newMainCircle;
        mainCirclePrefab.UpdateLevelTMP(levelNo);
    }
    public void GenerateSticks(int stickCount)
    {
        if (stickPrefab != null)
        {
            for (int i = 0; i < stickCount; i++)
            {

                var newStick = Instantiate(stickPrefab);
                newStick.transform.position = stickTile.position;
                newStick.SetNumberOfSticks(i+1);
                //newStick.stickNumber.transform.LookAt(Vector2.up);
                bool isFirstToShoot = (i == stickCount - 1);
                newStick.SetTextActive(isFirstToShoot);
                Sticks.Add(newStick);
            }
        }
    }
    private void GenerateConstantSticks()
    {
        if (constantStickPrefab == null || mainCirclePrefab == null) return;

        Vector3 center = mainCirclePrefab.transform.position;
        float radius = mainCirclePrefab.GetComponent<CircleCollider2D>().radius * mainCirclePrefab.transform.lossyScale.x;

        for (int i = 0; i < 5; i++)
        {
            // %50 şansla üret
            if (UnityEngine.Random.value < 0.5f)
            {
                float currentAngle = i * 72f;
                float rad = currentAngle * Mathf.Deg2Rad;

                // Çember yüzeyindeki konum
                Vector3 spawnPos = center + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * radius;

                // Çubuğun çemberin merkezine dik durmasını sağlayan açı
                Vector3 dirFromCenter = (spawnPos - center).normalized;
                Quaternion stickRotation = Quaternion.FromToRotation(Vector3.down, dirFromCenter);

                // Üret ve DÖNEN ÇEMBERİN ÇOCUĞU YAP (4. parametre)
                var newConstantStick = Instantiate(constantStickPrefab, spawnPos, stickRotation, mainCirclePrefab.transform);

                // Sabit çubuğun fizik ve durum ayarlarını yapıyoruz
                newConstantStick.col.enabled = true;
                if (newConstantStick.rb != null)
                {
                    newConstantStick.rb.bodyType = RigidbodyType2D.Kinematic;
                    newConstantStick.rb.linearVelocity = Vector2.zero;
                }
                newConstantStick.SetTextActive(false);
            }
        }
    }
}
