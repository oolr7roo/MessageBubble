using UnityEngine;
using cherrydev;
public class Loop : MonoBehaviour
{
    [SerializeField] private DialogBehaviour _dialogBehaviour;
    [SerializeField] private DialogNodeGraph _dialogGraph;
    [SerializeField] private ModifyVariableNode _modifyVariableNode;
    private void Start()
    {
        _dialogBehaviour.BindExternalFunction("Fail1", Failed);
        _dialogBehaviour.BindExternalFunction("Fail2", Failed);
        _dialogBehaviour.BindExternalFunction("Fail3", Failed);
        _dialogBehaviour.BindExternalFunction("Fail4", Failed);
        _dialogBehaviour.BindExternalFunction("Success", Success);
        _dialogBehaviour.BindExternalFunction("Retry", Retry);
        _dialogBehaviour.StartDialog(_dialogGraph);
        _dialogBehaviour.SentenceEnded += OnSentenceEnded;
    }
    private void OnSentenceEnded()
    {
        Debug.Log("Game End");
    }
    private void Success()
    {
        Debug.Log("Clear works!");
    }
    private void Failed()
    {
        Debug.Log("Failed works!");
        _dialogBehaviour.SetCurrentNodeAndHandleDialogGraph(_modifyVariableNode.ChildNode);
    }
    private void Retry()
    {
        Debug.Log("Retry works!");
        _dialogBehaviour.SetCurrentNodeAndHandleDialogGraph(_modifyVariableNode.ParentNode);
    }
}
