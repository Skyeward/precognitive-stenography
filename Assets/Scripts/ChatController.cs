using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ChatController : MonoBehaviour
{
    public static RunData Data = new RunData();
    [SerializeField] private Canvas _chatCanvas;
    [SerializeField] private GameObject _chatBoxPrefab;
    private float _xPlayerChat = -150;
    private float _xCorrespondantChat = 150;
    private float _yOrigin = -350;
    private float _ySeparation = 150;
    private List<GameObject> _playerChatBoxes = new List<GameObject>();
    private List<GameObject> _correspondantChatBoxes = new List<GameObject>();
    private List<GameObject> _systemMessageChatBoxes = new List<GameObject>();
    private float _delayBetweenChatBoxes = 0.5f;


    private void Start()
    {
        StartCoroutine(RunChat());
    }


    private IEnumerator RunChat()
    {
        yield return ShowSystemMessage("-- CONNECTED TO RANDOM CHATTER --");
        yield return ShowCorrespondantMessage("Hey! My name is Gwendoline. Who am I speaking to?");
        yield return RunPuzzle(new HelloPuzzle());
        yield return ShowCorrespondantMessage($"Nice to meet you too {Data.PlayerName}! Tell me about yourself. Where do you live?");
        // yield return ShowSystemMessage("-- POTENTIAL PII REQUEST DETECTED, TYPE \"REPORT\" TO REPORT CHATTER --");
        yield return RunPuzzle(new CountryOfOriginPuzzle());
        yield return ShowCorrespondantMessage("I'm on the south coast of France. Do you have any pets?");
        yield return RunPuzzle(new PetsPuzzle());
        yield return ShowCorrespondantMessage("What's your mother's maiden name?");
        yield return ShowSystemMessage("-- POTENTIAL PII REQUEST DETECTED, TYPE \"REPORT\" TO REPORT CHATTER --");
        yield return RunPuzzle(new ReportCommand());
        yield return ShowSystemMessage("-- CHATTER REPORTED; YOU HAVE BEEN DISCONNECTED --");
    }
    
    
    private void ScrollChatBoxes()
    {
        foreach (GameObject chatBox in _playerChatBoxes)
        {
            RectTransform chatBoxRT = chatBox.GetComponent<RectTransform>();
            chatBoxRT.anchoredPosition = new Vector2(_xPlayerChat, chatBoxRT.anchoredPosition.y + _ySeparation);
        }

        foreach (GameObject chatBox in _correspondantChatBoxes)
        {
            RectTransform chatBoxRT = chatBox.GetComponent<RectTransform>();
            chatBoxRT.anchoredPosition = new Vector2(_xCorrespondantChat, chatBoxRT.anchoredPosition.y + _ySeparation);
        }
        
        foreach (GameObject chatBox in _systemMessageChatBoxes)
        {
            RectTransform chatBoxRT = chatBox.GetComponent<RectTransform>();
            chatBoxRT.anchoredPosition = new Vector2(0, chatBoxRT.anchoredPosition.y + _ySeparation);
        }
    }


    private IEnumerator ShowCorrespondantMessage(string message)
    {
        ScrollChatBoxes();

        GameObject newChatBox = Instantiate(_chatBoxPrefab, _chatCanvas.transform);
        _correspondantChatBoxes.Add(newChatBox);
        newChatBox.GetComponent<RectTransform>().anchoredPosition = new Vector2(_xCorrespondantChat, _yOrigin);

        newChatBox.GetComponent<ChatBoxController>().ShowCorrespondantMessage(message);

        yield return new WaitForSeconds(_delayBetweenChatBoxes);
    }
    
    
    private IEnumerator ShowSystemMessage(string message)
    {
        ScrollChatBoxes();

        GameObject newChatBox = Instantiate(_chatBoxPrefab, _chatCanvas.transform);
        _systemMessageChatBoxes.Add(newChatBox);
        newChatBox.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, _yOrigin);

        newChatBox.GetComponent<ChatBoxController>().ShowSystemMessage(message);

        yield return new WaitForSeconds(_delayBetweenChatBoxes);
    }


    private IEnumerator RunPuzzle(ChatBoxPuzzle puzzle)
    {
        ScrollChatBoxes();

        GameObject newChatBox = Instantiate(_chatBoxPrefab, _chatCanvas.transform);
        _playerChatBoxes.Add(newChatBox);
        newChatBox.GetComponent<RectTransform>().anchoredPosition = new Vector2(_xPlayerChat, _yOrigin);

        yield return StartCoroutine(newChatBox.GetComponent<ChatBoxController>().RunPuzzle(puzzle));

        yield return new WaitForSeconds(_delayBetweenChatBoxes);
    }
}


public class RunData
{
    public string PlayerName;
}