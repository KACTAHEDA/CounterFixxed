
using UnityEngine;
using TMPro;

public class CountView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _counterText;
    [SerializeField] private Counter _counter;

    private void Start()
    {
        CounterTextChanging();
    }
    private void OnEnable()
    {
        if (_counter != null)
            _counter.CountChanged += CounterTextChanging;
    }

    private void OnDisable()
    {
        if(_counter != null)
        _counter.CountChanged -= CounterTextChanging;
    }

    private void CounterTextChanging()
    {
        _counterText.text = _counter.Count.ToString();
    }
}
