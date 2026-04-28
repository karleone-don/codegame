using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Text.RegularExpressions;

public class CodeController : MonoBehaviour
{
    public TMP_InputField codeInputField;
    public Button runButton;
    public TextMeshProUGUI errorTextDisplay;
    public GameObject winPanel; 
    
    private PlayerController player;
    private bool hasError = false;
    private Dictionary<string, object> variables = new Dictionary<string, object>();

    void Start() 
    {
        runButton.onClick.AddListener(OnRunButtonClick);
        if (winPanel != null) winPanel.SetActive(false);
    }

    void OnRunButtonClick()
    {
        player = FindObjectOfType<PlayerController>();
        if (player == null) return;
        
        player.ResetToStart();
        hasError = false;
        variables.Clear();
        if (winPanel != null) winPanel.SetActive(false);

        InteractableItem[] items = FindObjectsOfType<InteractableItem>(true);
        foreach (var item in items)
        {
            item.isPicked = false;
            item.gameObject.SetActive(true); 
            item.ApplySettings(); 
        }

        if (errorTextDisplay != null) errorTextDisplay.text = "";
        
        StopAllCoroutines();
        StartCoroutine(ExecuteCodeRoutine(codeInputField.text));
    }

    IEnumerator ExecuteCodeRoutine(string code)
    {
        yield return new WaitForSeconds(0.5f);
        string[] lines = code.Split('\n');
        
        yield return StartCoroutine(ExecuteBlock(lines, 0, lines.Length, 0));

        if (!hasError)
        {
            CheckWinCondition();
        }
    }

    IEnumerator ExecuteBlock(string[] lines, int startLine, int endLine, int expectedIndent)
    {
        int currentLine = startLine;

        while (currentLine < endLine && !hasError)
        {
            string originalLine = lines[currentLine];
            string trimmed = CleanFromComments(originalLine); 
            
            if (string.IsNullOrWhiteSpace(trimmed)) { currentLine++; continue; }
            if (GetIndentLevel(originalLine) < expectedIndent) break;

            int displayLineNum = currentLine + 1;

            if (trimmed.StartsWith("while ") || trimmed.StartsWith("for ") || trimmed.StartsWith("if "))
            {
                if (!trimmed.EndsWith(":")) 
                {
                    ShowError(displayLineNum, "SyntaxError: expected ':'");
                    yield break;
                }

                List<string> bodyLines = GetBlockBody(lines, currentLine, out int nextIndex);
                int bodyStart = currentLine + 1;
                int bodyEnd = nextIndex;
                int nextIndent = expectedIndent + 4;

                if (bodyLines.Count == 0)
                {
                    ShowError(displayLineNum, "IndentationError: expected an indented block");
                    yield break;
                }

                if (trimmed.StartsWith("while "))
                {
                    // Передаем displayLineNum для отслеживания ошибок в условии
                    while (CheckCondition(trimmed, displayLineNum) && !hasError)
                    {
                        yield return StartCoroutine(ExecuteBlock(lines, bodyStart, bodyEnd, nextIndent));
                    }
                }
                else if (trimmed.StartsWith("for "))
                {
                    int count = ExtractNumber(trimmed, displayLineNum);
                    for (int i = 0; i < count && !hasError; i++)
                    {
                        yield return StartCoroutine(ExecuteBlock(lines, bodyStart, bodyEnd, nextIndent));
                    }
                }
                else if (trimmed.StartsWith("if "))
                {
                    if (CheckCondition(trimmed, displayLineNum))
                    {
                        yield return StartCoroutine(ExecuteBlock(lines, bodyStart, bodyEnd, nextIndent));
                    }
                }
                currentLine = nextIndex;
            }
            else
            {
                if (trimmed.Contains("=") && !IsControlStatement(trimmed))
                {
                    HandleAssignment(trimmed, displayLineNum);
                }
                else
                {
                    yield return StartCoroutine(ExecuteCommand(trimmed, displayLineNum));
                }
                currentLine++;
            }
        }
    }

