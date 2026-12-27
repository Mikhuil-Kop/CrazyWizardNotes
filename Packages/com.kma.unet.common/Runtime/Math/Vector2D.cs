using System;
using Mathf = UnityEngine.Mathf;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;
using URandom = UnityEngine.Random;

namespace UNet
{
    public struct Vector2D : IComparable<int>, IComparable<float>, IComparable<double>, IComparable<decimal>
    {
		public float X { get; set; }
		public float Y { get; set; }

        public Vector2D(float x = 0, float y = 0)
		{
			X = x;
			Y = y;
		}

        public float Magnitude
        {
            readonly get
            {
                return Mathf.Sqrt(X * X + Y * Y);
            }
			set
			{
				var scale = value / Magnitude;
				X *= scale;
				Y *= scale;
			}
        }

        public float MagnitudeSqr
        {
            readonly get
            {
                return X * X + Y * Y;
            }
            set
            {
                var scale = value / MagnitudeSqr;
                X *= scale;
                Y *= scale;
            }
        }

        public Vector2D Normalized
		{
            readonly get
			{
				var mag = Magnitude;
				return mag == 0 ? Zero : this / Magnitude;
			}
			set
			{
				var mag = Magnitude;
				X = value.X * mag;
				Y = value.Y * mag;
			}
		}

        public readonly override string ToString()
        {
            return $"({X:f2}, {Y:f2})";
        }

        public static Vector2D Zero => new(0, 0);
		public static Vector2D Left => new(-1, 0);
		public static Vector2D Right => new(1, 0);
		public static Vector2D Up => new(0, 1);
		public static Vector2D Down => new(0, -1);
		public static Vector2D One => new(1, 1);
		public static Vector2D PositiveInfinity => new(float.PositiveInfinity, float.PositiveInfinity);
		public static Vector2D NegativeInfinity => new(float.NegativeInfinity, float.NegativeInfinity);
        public static Vector2D Random => new(URandom.Range(-1f, 1f), URandom.Range(-1f, 1f));

        public static Vector2D operator +(Vector2D a) => new(a.X, a.Y);
        public static Vector2D operator -(Vector2D a) => new(-a.X, -a.Y);
        public static Vector2D operator +(Vector2D a, Vector2D b) => new(a.X + b.X, a.Y + b.Y);
        public static Vector2D operator -(Vector2D a, Vector2D b) => new(a.X - b.X, a.Y - b.Y);
        public static Vector2D operator *(Vector2D a, Vector2D b) => new(a.X * b.X, a.Y * b.Y);
        public static Vector2D operator /(Vector2D a, Vector2D b) => new(a.X / b.X, a.Y / b.Y);
        public static Vector2D operator *(Vector2D a, float b) => new(a.X * b, a.Y * b);
        public static Vector2D operator /(Vector2D a, float b) => new(a.X / b, a.Y / b);
        public static Vector2D operator *(float b, Vector2D a) => new(a.X * b, a.Y * b);
        public static Vector2D operator /(float b, Vector2D a) => new(a.X / b, a.Y / b);

        // Casting

        public static implicit operator Vector2(Vector2D param) => new(param.X, param.Y);
        public static implicit operator Vector2D(Vector2 param) => new(param.x, param.y);
        public static implicit operator Vector3(Vector2D param) => new(param.X, param.Y, 0);
        public static explicit operator Vector2D(Vector3 param) => new(param.x, param.y);

        // Comparsion

        public readonly int CompareTo(int other) => other < 0 ? 1 : MagnitudeSqr.CompareTo(other * other);
        public readonly int CompareTo(float other) => other < 0 ? 1 : MagnitudeSqr.CompareTo(other * other);
        public readonly int CompareTo(double other) => other < 0 ? 1 : MagnitudeSqr.CompareTo(other * other);
        public readonly int CompareTo(decimal other) => other < 0 ? 1 : MagnitudeSqr.CompareTo(other * other);

        public static bool operator >(Vector2D left, Vector2D right) => left.MagnitudeSqr > right.MagnitudeSqr;
        public static bool operator <(Vector2D left, Vector2D right) => left.MagnitudeSqr < right.MagnitudeSqr;
        public static bool operator >=(Vector2D left, Vector2D right) => left.MagnitudeSqr >= right.MagnitudeSqr;
        public static bool operator <=(Vector2D left, Vector2D right) => left.MagnitudeSqr <= right.MagnitudeSqr;

        public static bool operator >(Vector2D left, int right) => left.CompareTo(right) > 0;
        public static bool operator <(Vector2D left, int right) => left.CompareTo(right) < 0;
        public static bool operator >=(Vector2D left, int right) => left.CompareTo(right) >= 0;
        public static bool operator <=(Vector2D left, int right) => left.CompareTo(right) <= 0;

        public static bool operator >(int left, Vector2D right) => right.CompareTo(left) < 0;
        public static bool operator <(int left, Vector2D right) => right.CompareTo(left) > 0;
        public static bool operator >=(int left, Vector2D right) => right.CompareTo(left) <= 0;
        public static bool operator <=(int left, Vector2D right) => right.CompareTo(left) >= 0;

        public static bool operator >(Vector2D left, float right) => left.CompareTo(right) > 0;
        public static bool operator <(Vector2D left, float right) => left.CompareTo(right) < 0;
        public static bool operator >=(Vector2D left, float right) => left.CompareTo(right) >= 0;
        public static bool operator <=(Vector2D left, float right) => left.CompareTo(right) <= 0;

        public static bool operator >(float left, Vector2D right) => right.CompareTo(left) < 0;
        public static bool operator <(float left, Vector2D right) => right.CompareTo(left) > 0;
        public static bool operator >=(float left, Vector2D right) => right.CompareTo(left) <= 0;
        public static bool operator <=(float left, Vector2D right) => right.CompareTo(left) >= 0;

        public static bool operator >(Vector2D left, double right) => left.CompareTo(right) > 0;
        public static bool operator <(Vector2D left, double right) => left.CompareTo(right) < 0;
        public static bool operator >=(Vector2D left, double right) => left.CompareTo(right) >= 0;
        public static bool operator <=(Vector2D left, double right) => left.CompareTo(right) <= 0;

        public static bool operator >(double left, Vector2D right) => right.CompareTo(left) < 0;
        public static bool operator <(double left, Vector2D right) => right.CompareTo(left) > 0;
        public static bool operator >=(double left, Vector2D right) => right.CompareTo(left) <= 0;
        public static bool operator <=(double left, Vector2D right) => right.CompareTo(left) >= 0;

        public static bool operator >(Vector2D left, decimal right) => left.CompareTo(right) > 0;
        public static bool operator <(Vector2D left, decimal right) => left.CompareTo(right) < 0;
        public static bool operator >=(Vector2D left, decimal right) => left.CompareTo(right) >= 0;
        public static bool operator <=(Vector2D left, decimal right) => left.CompareTo(right) <= 0;

        public static bool operator >(decimal left, Vector2D right) => right.CompareTo(left) < 0;
        public static bool operator <(decimal left, Vector2D right) => right.CompareTo(left) > 0;
        public static bool operator >=(decimal left, Vector2D right) => right.CompareTo(left) <= 0;
        public static bool operator <=(decimal left, Vector2D right) => right.CompareTo(left) >= 0;
    }
}