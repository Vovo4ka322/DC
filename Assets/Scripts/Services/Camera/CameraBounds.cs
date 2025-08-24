using UnityEngine;

public class CameraBounds
{
    const int LeftSide = 0;
    const int RightSide = 1;
    const int DownSide = 2;
    
    private float _radius = 5f;
    private readonly Camera _camera;

    public CameraBounds(Camera camera)
    {
        _camera = camera;
    }
    
    public Vector3 GetRandomPointOutside(float margin, float groundY = 0f)
    {
        Rect rect = GetWorldRect();
        rect.xMin -= margin; rect.xMax += margin;
        rect.yMin -= margin; rect.yMax += margin;
        
        int maxValue = 4;
        int side = Random.Range(0, maxValue);
        
        Vector2 point2D;
        
        switch (side)
        {
            case LeftSide:
                point2D = new Vector2(rect.xMin, Random.Range(rect.yMin, rect.yMax));
                break;
            case RightSide:
                point2D = new Vector2(rect.xMax, Random.Range(rect.yMin, rect.yMax));
                break;
            case DownSide:
                point2D = new Vector2(Random.Range(rect.xMin, rect.xMax), rect.yMin);
                break;
            default: 
                point2D = new Vector2(Random.Range(rect.xMin, rect.xMax), rect.yMax);
                break;
        }
        
        return new Vector3(point2D.x, groundY, point2D.y);
    }

    private Rect GetWorldRect()
    {
        float height = _radius * _camera.orthographicSize;
        float width  = height * _camera.aspect;
        float value = 2f;
        Vector2 center2D = new Vector2(_camera.transform.position.x, _camera.transform.position.z);
        return new Rect(center2D - new Vector2(width / value, height / value),
            new Vector2(width, height));
    }
}