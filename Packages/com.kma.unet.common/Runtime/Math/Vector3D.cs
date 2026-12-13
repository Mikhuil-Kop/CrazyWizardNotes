using System;
using Mathf = UnityEngine.Mathf;
using Vector3 = UnityEngine.Vector3;

namespace UNet
{
    public struct Vector3D : IComparable<int>, IComparable<float>, IComparable<double>, IComparable<decimal>
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }

        public Vector3D(float x = 0, float y = 0, float z = 0)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public float Magnitude
        {
            get
            {
                return Mathf.Sqrt(X * X + Y * Y + Z * Z);
            }
            set
            {
                var scale = value / Magnitude;
                X *= scale;
                Y *= scale;
                Z *= scale;
            }
        }

        public float MagnitudeSqr
        {
            readonly get
            {
                return X * X + Y * Y + Z * Z;
            }
            set
            {
                var scale = value / MagnitudeSqr;
                X *= scale;
                Y *= scale;
                Z *= scale;
            }
        }

        public Vector3D Normalized
        {
            get
            {
                return this / Magnitude;
            }
            set
            {
                var mag = Magnitude;
                X = value.X * mag;
                Y = value.Y * mag;
                Z = value.Z * mag;
            }
        }

        public static Vector3D Zero => new(0, 0, 0);
        public static Vector3D Left => new(-1, 0, 0);
        public static Vector3D Right => new(1, 0, 0);
        public static Vector3D Up => new(0, 1, 0);
        public static Vector3D Down => new(0, -1, 0);
        public static Vector3D Forward => new(0, 0, 1);
        public static Vector3D Back => new(0, 0, -1);
        public static Vector3D One => new(1, 1, 1);
        public static Vector3D PositiveInfinity => new(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
        public static Vector3D NegativeInfinity => new(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);

        public static Vector3D operator +(Vector3D a) => new(a.X, a.Y, a.Z);
        public static Vector3D operator -(Vector3D a) => new(-a.X, -a.Y, -a.Z);
        public static Vector3D operator +(Vector3D a, Vector3D b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Vector3D operator -(Vector3D a, Vector3D b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static Vector3D operator *(Vector3D a, Vector3D b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z);
        public static Vector3D operator /(Vector3D a, Vector3D b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z);
        public static Vector3D operator *(Vector3D a, float b) => new(a.X * b, a.Y * b, a.Z * b);
        public static Vector3D operator /(Vector3D a, float b) => new(a.X / b, a.Y / b, a.Z / b);
        public static Vector3D operator *(float b, Vector3D a) => new(a.X * b, a.Y * b, a.Z * b);
        public static Vector3D operator /(float b, Vector3D a) => new(a.X / b, a.Y / b, a.Z / b);

        // Casting

        public static explicit operator Vector3D(Vector2D v) => new(v.X, v.Y, 0);
        public static explicit operator Vector2D(Vector3D v) => new(v.X, v.Y);
        public static implicit operator Vector3(Vector3D param) => new(param.X, param.Y, param.Z);
        public static implicit operator Vector3D(Vector3 param) => new(param.x, param.y, param.z);

        // Comparsion

        public readonly int CompareTo(int other) => other < 0 ? 1 : MagnitudeSqr.CompareTo(other * other);
        public readonly int CompareTo(float other) => other < 0 ? 1 : MagnitudeSqr.CompareTo(other * other);
        public readonly int CompareTo(double other) => other < 0 ? 1 : MagnitudeSqr.CompareTo(other * other);
        public readonly int CompareTo(decimal other) => other < 0 ? 1 : MagnitudeSqr.CompareTo(other * other);

        public static bool operator >(Vector3D left, Vector3D right) => left.MagnitudeSqr > right.MagnitudeSqr;
        public static bool operator <(Vector3D left, Vector3D right) => left.MagnitudeSqr < right.MagnitudeSqr;
        public static bool operator >=(Vector3D left, Vector3D right) => left.MagnitudeSqr >= right.MagnitudeSqr;
        public static bool operator <=(Vector3D left, Vector3D right) => left.MagnitudeSqr <= right.MagnitudeSqr;

        public static bool operator >(Vector3D left, int right) => left.CompareTo(right) > 0;
        public static bool operator <(Vector3D left, int right) => left.CompareTo(right) < 0;
        public static bool operator >=(Vector3D left, int right) => left.CompareTo(right) >= 0;
        public static bool operator <=(Vector3D left, int right) => left.CompareTo(right) <= 0;

        public static bool operator >(int left, Vector3D right) => right.CompareTo(left) < 0;
        public static bool operator <(int left, Vector3D right) => right.CompareTo(left) > 0;
        public static bool operator >=(int left, Vector3D right) => right.CompareTo(left) <= 0;
        public static bool operator <=(int left, Vector3D right) => right.CompareTo(left) >= 0;

        public static bool operator >(Vector3D left, float right) => left.CompareTo(right) > 0;
        public static bool operator <(Vector3D left, float right) => left.CompareTo(right) < 0;
        public static bool operator >=(Vector3D left, float right) => left.CompareTo(right) >= 0;
        public static bool operator <=(Vector3D left, float right) => left.CompareTo(right) <= 0;

        public static bool operator >(float left, Vector3D right) => right.CompareTo(left) < 0;
        public static bool operator <(float left, Vector3D right) => right.CompareTo(left) > 0;
        public static bool operator >=(float left, Vector3D right) => right.CompareTo(left) <= 0;
        public static bool operator <=(float left, Vector3D right) => right.CompareTo(left) >= 0;

        public static bool operator >(Vector3D left, double right) => left.CompareTo(right) > 0;
        public static bool operator <(Vector3D left, double right) => left.CompareTo(right) < 0;
        public static bool operator >=(Vector3D left, double right) => left.CompareTo(right) >= 0;
        public static bool operator <=(Vector3D left, double right) => left.CompareTo(right) <= 0;

        public static bool operator >(double left, Vector3D right) => right.CompareTo(left) < 0;
        public static bool operator <(double left, Vector3D right) => right.CompareTo(left) > 0;
        public static bool operator >=(double left, Vector3D right) => right.CompareTo(left) <= 0;
        public static bool operator <=(double left, Vector3D right) => right.CompareTo(left) >= 0;

        public static bool operator >(Vector3D left, decimal right) => left.CompareTo(right) > 0;
        public static bool operator <(Vector3D left, decimal right) => left.CompareTo(right) < 0;
        public static bool operator >=(Vector3D left, decimal right) => left.CompareTo(right) >= 0;
        public static bool operator <=(Vector3D left, decimal right) => left.CompareTo(right) <= 0;

        public static bool operator >(decimal left, Vector3D right) => right.CompareTo(left) < 0;
        public static bool operator <(decimal left, Vector3D right) => right.CompareTo(left) > 0;
        public static bool operator >=(decimal left, Vector3D right) => right.CompareTo(left) <= 0;
        public static bool operator <=(decimal left, Vector3D right) => right.CompareTo(left) >= 0;
    }
}