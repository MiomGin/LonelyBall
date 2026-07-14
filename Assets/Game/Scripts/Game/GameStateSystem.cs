using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using JetBrains.Annotations;
using UnityEngine.Events;
using System;

[System.Serializable]
public class PlayerConfig
{
    public float HP;
    public bool canSuperDash;
    public bool canAttack;
    public int maxDashFrequency;
    public int maxSDFrequency;
    public float ATK;
}

[System.Serializable]
public class PoolConfig
{
    public BasePool poolPrefab;
    [HideInInspector] public BasePool poolInstance;
    public PoolInfo poolInfo;
    
    //public List<SpawnInfo> spawnInfos;
}

[System.Serializable]
public class LevelPhaseConfig
{
    public float duration;
    public List<PoolConfig> poolConfigs;
}

public class GameStateSystem : MonoBehaviour
{
    public static GameStateSystem Instance { get; private set; }

    public List<LevelPhaseConfig> levelPhaseConfigs;
    public PlayerConfig playerConfig;

    public GameObject restartCanvas;


    [SerializeField] private int currentPhase = 0;
    [SerializeField] private float timer;
    
    [SerializeField] private float bossHP;
    [SerializeField] private float bossCurrentHP;

    //[HideInInspector] public bool phaseCompleted;

    //public AudioSource audioSource;
    //public AudioClip state2Music;
    //public AudioClip state3Music;

    //public PlayerController player1;
    //public CinemachineCamera vCam;
    [Serializable] public enum MODE { TIME, BOSS }
    public MODE mode;


    [HideInInspector] public bool levelFailed = false;
    [HideInInspector] public bool levelCompleted = false;

    public UnityEvent onLevelFailed;
    public UnityEvent onLevelCompleted;

    public Animator bossAnim;
    public AudioSource bossSoundFX;
    public AudioClip bossHurt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartLevel()
    {
        StartCoroutine(PhaseLoop());
    }

    public void RestartLevel()
    {
        restartCanvas.SetActive(true);
    }

    public void AttackBoss()
    {
        bossCurrentHP -= playerConfig.ATK;
        bossAnim.SetTrigger("Hurt");
        bossSoundFX.PlayOneShot(bossHurt);
    }

    private IEnumerator PhaseLoop()
    {
        if(mode == MODE.TIME)
        {
            while (currentPhase < levelPhaseConfigs.Count)
            {
                LevelPhaseConfig phase = levelPhaseConfigs[currentPhase];

                for (int i = 0; i < phase.poolConfigs.Count; i++)
                {
                    phase.poolConfigs[i].poolInstance = Instantiate(phase.poolConfigs[i].poolPrefab);
                    phase.poolConfigs[i].poolInstance.transform.SetParent(this.transform);
                    phase.poolConfigs[i].poolInstance.SetPoolInfo(phase.poolConfigs[i].poolInfo);
                    //poolConfig.poolInstance.spawnInfo = poolConfig.spawnInfos;
                    phase.poolConfigs[i].poolInstance.InitPool();
                }

                timer = 0f;

                while (timer < phase.duration)
                {
                    if (levelFailed)
                    {
                        //phaseCompleted = true;
                        yield return new WaitForSeconds(2);
                        
                        for (int i = 0; i < phase.poolConfigs.Count; i++)
                        {
                            phase.poolConfigs[i].poolInstance.canSpawn = false;
                        }
                        
                        onLevelFailed?.Invoke();
                        yield break;
                    }

                    timer += Time.deltaTime;
                    yield return null;
                }
                //phaseCompleted = true;

                for (int i = 0; i < phase.poolConfigs.Count; i++)
                {
                    phase.poolConfigs[i].poolInstance.canSpawn = false;
                }

                currentPhase++;
                //phaseCompleted = false;
                yield return new WaitForSeconds(3);

            }


            onLevelCompleted?.Invoke();
        }
        if(mode == MODE.BOSS)
        {
            bossCurrentHP = bossHP;
            float bossOldHP = bossCurrentHP;
            LevelPhaseConfig phase;
            while(currentPhase < levelPhaseConfigs.Count)
            {
                phase = levelPhaseConfigs[currentPhase];

                for (int i = 0; i < phase.poolConfigs.Count; i++)
                {
                    phase.poolConfigs[i].poolInstance = Instantiate(phase.poolConfigs[i].poolPrefab);
                    phase.poolConfigs[i].poolInstance.transform.SetParent(this.transform);
                    phase.poolConfigs[i].poolInstance.SetPoolInfo(phase.poolConfigs[i].poolInfo);
                    //poolConfig.poolInstance.spawnInfo = poolConfig.spawnInfos;
                    phase.poolConfigs[i].poolInstance.InitPool();
                }

                while(bossCurrentHP > bossHP * (levelPhaseConfigs.Count - currentPhase - 1) / levelPhaseConfigs.Count)
                {
                    
                    if (levelFailed)
                    {
                        //phaseCompleted = true;
                        yield return new WaitForSeconds(2);
                        for (int i = 0; i < phase.poolConfigs.Count; i++)
                        {
                            phase.poolConfigs[i].poolInstance.canSpawn = false;
                        }
                        onLevelFailed?.Invoke();
                        yield break;
                    }
                    yield return null;
                }

                

                for (int i = 0; i < phase.poolConfigs.Count; i++)
                {
                    phase.poolConfigs[i].poolInstance.canSpawn = false;
                }
                currentPhase++;
                yield return new WaitForSeconds(3);


            }
            bossAnim.SetTrigger("Died");
            onLevelCompleted?.Invoke();
        }
        
        

        //foreach(PoolConfig poolConfig in phase.poolConfigs)
        //{
        //    poolConfig.poolInstance.DestroyPool();
        //}
    }

