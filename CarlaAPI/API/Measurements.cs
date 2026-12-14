using Python.Runtime;
using System.Collections;

namespace Carla.API;

public sealed class GnssMeasurement : SensorData
{
    public GnssMeasurement(PyObject pythonObject) : base(pythonObject) { }
    public GnssMeasurement() : base(Create("GnssMeasurement")) { }

    public double Altitude => GetProperty<double>("altitude");
    public double Latitude => GetProperty<double>("latitude");
    public double Longitude => GetProperty<double>("longitude");

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<GnssMeasurement: {Latitude}, {Longitude}, {Altitude}>";
}

public sealed class ImuMeasurement : SensorData
{
    public ImuMeasurement(PyObject pythonObject) : base(pythonObject) { }
    public ImuMeasurement() : base(Create("ImuMeasurement")) { }

    public Vector3D Accelerometer => GetProperty<Vector3D>("accelerometer")!;
    public double Compass => GetProperty<double>("compass");
    public Vector3D Gyroscope => GetProperty<Vector3D>("gyroscope")!;

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<ImuMeasurement: {Accelerometer}, {Compass}, {Gyroscope}>";
}

public sealed class LidarDetection : PythonObject
{
    public LidarDetection(PyObject pythonObject) : base(pythonObject) { }
    public LidarDetection() : base(Create("LidarDetection")) { }

    public Location Point => GetProperty<Location>("point")!;
    public double Intensity => GetProperty<double>("intensity");

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<LidarDetection: {Intensity}>";
}

public sealed class LidarMeasurement : SensorData, IReadOnlyList<LidarDetection>
{
    public LidarMeasurement(PyObject pythonObject) : base(pythonObject) { }
    public LidarMeasurement() : base(Create("LidarMeasurement")) { }

    public int Channels => GetProperty<int>("channels")!;
    public double HorizontalAngle => GetProperty<double>("horizontal_angle");
    public byte[] RawData => GetProperty<byte[]>("raw_data") ?? [];

    public void SaveToDisk(string path) =>
        Invoke("save_to_disk", path);
    public int GetPointCount(int channel) =>
        Invoke<int>("get_point_count", channel);

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<LidarMeasurement: {Channels} channels>";

    #region IReadOnlyList

    public int Count => PythonLength();

    public LidarDetection this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return new LidarDetection(PythonGetItem(index));
        }
    }

    public IEnumerator<LidarDetection> GetEnumerator() =>
        PythonToList(py => new LidarDetection(py)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}

public sealed class RadarDetection : PythonObject
{
    public RadarDetection(PyObject pythonObject) : base(pythonObject) { }
    public RadarDetection() : base(Create("RadarDetection")) { }

    public double Altitude => GetProperty<double>("altitude");
    public double Azimuth => GetProperty<double>("azimuth");
    public double Depth => GetProperty<double>("depth");
    public double Velocity => GetProperty<double>("velocity");

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<RadarDetection: {Depth}>";
}

public sealed class RadarMeasurement : SensorData, IReadOnlyList<RadarDetection>
{
    public RadarMeasurement(PyObject pythonObject) : base(pythonObject) { }
    public RadarMeasurement() : base(Create("RadarMeasurement")) { }

    public byte[] RawData => GetProperty<byte[]>("raw_data") ?? [];

    public int DetectionCount => Invoke<int>("get_detection_count");

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<RadarMeasurement: {DetectionCount} detections>";

    #region IReadOnlyList

    public int Count => PythonLength();

    public RadarDetection this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return new RadarDetection(PythonGetItem(index));
        }
    }

    public IEnumerator<RadarDetection> GetEnumerator() =>
        PythonToList(py => new RadarDetection(py)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}

public sealed class SemanticLidarDetection : PythonObject
{
    public SemanticLidarDetection(PyObject pythonObject) : base(pythonObject) { }
    public SemanticLidarDetection() : base(Create("SemanticLidarDetection")) { }

    public Location Point => GetProperty<Location>("point")!;
    public double CosIncAngle => GetProperty<double>("cos_inc_angle");
    public uint ObjectIdx => GetProperty<uint>("object_idx");
    public uint ObjectTag => GetProperty<uint>("object_tag");

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<SemanticLidarDetection: {ObjectIdx}>";
}

public sealed class SemanticLidarMeasurement : SensorData, IReadOnlyList<SemanticLidarDetection>
{
    public SemanticLidarMeasurement(PyObject pythonObject) : base(pythonObject) { }
    public SemanticLidarMeasurement() : base(Create("SemanticLidarMeasurement")) { }

    public int Channels => GetProperty<int>("channels");
    public double HorizontalAngle => GetProperty<double>("horizontal_angle");
    public byte[] RawData => GetProperty<byte[]>("raw_data") ?? [];

    public void SaveToDisk(string path) =>
        Invoke("save_to_disk", path);

    public int GetPointCount(int channel) =>
        Invoke<int>("get_point_count", channel);

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<SemanticLidarMeasurement: {Count} detections>";

    #region IReadOnlyList

    public int Count => PythonLength();

    public SemanticLidarDetection this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return new SemanticLidarDetection(PythonGetItem(index));
        }
    }

    public IEnumerator<SemanticLidarDetection> GetEnumerator() =>
        PythonToList(py => new SemanticLidarDetection(py)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}