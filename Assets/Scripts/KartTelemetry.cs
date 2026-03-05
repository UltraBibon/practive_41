using UnityEngine;
using System.Text;

public class KartTelemetry : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private KartController _kartController;
    [SerializeField] private CarSuspension _carSuspension;
    [SerializeField] private KartEngine _kartEngine;
    [SerializeField] private KartAero _kartAero;
    [SerializeField] private Rigidbody _rb;

    [Header("Display Settings")]
    [SerializeField] private bool _showOnScreen = true;
    [SerializeField] private Vector2 _screenPosition = new Vector2(10, 10);
    [SerializeField] private float _fontSize = 14f;
    [SerializeField] private Color _textColor = Color.white;
    [SerializeField] private bool _showBackground = true;

    [Header("Aero Settings (for calculation)")]
    [SerializeField] private float _airDensity = 1.225f;
    [SerializeField] private float _dragCoefficient = 0.9f;
    [SerializeField] private float _frontalArea = 0.6f;
    [SerializeField] private float _wingArea = 0.4f;
    [SerializeField] private float _liftCoefficientSlope = 0.05f;
    [SerializeField] private float _wingAngleDeg = 10f;

    public TelemetryData data = new TelemetryData();
    private StringBuilder _displayBuilder = new StringBuilder();

    private void Awake()
    {
        if (_rb == null) _rb = GetComponent<Rigidbody>();
        if (_kartController == null) _kartController = GetComponent<KartController>();
        if (_carSuspension == null) _carSuspension = GetComponent<CarSuspension>();
        if (_kartEngine == null) _kartEngine = GetComponent<KartEngine>();
        if (_kartAero == null) _kartAero = GetComponent<KartAero>();
    }

    private void FixedUpdate()
    {
        CollectData();
    }

    private void CollectData()
    {
        if (_rb != null)
        {
            data.velocityMS = _rb.linearVelocity.magnitude;
            data.velocityKMH = data.velocityMS * 3.6f;
        }

        if (_kartEngine != null)
        {
            data.engineRpm = _kartEngine.CurrentRpm;
            data.engineTorque = _kartEngine.CurrentTorque;
        }

        CalculateAeroForces();
        if (_carSuspension != null)
        {
            data.flSpringForce = _carSuspension.flSpringForce;
            data.flDamperForce = _carSuspension.flDamperForce;
            data.flTotalForce = data.flSpringForce + data.flDamperForce;
            data.flDistance = _carSuspension.flDistance;
            data.flCompression = _carSuspension.flCompression;

            data.frSpringForce = _carSuspension.frSpringForce;
            data.frDamperForce = _carSuspension.frDamperForce;
            data.frTotalForce = data.frSpringForce + data.frDamperForce;
            data.frDistance = _carSuspension.frDistance;
            data.frCompression = _carSuspension.frCompression;

            data.rlSpringForce = _carSuspension.rlSpringForce;
            data.rlDamperForce = _carSuspension.rlDamperForce;
            data.rlTotalForce = data.rlSpringForce + data.rlDamperForce;
            data.rlDistance = _carSuspension.rlDistance;
            data.rlCompression = _carSuspension.rlCompression;

            data.rrSpringForce = _carSuspension.rrSpringForce;
            data.rrDamperForce = _carSuspension.rrDamperForce;
            data.rrTotalForce = data.rrSpringForce + data.rrDamperForce;
            data.rrDistance = _carSuspension.rrDistance;
            data.rrCompression = _carSuspension.rrCompression;
        }

        if (transform != null)
        {
            data.comHeight = transform.position.y;
        }

        if (_kartController != null)
        {
            data.acceleration = _kartController._acceleration;
            data.frontLeftNormalForce = _kartController._frontLeftNormalForce;
            data.frontRightNormalForce = _kartController._frontRightNormalForce;
            data.rearLeftNormalForce = _kartController._rearLeftNormalForce;
            data.rearRightNormalForce = _kartController._rearRightNormalForce;
            data.isHandbrakePressed = _kartController._isHandbrakePressed;
        }
    }

    private void CalculateAeroForces()
    {
        if (_rb == null)
        {
            data.dragForce = 0f;
            data.downforce = 0f;
            return;
        }

        float speed = _rb.linearVelocity.magnitude;

        if (speed < 0.01f)
        {
            data.dragForce = 0f;
        }
        else
        {
            data.dragForce = 0.5f * _airDensity * _dragCoefficient * _frontalArea * speed * speed;
        }

        if (speed < 0.01f)
        {
            data.downforce = 0f;
        }
        else
        {
            float alphaRad = _wingAngleDeg * Mathf.Deg2Rad;
            float Cl = _liftCoefficientSlope * alphaRad;
            data.downforce = 0.5f * _airDensity * Cl * _wingArea * speed * speed;
        }
    }

    private void OnGUI()
    {
        if (!_showOnScreen) return;

        GUIStyle style = new GUIStyle();
        style.fontSize = (int)_fontSize;
        style.normal.textColor = _textColor;
        style.fontStyle = FontStyle.Bold;

        if (_showBackground)
        {
            GUI.Box(new Rect(_screenPosition.x - 5, _screenPosition.y - 5, 420, 540), "");
        }

        Rect rect = new Rect(_screenPosition.x, _screenPosition.y, 410, 530);
        GUI.Label(rect, GetTelemetryString(), style);
    }

    private string GetTelemetryString()
    {
        _displayBuilder.Clear();

        _displayBuilder.AppendLine("KART TELEMETRY");
        _displayBuilder.AppendLine();

        _displayBuilder.AppendLine($"ÑÊÎÐÎÑÒÜ");
        _displayBuilder.AppendLine($"    {data.velocityMS:F2} m/s  |  {data.velocityKMH:F1} km/h");
        _displayBuilder.AppendLine();

        _displayBuilder.AppendLine($"ÄÂÈÃÀÒÅËÜ");
        _displayBuilder.AppendLine($"    RPM: {data.engineRpm:F0}  |  Torque: {data.engineTorque:F1} N·m");
        _displayBuilder.AppendLine();

        _displayBuilder.AppendLine($"ÀÝÐÎÄÈÍÀÌÈÊÀ");
        _displayBuilder.AppendLine($"    Drag: {data.dragForce:F1} N  |  Downforce: {data.downforce:F1} N");
        _displayBuilder.AppendLine();

        _displayBuilder.AppendLine($"ÏÎÄÂÅÑÊÀ (Total | Spring | Damper | Dist | Comp)");
        _displayBuilder.AppendLine($"    FL: {data.flTotalForce:F0} N ({data.flSpringForce:F0}|{data.flDamperForce:F0}) | {data.flDistance:F3}m | {data.flCompression:F3}m");
        _displayBuilder.AppendLine($"    FR: {data.frTotalForce:F0} N ({data.frSpringForce:F0}|{data.frDamperForce:F0}) | {data.frDistance:F3}m | {data.frCompression:F3}m");
        _displayBuilder.AppendLine($"    RL: {data.rlTotalForce:F0} N ({data.rlSpringForce:F0}|{data.rlDamperForce:F0}) | {data.rlDistance:F3}m | {data.rlCompression:F3}m");
        _displayBuilder.AppendLine($"    RR: {data.rrTotalForce:F0} N ({data.rrSpringForce:F0}|{data.rrDamperForce:F0}) | {data.rrDistance:F3}m | {data.rrCompression:F3}m");
        _displayBuilder.AppendLine();

        _displayBuilder.AppendLine($"ÖÅÍÒÐ ÌÀÑÑ");
        _displayBuilder.AppendLine($"    Height: {data.comHeight:F3} m");
        _displayBuilder.AppendLine();

        _displayBuilder.AppendLine($"ÍÀÃÐÓÇÊÀ ÍÀ ÊÎË¨ÑÀ");
        _displayBuilder.AppendLine($"    FL: {data.frontLeftNormalForce:F0} N  |  FR: {data.frontRightNormalForce:F0} N");
        _displayBuilder.AppendLine($"    RL: {data.rearLeftNormalForce:F0} N  |  RR: {data.rearRightNormalForce:F0} N");
        _displayBuilder.AppendLine();
        _displayBuilder.AppendLine($"ACCEL{data.acceleration:F2} m/s  |  Handbrake: {(data.isHandbrakePressed ? "ON" : "OFF")}");

        return _displayBuilder.ToString();
    }
    public void PrintTelemetry()
    {
        Debug.Log(GetTelemetryString());
    }
}

[System.Serializable]
public class TelemetryData
{
    public float velocityMS;
    public float velocityKMH;

    public float engineRpm;
    public float engineTorque;

    public float dragForce;
    public float downforce;

    public float flSpringForce, flDamperForce, flTotalForce;
    public float flDistance, flCompression;

    public float frSpringForce, frDamperForce, frTotalForce;
    public float frDistance, frCompression;

    public float rlSpringForce, rlDamperForce, rlTotalForce;
    public float rlDistance, rlCompression;

    public float rrSpringForce, rrDamperForce, rrTotalForce;
    public float rrDistance, rrCompression;
    public float comHeight;

    public float acceleration;
    public float frontLeftNormalForce, frontRightNormalForce;
    public float rearLeftNormalForce, rearRightNormalForce;
    public bool isHandbrakePressed;
}