    //private void Start()
    //{
    //    isEnd = false;
    //    //state = GameStates.START;
    //    //StartCoroutine(SwitchGameState());
    //    //audioSource = GetComponent<AudioSource>();
    //    foreach(var pool in levelPhaseConfig)

    //    levelPhase = 0;
    //    timer = 0f;
    //    spawnCompleted = false;
    //}

    //private void Update()
    //{
    //    //if (player1.isDead)
    //    //{
    //    //    state = GameStates.END;
    //    //}
    //    //if(state == GameStates.END)
    //    //{
    //    //    audioSource.Stop();
    //    //    StopCoroutine(SwitchGameState());
    //    //    StartCoroutine(SwitchEndState());
    //    //}
    //    //else if(state == GameStates.WIN)
    //    //{
    //    //    StartCoroutine(FocusToPlayer());
    //    //}
    //    if (levelPhase > levelPhaseConfig.Count)
    //    {
    //        return;
    //    }
    //    timer += Time.deltaTime;
    //    if(timer >= levelPhaseConfig[levelPhase].phaseDuration || spawnCompleted)
    //    {
    //        levelPhase++;
    //        timer = 0f;
    //        spawnCompleted = false;
    //    }
    //}

    //public void OnSpawnCompleted()
    //{
    //    spawnCompleted = true;
    //}

    //private IEnumerator SwitchGameState()
    //{
    //    while (!isEnd)
    //    {
    //        switch (state)
    //        {
    //            case GameStates.START:
    //                yield return null;
    //                break;
    //            case GameStates.STATE1:
    //                SquarePool.Instance.canSpawn = true;
    //                yield return new WaitForSeconds(5);
    //                SquarePool.Instance.canSpawn = false;
    //                yield return new WaitForSeconds(5);
    //                state = GameStates.STATE2;
    //                break;
    //            case GameStates.STATE2:
    //                audioSource.clip = state2Music;
    //                audioSource.Play();
    //                SquarePool.Instance.canSpawn = true;
    //                TrianglePool.Instance.canSpawn = true;
    //                yield return new WaitUntil(() => !audioSource.isPlaying);
    //                // µ»¥˝“Ù¿÷Ω· ¯
    //                //yield return blablabla
    //                SquarePool.Instance.canSpawn = false;
    //                TrianglePool.Instance.canSpawn = false;
    //                yield return new WaitForSeconds(5);
    //                state = GameStates.STATE3;
    //                break;
    //            case GameStates.STATE3:
    //                audioSource.clip = state3Music;
    //                audioSource.Play();
    //                SquarePool.Instance.canSpawn = true;
    //                TrianglePool.Instance.canSpawn = true;
    //                DiamondPool.Instance.canSpawn = true;
    //                yield return new WaitUntil(() => !audioSource.isPlaying);
    //                // µ»¥˝“Ù¿÷Ω· ¯
    //                //yield return blablabla
    //                SquarePool.Instance.canSpawn = false;
    //                TrianglePool.Instance.canSpawn = false;
    //                DiamondPool.Instance.canSpawn = false;
    //                yield return new WaitForSeconds(5);
    //                state = GameStates.WIN;
    //                break;
    //            case GameStates.WIN:
    //                SquarePool.Instance.canSpawn = false;
    //                TrianglePool.Instance.canSpawn = false;
    //                DiamondPool.Instance.canSpawn = false;
    //                isEnd = true;
    //                yield break;
    //        }
    //    }
    //}

    //private IEnumerator SwitchEndState()
    //{
    //    while (!isEnd)
    //    {
    //        SquarePool.Instance.canSpawn = false;
    //        TrianglePool.Instance.canSpawn = false;
    //        DiamondPool.Instance.canSpawn = false;
    //        isEnd = true;
    //        yield return new WaitForSeconds(2.5f);
    //        //SetEndBallStart();
    //        yield break;
    //    }
    //}

    //private IEnumerator FocusToPlayer()
    //{
    //    if (!player1.isDead)
    //    {
    //        vCam.Follow = player1.transform;
    //        vCam.Lens.OrthographicSize = 3.5f;
    //        yield return new WaitForSeconds(1.5f);
    //    }
    //    vCam.Follow = null;
    //    Vector3 start = vCam.transform.position;
    //    Vector3 end = new Vector3(0, 0, -10);
    //    float duration = 1.5f;
    //    float currentTime = 0f;
    //    while (currentTime < duration)
    //    {
    //        currentTime += Time.deltaTime;
    //        float t = currentTime / duration;
    //        vCam.Lens.OrthographicSize = Mathf.Lerp(3.5f, 8f, t);
    //        vCam.transform.position = Vector3.Lerp(start, end, t);
    //        yield return null;
    //    }

    //    //SetEndBallStart();
    //    vCam.transform.position = end;
    //    vCam.Lens.OrthographicSize = 8f;
        
    //}


    //public void SetEndBallStart()
    //{
    //    anim.SetTrigger("EndBallStart");
    //}

}
