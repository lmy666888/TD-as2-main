using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public List<Wave> waves; // Wave definitions to spawn
    public Transform startPoint; // Spawn origin for enemies
    public static Spawner instance{get; private set;}
    private int enemynumber = 0; 
    private void Awake(){
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator SpawnWaves(){
        if (waves == null || waves.Count == 0)
        {
            Debug.LogError("Spawner: waves list is empty. Please add at least one Wave in the Inspector.");
            yield break;
        }
        int waveIndex = 0;
        foreach (Wave wave in waves){
            waveIndex++;
            if(build.Instance != null){
                build.Instance.SetWave(waveIndex, waves.Count);
            }
            // Spawn enemies for this wave at defined rate
            for (int i = 0; i < wave.count; i++){
                // Debug which prefab is being spawned to locate issues like duplicate SceneVariables
                Debug.Log($"Spawning prefab: {wave.enemyPrefab?.name ?? "<null>"} (wave {waveIndex}, index {i})");
                if (wave.enemyPrefab == null)
                {
                    Debug.LogError($"Wave {waveIndex} has a null enemyPrefab at index {i}.");
                    continue;
                }
                if (startPoint == null)
                {
                    Debug.LogError("Spawner.startPoint is null. Please assign a Start Point in the Inspector.");
                    yield break;
                }
                var spawned = Instantiate(wave.enemyPrefab, startPoint.position, startPoint.rotation);
                // Defensively remove any SceneVariables component accidentally included in the enemy prefab
                // Use reflection to avoid hard dependency if VisualScripting package changes or is absent
                System.Type sceneVarsType = System.Type.GetType("Unity.VisualScripting.SceneVariables, Unity.VisualScripting.Core");
                if (sceneVarsType == null)
                {
                    sceneVarsType = System.Type.GetType("Unity.VisualScripting.SceneVariables");
                }
                if (sceneVarsType != null)
                {
                    var comps = spawned.GetComponentsInChildren(sceneVarsType, true);
                    foreach (var comp in comps)
                    {
                        Debug.LogWarning($"Removing SceneVariables from spawned prefab {wave.enemyPrefab.name}.");
                        Destroy(comp);
                    }
                }
                enemynumber++;
                yield return new WaitForSeconds(wave.rate);
            }
            // Wait until all enemies are destroyed before next wave
            while (enemynumber>0){
                yield return null;
            }
        }
     
        if (GameManager.Instance != null)
        {
            GameManager.Instance.totalWaves = waves != null ? waves.Count : 0;
            GameManager.Instance.OnAllWavesCleared();
        }
        yield return null;
    }
    public void deleteenmy(){
        // Called by enemy when it dies or reaches end
        if(enemynumber>0){
            enemynumber--;
        }
    }
}