    // НОВЫЙ МЕТОД: Проверяет условие и выводит ошибку, если оно пустое или неверное
    bool CheckCondition(string line, int lineNum)
    {
        string cond = line.Replace("if ", "").Replace("while ", "").Replace(":", "").Replace(" ", "");
        
        if (string.IsNullOrEmpty(cond) || cond == "not")
        {
            ShowError(lineNum, "SyntaxError: Missing condition (Пропущено условие)");
            return false;
        }

        if (cond == "wall()") return player.IsBlocked();
        if (cond == "notwall()") return !player.IsBlocked();
        if (cond == "item()") return player.IsItemUnderfoot();
        if (cond == "notitem()") return !player.IsItemUnderfoot();
        if (cond == "true") return true;
        if (cond == "false") return false;

        ShowError(lineNum, $"NameError: condition '{cond}' is not defined");
        return false;
    }

    void CheckWinCondition()
    {
        InteractableItem[] items = FindObjectsOfType<InteractableItem>(true);
        if (items.Length == 0) return;

        bool allPicked = true;
        foreach (var item in items)
        {
            if (!item.isPicked) { allPicked = false; break; }
        }

        if (allPicked)
        {
            if (errorTextDisplay != null) 
                errorTextDisplay.text = "<color=green>УРОВЕНЬ ПРОЙДЕН!</color>";
            if (winPanel != null) winPanel.SetActive(true);
        }
    }

    string CleanFromComments(string line) => line.Contains("#") ? line.Substring(0, line.IndexOf("#")).Trim() : line.Trim();

    bool IsControlStatement(string line) => line.StartsWith("while") || line.StartsWith("if") || line.StartsWith("for");

    IEnumerator ExecuteCommand(string command, int lineNum)
    {
        if (hasError) yield break;
        string cmd = command.ToLower().Replace(" ", "");
        
        if (cmd.StartsWith("print(")) HandlePrint(command, lineNum);
        else switch (cmd)
        {
            case "move()": if (!player.Move()) ShowError(lineNum, "RuntimeError: Robot hit a wall!"); break;
            case "turn_left()": player.TurnLeft(); break;
            case "turn_right()": player.TurnRight(); break;
            case "pick()": 
                if (player.Pick() == null) { ShowError(lineNum, "RuntimeError: Nothing to pick up!"); yield break; }
                break;
            default: ShowError(lineNum, $"NameError: name '{command}' is not defined"); break;
        }
        yield return new WaitForSeconds(0.4f);
    }

    void HandleAssignment(string line, int lineNum)
    {
        string[] parts = line.Split('=');
        string varName = parts[0].Trim();
        string valRaw = parts[1].Trim().ToLower();
        
        if (valRaw == "pick()") {
            string res = player.Pick();
            if (res == null) ShowError(lineNum, "RuntimeError: Nothing to pick up!");
            else variables[varName] = res;
        }
        else if (int.TryParse(valRaw, out int i)) variables[varName] = i;
        else variables[varName] = valRaw.Replace("\"", "");
    }

    int ExtractNumber(string text, int lineNum)
    {
        Match m = Regex.Match(text, @"range\((.*)\)");
        if (m.Success)
        {
            string val = m.Groups[1].Value.Trim();
            if (int.TryParse(val, out int res)) return res;
            if (variables.ContainsKey(val) && variables[val] is int) return (int)variables[val];
        }
        ShowError(lineNum, "ValueError: invalid range");
        return 0;
    }

    int GetIndentLevel(string line)
    {
        int count = 0;
        foreach (char c in line) { if (c == ' ') count++; else if (c == '\t') count += 4; else break; }
        return count;
    }

    List<string> GetBlockBody(string[] lines, int parentIndex, out int nextIndex)
    {
        List<string> body = new List<string>();
        int parentIndent = GetIndentLevel(lines[parentIndex]);
        int i = parentIndex + 1;
        while (i < lines.Length)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) { i++; continue; }
            if (GetIndentLevel(lines[i]) > parentIndent) { body.Add(lines[i]); i++; }
            else break;
        }
        nextIndex = i;
        return body;
    }

    void HandlePrint(string line, int lineNum)
    {
        string content = line.Substring(line.IndexOf('(') + 1, line.LastIndexOf(')') - line.IndexOf('(') - 1).Trim();
        string res = variables.ContainsKey(content) ? variables[content].ToString() : content.Replace("\"", "");
        if (errorTextDisplay != null) errorTextDisplay.text = res;
    }

    void ShowError(int line, string msg) { hasError = true; if (errorTextDisplay != null) errorTextDisplay.text = $"<color=red>Line {line}: {msg}</color>"; }
}