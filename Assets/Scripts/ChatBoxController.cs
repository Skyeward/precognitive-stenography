using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class ChatBoxController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _chatBoxTMP;
    private static List<char> _recognisedWordBreaks = new List<char>()
    {
        ' ',
        '.',
        ',',
        '-',
        ';',
        ':',
        '!',
        '?',
    };


    public IEnumerator RunPuzzle(ChatBoxPuzzle puzzle)
    {
        _chatBoxTMP.SetText(puzzle.GetChatTextFromCurrentInput());

        while (!puzzle.IsPuzzleComplete())
        {
            while (Input.inputString.Length == 0)
            {
                yield return null;
            }

            char inputChar = Input.inputString[0];

            if (char.IsLetterOrDigit(inputChar))
            {
                puzzle.SubmitNewInput(inputChar.ToString());
            }
            else if (_recognisedWordBreaks.Contains(inputChar))
            {
                puzzle.SubmitWordBreak(true);
            }

            _chatBoxTMP.SetText(puzzle.GetChatTextFromCurrentInput());

            yield return null;
        }
    }


    public void ShowCorrespondantMessage(string message)
    {
        _chatBoxTMP.alignment = TextAlignmentOptions.BaselineRight;
        _chatBoxTMP.color = Color.white;
        _chatBoxTMP.SetText(message);
    }


    public void ShowSystemMessage(string message)
    {
        _chatBoxTMP.alignment = TextAlignmentOptions.Baseline;
        _chatBoxTMP.color = Color.gray;
        _chatBoxTMP.SetText(message);
    } 
}