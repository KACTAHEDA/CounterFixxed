using System;
using System.Collections;
using UnityEngine;

public class Counter : MonoBehaviour
{
    private float _delay = 0.5f;
    private bool _isCounting = false;
    private Coroutine _countCorotine;

    public event Action CountChanged;

    public int Count { get; private set; }


    private void Update()
    {
        ToggleCounter();
    }

    private void ToggleCounter()
    {
        var userActivity = Input.GetMouseButtonDown(0);

        if (userActivity)
        {
            if (_isCounting == false)
            {
                _countCorotine = StartCoroutine(Counting());
            }
            else
            {
                if (_countCorotine != null)
                    StopCoroutine(_countCorotine);
            }

            _isCounting = !_isCounting;
        }
    }

    private IEnumerator Counting()
    {
        var wait = new WaitForSeconds(_delay);

        while (true)
        {
            Count++;
            CountChanged?.Invoke();
            yield return wait;
        }
    }
}
