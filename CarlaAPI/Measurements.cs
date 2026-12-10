using Python.Runtime;
using System.Collections;

namespace CarlaAPI;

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

    public int Count
    {
        get
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            return managed is IEnumerable enumerable ? enumerable.Cast<object?>().Count() : 0;
        }
    }

    public LidarDetection this[int index]
    {
        get
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            if (managed is not IEnumerable enumerable)
            {
                throw new InvalidOperationException("The list cannot be indexed.");
            }

            var list = enumerable.Cast<object?>().ToList();
            if (index < 0 || index >= list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            var item = list[index] ?? throw new ArgumentOutOfRangeException(nameof(index));
            if (item is LidarDetection ld)
            {
                return ld;
            }

            if (item is PyObject pyObject)
            {
                return new LidarDetection(pyObject);
            }

            return new LidarDetection(PyObject.FromManagedObject(item));
        }

        set
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            if (managed is not IEnumerable enumerable)
            {
                throw new InvalidOperationException("The list cannot be indexed.");
            }

            var list = enumerable.Cast<object?>().ToList();
            if (index < 0 || index >= list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            list[index] = value;
        }
    }

    public IEnumerator<LidarDetection> GetEnumerator()
    {
        var managed = PythonUtils.ToManaged(PythonObj);
        if (managed is not IEnumerable enumerable)
        {
            yield break;
        }

        foreach (var item in enumerable)
        {
            if (item is LidarDetection ld)
            {
                yield return ld;
                continue;
            }

            if (item is PyObject pyObject)
            {
                yield return new LidarDetection(pyObject);
                continue;
            }

            if (item is not null)
            {
                yield return new LidarDetection(PyObject.FromManagedObject(item));
            }
        }
    }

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

    public int Count
    {
        get
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            return managed is IEnumerable enumerable ? enumerable.Cast<object?>().Count() : 0;
        }
    }

    public RadarDetection this[int index]
    {
        get
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            if (managed is not IEnumerable enumerable)
            {
                throw new InvalidOperationException("The list cannot be indexed.");
            }

            var list = enumerable.Cast<object?>().ToList();
            if (index < 0 || index >= list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            var item = list[index] ?? throw new ArgumentOutOfRangeException(nameof(index));
            if (item is RadarDetection rd)
            {
                return rd;
            }

            if (item is PyObject pyObject)
            {
                return new RadarDetection(pyObject);
            }

            return new RadarDetection(PyObject.FromManagedObject(item));
        }

        set
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            if (managed is not IEnumerable enumerable)
            {
                throw new InvalidOperationException("The list cannot be indexed.");
            }

            var list = enumerable.Cast<object?>().ToList();
            if (index < 0 || index >= list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            list[index] = value;
        }
    }

    public IEnumerator<RadarDetection> GetEnumerator()
    {
        var managed = PythonUtils.ToManaged(PythonObj);
        if (managed is not IEnumerable enumerable)
        {
            yield break;
        }

        foreach (var item in enumerable)
        {
            if (item is RadarDetection rd)
            {
                yield return rd;
                continue;
            }

            if (item is PyObject pyObject)
            {
                yield return new RadarDetection(pyObject);
                continue;
            }

            if (item is not null)
            {
                yield return new RadarDetection(PyObject.FromManagedObject(item));
            }
        }
    }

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

    public int Count
    {
        get
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            return managed is IEnumerable enumerable ? enumerable.Cast<object?>().Count() : 0;
        }
    }

    public SemanticLidarDetection this[int index]
    {
        get
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            if (managed is not IEnumerable enumerable)
            {
                throw new InvalidOperationException("The list cannot be indexed.");
            }

            var list = enumerable.Cast<object?>().ToList();
            if (index < 0 || index >= list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            var item = list[index] ?? throw new ArgumentOutOfRangeException(nameof(index));
            if (item is SemanticLidarDetection sld)
            {
                return sld;
            }

            if (item is PyObject pyObject)
            {
                return new SemanticLidarDetection(pyObject);
            }

            return new SemanticLidarDetection(PyObject.FromManagedObject(item));
        }

        set
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            if (managed is not IEnumerable enumerable)
            {
                throw new InvalidOperationException("The list cannot be indexed.");
            }

            var list = enumerable.Cast<object?>().ToList();
            if (index < 0 || index >= list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            list[index] = value;
        }
    }

    public IEnumerator<SemanticLidarDetection> GetEnumerator()
    {
        var managed = PythonUtils.ToManaged(PythonObj);
        if (managed is not IEnumerable enumerable)
        {
            yield break;
        }

        foreach (var item in enumerable)
        {
            if (item is SemanticLidarDetection sld)
            {
                yield return sld;
                continue;
            }

            if (item is PyObject pyObject)
            {
                yield return new SemanticLidarDetection(pyObject);
                continue;
            }

            if (item is not null)
            {
                yield return new SemanticLidarDetection(PyObject.FromManagedObject(item));
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}