using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public enum ChatCharacterValidity
{
    Auto,
    Correct,
    Incorrect
}


public class ChatBoxPuzzle
{
    public static Dictionary<ChatCharacterValidity, string> ValidityColorTags = new Dictionary<ChatCharacterValidity, string>()
    {
        {ChatCharacterValidity.Auto, "#555555"},
        {ChatCharacterValidity.Correct, "#5DC362FF"},
        {ChatCharacterValidity.Incorrect, "#CE5454FF"},
    };
    public List<(string chatCharacter, ChatCharacterValidity validity)> _inputs = new List<(string, ChatCharacterValidity)>();
    public string Answer;


    public void SetAnswer(string answer)
    {
        Answer = answer;
    }


    public virtual void UpdateAnswer(string newInput){}
    
    
    public void SubmitNewInput(string newInput)
    {
        UpdateAnswer(newInput);
        char answerChar = Answer[_inputs.Count];

        if (!char.IsLetterOrDigit(answerChar))
        {
            SubmitWordBreak(false);

            return;
        }

        bool isValid = newInput.ToLower() == answerChar.ToString().ToLower();
        _inputs.Add((answerChar.ToString(), isValid ? ChatCharacterValidity.Correct : ChatCharacterValidity.Incorrect));
    }


    public void SubmitWordBreak(bool isUpdatingAnswer)
    {
        if (!char.IsLetterOrDigit(_inputs[_inputs.Count - 1].chatCharacter[0]))
        {
            return;
        }
        
        if (isUpdatingAnswer)
        {
            UpdateAnswer(null);
        }
        
        char answerChar = Answer[_inputs.Count];

        if (char.IsLetterOrDigit(answerChar))
        {
            return;
        }

        _inputs.Add((answerChar.ToString(), ChatCharacterValidity.Auto));

        while (true)
        {
            if (_inputs.Count >= Answer.Length)
            {
                break;
            }

            answerChar = Answer[_inputs.Count];

            if (char.IsLetterOrDigit(answerChar))
            {
                break;
            }

            _inputs.Add((answerChar.ToString(), ChatCharacterValidity.Auto));
        }
    }
    
    
    public virtual bool IsPuzzleComplete()
    {
        return _inputs.Count >= Answer.Length;
    }
    
    
    public string GetChatTextFromCurrentInput()
    {
        ChatCharacterValidity currentValidity = ChatCharacterValidity.Auto;
        string chatText = $"<color={ValidityColorTags[currentValidity]}>>>> ";
        
        foreach ((string chatCharacter, ChatCharacterValidity validity) in _inputs)
        {
            if (validity != currentValidity)
            {
                currentValidity = validity;
                chatText += $"</color><color={ValidityColorTags[validity]}>";
            }

            chatText += chatCharacter;
        }

        return $"{chatText}</color>";
    }
}


public class HelloPuzzle : ChatBoxPuzzle
{
    private bool _isNameInputComplete;
    private string _playerName = "";


    public HelloPuzzle()
    {
        SetAnswer("Hello Gwendoline, my name is ");
    }


    public override void UpdateAnswer(string newInput)
    {
        if (_inputs.Count == Answer.Length && !_isNameInputComplete)
        {
            if (newInput == null)
            {
                Answer += ". Nice to meet you!";
                _isNameInputComplete = true;
            }
            else
            {
                string casedInput = _playerName == "" ? newInput.ToUpper() : newInput.ToLower();
                Answer += casedInput;
                _playerName += casedInput;
                ChatController.Data.PlayerName = _playerName;
            }
        }
    }


    public override bool IsPuzzleComplete()
    {
        return _isNameInputComplete && _inputs.Count >= Answer.Length;
    }
}


public class CountryOfOriginPuzzle : ChatBoxPuzzle
{
    private bool _isNameInputComplete;
    private string _playerName = "";


    public CountryOfOriginPuzzle()
    {
        SetAnswer("I live in Beijing, the capital city of China. How about you?");
    }
}


public class PetsPuzzle : ChatBoxPuzzle
{
    private bool _isNameInputComplete;
    private string _playerName = "";


    public PetsPuzzle()
    {
        SetAnswer("I have a goldfish called Nemo and a hamster called Squeaky.");
    }
}


public class ReportCommand : ChatBoxPuzzle
{
    private bool _isNameInputComplete;
    private string _playerName = "";


    public ReportCommand()
    {
        SetAnswer("REPORT");
    }
}