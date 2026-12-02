using System.Collections.Generic;
using System.Linq;

public class SmoothTool
{
    private Queue<float> _buffer = null;
    private int _bufferSize = 0;

    public SmoothTool(int bufferSize)
    {
        _bufferSize = bufferSize;
        _buffer = new Queue<float>();
    }

    public float SmoothValue(float newValue)
    {
        _buffer.Enqueue(newValue);
        if (_buffer.Count > _bufferSize)
            _buffer.Dequeue();
        return _buffer.Average();
    }
}
