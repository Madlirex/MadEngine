using MadEngine.Core.SceneManagement;
using OpenTK.Mathematics;

namespace MadEngine.Core;

public class Camera : Component
{
    public static Camera MainCamera
    {
        get => SceneManager.ActiveScene.MainCamera;
        set => SceneManager.ActiveScene.MainCamera = value;
    }
    private bool _isMainCamera;
    
    [DoNotSave] [ShowInInspector] public bool IsMainCamera
    {
        get => _isMainCamera;
        set
        {
            if (value)
            {
                if (SceneManager.ActiveScene.GetMainCamera() is { } cam && cam != this)
                    cam.IsMainCamera = false;
                
                MainCamera = this;
                _isMainCamera = true;
            }
            else
            {
                if (SceneManager.ActiveScene.GetMainCamera() == this)
                    SceneManager.ActiveScene.ClearMainCamera();
                
                _isMainCamera = false;
            }
        }
    }
    
    public bool IsMainCameraInstance
    {
        get =>  SceneManager.ActiveScene.GetMainCamera() == this;
        set 
        {
            if (value) 
                IsMainCamera = true;
        }
    }

    public float Width;
    public float Height;

    public float DepthNear = 0.01f;
    public float DepthFar = 1000f;
    
    public Vector3 Front = -Vector3.UnitZ;
    public Vector3 Up = Vector3.UnitY;
    public Vector3 Right = Vector3.UnitX;

    protected override void OnDestroy()
    {
        if(MainCamera == this)
            MainCamera = null;
        base.OnDestroy();
    }

    public float Yaw
    {
        get => MathHelper.RadiansToDegrees(_yaw);
        set
        {
            _yaw =  MathHelper.DegreesToRadians(value);
            UpdateVectors();
        }
    }

    public float Pitch 
    { 
        get => MathHelper.RadiansToDegrees(_pitch);
        set
        {
            _pitch = MathHelper.DegreesToRadians(MathHelper.Clamp(value, -89f, 89f));
            UpdateVectors();
        }
    }

    public float Fov
    {
        get => MathHelper.RadiansToDegrees(_fov);
        set => _fov = MathHelper.DegreesToRadians(MathHelper.Clamp(value, 1f, 90f));
    }

    private float _yaw = -MathHelper.PiOver2;
    private float _pitch;
    private float _fov = MathHelper.PiOver2;
    
    public float Speed = 1f;

    public Matrix4 GetViewMatrix()
    {
        Vector3 worldPos = GameObject.Transform.GetWorldPosition();
        return Matrix4.LookAt(worldPos, worldPos + Front, Up);
    }

    public Matrix4 GetPerspectiveMatrix()
    {
        return Matrix4.CreatePerspectiveFieldOfView(_fov, Width / Height, DepthNear, DepthFar);
    }

    public void UpdateVectors()
    {
        Front.X = MathF.Cos(_pitch) * MathF.Cos(_yaw);
        Front.Y = MathF.Sin(_pitch);
        Front.Z = MathF.Cos(_pitch) * MathF.Sin(_yaw);

        Front = Vector3.Normalize(Front);
        
        Right = Vector3.Normalize(Vector3.Cross(Front, Vector3.UnitY));
        Up = Vector3.Normalize(Vector3.Cross(Right, Front));
    }
}