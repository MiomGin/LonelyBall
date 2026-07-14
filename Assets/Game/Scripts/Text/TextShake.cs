using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class TextEffect : MonoBehaviour
{
    public TMP_Text TMP;
    Mesh mesh;
    Vector3[] vertices;

    [Header("Shaking")]
    [Range(0f, 3f)] public float shakeSpeedX = 0.5f;
    [Range(0f, 3f)] public float shakeSpeedY = 0.5f;
    [Range(0f, 1f)] public float shakeAmountX = 0.5f;
    [Range(0f, 1f)] public float shakeAmountY = 0.5f;

    [Header("Typing")]
    public bool enableTyping = false;
    [Range(0f,0.5f)] public float eachTypingTime = 0.05f;
    private bool isTyping = false;
    private float typeTimer = 0f;
    private int typedCharCount = 0;

    [Header("TextQueue")]
    public List<TextEntry> textList = new List<TextEntry>();
    private Queue<TextEntry> textQueue;
    public bool useTextQueue;
    public TextEntry currentEntry = null;
    public UnityEvent onTextCompleted;

    // Start is called before the first frame update
    void Start()
    {
        if (useTextQueue)
        {
            textQueue = new Queue<TextEntry>(textList);
        }
        else
        {
            TMP.ForceMeshUpdate();
            typedCharCount = 0;
            isTyping = true;
            typeTimer = 0f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!isTyping)
        {
            currentEntry?.condition?.Tick();
        }

        TMP.ForceMeshUpdate();
        mesh = TMP.mesh;
        vertices = mesh.vertices;

        UpdateType();
        UpdateShake();

        mesh.vertices = vertices;
        TMP.canvasRenderer.SetMesh(mesh);
    }

    void UpdateType()
    {
        if (enableTyping)
        {
            typeTimer += Time.deltaTime;
            if(typeTimer >= eachTypingTime)
            {
                typeTimer = 0f;
                typedCharCount++;
                if (typedCharCount >= TMP.textInfo.characterCount)
                {
                    typedCharCount = TMP.textInfo.characterCount;
                    isTyping = false;
                }
                TMP.maxVisibleCharacters = typedCharCount;
            }
            
        }
        else
        {
            typedCharCount = TMP.textInfo.characterCount;
            isTyping = false;          
            TMP.maxVisibleCharacters = typedCharCount;
        }

    }

    void UpdateShake()
    {
        int charCount = TMP.textInfo.characterCount;

        for (int i = 0; i < charCount; i++)
        {
            TMP_CharacterInfo c = TMP.textInfo.characterInfo[i];
            
            if (!c.isVisible) continue;
            
            int index = c.vertexIndex;

            if (i < typedCharCount)
            {
                Vector3 offset = Shake(Time.time + i);
                vertices[index] += offset;
                vertices[index + 1] += offset;
                vertices[index + 2] += offset;
                vertices[index + 3] += offset;
            }
            else
            {
                vertices[index] = Vector3.zero;
                vertices[index + 1] = Vector3.zero;
                vertices[index + 2] = Vector3.zero;
                vertices[index + 3] = Vector3.zero;
            }
            
        }

    }

    Vector2 Shake(float time)
    {
        return new Vector2(Mathf.Sin(time * shakeSpeedX) * shakeAmountX, Mathf.Cos(time * shakeSpeedY) * shakeAmountY);
        
    }

    // 通过Event调用
    public void ShowNextSentence()
    {
        if (!useTextQueue)
        {
            // 非队列模式：保持 TMP.text 原样，按设置决定是否逐字打字
            TMP.ForceMeshUpdate();
            TMP.maxVisibleCharacters = 0;

            typedCharCount = 0;
            isTyping = true;
            typeTimer = 0f;
            return;
        }

        if (textQueue.Count > 0)
        {
            // 队列模式：切换下一句
            currentEntry = textQueue.Dequeue();
            
            TMP.text = currentEntry.text;
            TMP.ForceMeshUpdate();
            TMP.maxVisibleCharacters = 0;

            typedCharCount = 0;
            isTyping = true;
            typeTimer = 0f;

            

            currentEntry.condition.Initialize(ShowNextSentence);
        }
        else
        {
            // 队列为空，清空文本
            onTextCompleted?.Invoke();
            typedCharCount = TMP.textInfo.characterCount;
            isTyping = false;
            currentEntry = null;
        }
    }


}
