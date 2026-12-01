using System;
using Mathf = UnityEngine.Mathf;
using Vector4 = UnityEngine.Vector4;

namespace UNet
{
    public struct Vector4D : IComparable<int>, IComparable<float>, IComparable<double>, IComparable<decimal>
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
        public float W { get; set; }

        public Vector4D(float x = 0, float y = 0, float z = 0, float w = 0)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }

        public float Magnitude
        {
            get
            {
                return Mathf.Sqrt(X * X + Y * Y + Z * Z + W * W);
            }
            set
            {
                var scale = value / Magnitude;
                X *= scale;
                Y *= scale;
                Z *= scale;
                W *= scale;
            }
        }

        public float MagnitudeSqr
        {
            readonly get
            {
                return X * X + Y * Y + Z * Z + W * W;
            }
            set
            {
                var scale = value / MagnitudeSqr;
                X *= scale;
                Y *= scale;
                Z *= scale;
                W *= scale;
            }
        }

        public Vector4D Normalized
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
                W = value.W * mag;
            }
        }

        public static Vector4D Zero => new(0, 0, 0, 0);
        public static Vector4D One => new(1, 1, 1, 1);
        public static Vector4D Left => new(-1, 0, 0, 0);
        public static Vector4D Right => new(1, 0, 0, 0);
        public static Vector4D Up => new(0, 1, 0, 0);
        public static Vector4D Down => new(0, -1, 0, 0);
        public static Vector4D Forward => new(0, 0, 1, 0);
        public static Vector4D Back => new(0, 0, -1, 0);
        public static Vector4D Ana => new(0, 0, 0, 1); // 4D "ana" direction
        public static Vector4D Kata => new(0, 0, 0, -1); // 4D "kata" direction
        public static Vector4D PositiveInfinity => new(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
        public static Vector4D NegativeInfinity => new(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);

        public static Vector4D operator +(Vector4D a) => new(a.X, a.Y, a.Z, a.W);
        public static Vector4D operator -(Vector4D a) => new(-a.X, -a.Y, -a.Z, -a.W);
        public static Vector4D operator +(Vector4D a, Vector4D b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
        public static Vector4D operator -(Vector4D a, Vector4D b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
        public static Vector4D operator *(Vector4D a, Vector4D b) => new(a.X * b.X, a.Y * b.Y, a.Z * b.Z, a.W * b.W);
        public static Vector4D operator /(Vector4D a, Vector4D b) => new(a.X / b.X, a.Y / b.Y, a.Z / b.Z, a.W / b.W);
        public static Vector4D operator *(Vector4D a, float b) => new(a.X * b, a.Y * b, a.Z * b, a.W * b);
        public static Vector4D operator /(Vector4D a, float b) => new(a.X / b, a.Y / b, a.Z / b, a.W / b);
        public static Vector4D operator *(float b, Vector4D a) => new(a.X * b, a.Y * b, a.Z * b, a.W * b);
        public static Vector4D operator /(float b, Vector4D a) => new(a.X / b, a.Y / b, a.Z / b, a.W / b);

        // Casting

        public static explicit operator Vector4D(Vector2D v) => new(v.X, v.Y, 0, 0);
        public static explicit operator Vector4D(Vector3D v) => new(v.X, v.Y, v.Z, 0);
        public static explicit operator Vector2D(Vector4D v) => new(v.X, v.Y);
        public static explicit operator Vector3D(Vector4D v) => new(v.X, v.Y, v.Z);
        public static implicit operator Vector4(Vector4D param) => new(param.X, param.Y, param.Z, param.W);
        public static implicit operator Vector4D(Vector4 param) => new(param.x, param.y, param.z, param.w);

        // Comparsion

        public readonly int CompareTo(int other) => other < 0 ? 1 : MagnitudeSqr.CompareTo(other * other);
        public readonly int CompareTo(float other) => other < 0 ? 1 : MagnitudeSqr.CompareTo(other * other);
        public readonly int CompareTo(double other) => other < 0 ? 1 : MagnitudeSqr.CompareTo(other * other);
        public readonly int CompareTo(decimal other) => other < 0 ? 1 : MagnitudeSqr.CompareTo(other * other);

        public static bool operator >(Vector4D left, Vector4D right) => left.MagnitudeSqr > right.MagnitudeSqr;
        public static bool operator <(Vector4D left, Vector4D right) => left.MagnitudeSqr < right.MagnitudeSqr;
        public static bool operator >=(Vector4D left, Vector4D right) => left.MagnitudeSqr >= right.MagnitudeSqr;
        public static bool operator <=(Vector4D left, Vector4D right) => left.MagnitudeSqr <= right.MagnitudeSqr;

        public static bool operator >(Vector4D left, int right) => left.CompareTo(right) > 0;
        public static bool operator <(Vector4D left, int right) => left.CompareTo(right) < 0;
        public static bool operator >=(Vector4D left, int right) => left.CompareTo(right) >= 0;
        public static bool operator <=(Vector4D left, int right) => left.CompareTo(right) <= 0;

        public static bool operator >(int left, Vector4D right) => right.CompareTo(left) < 0;
        public static bool operator <(int left, Vector4D right) => right.CompareTo(left) > 0;
        public static bool operator >=(int left, Vector4D right) => right.CompareTo(left) <= 0;
        public static bool operator <=(int left, Vector4D right) => right.CompareTo(left) >= 0;

        public static bool operator >(Vector4D left, float right) => left.CompareTo(right) > 0;
        public static bool operator <(Vector4D left, float right) => left.CompareTo(right) < 0;
        public static bool operator >=(Vector4D left, float right) => left.CompareTo(right) >= 0;
        public static bool operator <=(Vector4D left, float right) => left.CompareTo(right) <= 0;

        public static bool operator >(float left, Vector4D right) => right.CompareTo(left) < 0;
        public static bool operator <(float left, Vector4D right) => right.CompareTo(left) > 0;
        public static bool operator >=(float left, Vector4D right) => right.CompareTo(left) <= 0;
        public static bool operator <=(float left, Vector4D right) => right.CompareTo(left) >= 0;

        public static bool operator >(Vector4D left, double right) => left.CompareTo(right) > 0;
        public static bool operator <(Vector4D left, double right) => left.CompareTo(right) < 0;
        public static bool operator >=(Vector4D left, double right) => left.CompareTo(right) >= 0;
        public static bool operator <=(Vector4D left, double right) => left.CompareTo(right) <= 0;

        public static bool operator >(double left, Vector4D right) => right.CompareTo(left) < 0;
        public static bool operator <(double left, Vector4D right) => right.CompareTo(left) > 0;
        public static bool operator >=(double left, Vector4D right) => right.CompareTo(left) <= 0;
        public static bool operator <=(double left, Vector4D right) => right.CompareTo(left) >= 0;

        public static bool operator >(Vector4D left, decimal right) => left.CompareTo(right) > 0;
        public static bool operator <(Vector4D left, decimal right) => left.CompareTo(right) < 0;
        public static bool operator >=(Vector4D left, decimal right) => left.CompareTo(right) >= 0;
        public static bool operator <=(Vector4D left, decimal right) => left.CompareTo(right) <= 0;

        public static bool operator >(decimal left, Vector4D right) => right.CompareTo(left) < 0;
        public static bool operator <(decimal left, Vector4D right) => right.CompareTo(left) > 0;
        public static bool operator >=(decimal left, Vector4D right) => right.CompareTo(left) <= 0;
        public static bool operator <=(decimal left, Vector4D right) => right.CompareTo(left) >= 0;
    }
}