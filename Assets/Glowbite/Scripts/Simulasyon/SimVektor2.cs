using System;

namespace Glowbite.Simulasyon
{
    public readonly struct SimVektor2 : IEquatable<SimVektor2>
    {
        public readonly float X;
        public readonly float Y;

        public static readonly SimVektor2 Sifir = new SimVektor2(0f, 0f);
        public static readonly SimVektor2 Ileri = new SimVektor2(0f, 1f);
        public static readonly SimVektor2 Sag = new SimVektor2(1f, 0f);

        public SimVektor2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public float UzunlukKare => X * X + Y * Y;
        public float Uzunluk => (float)Math.Sqrt(UzunlukKare);

        public SimVektor2 Normalize()
        {
            float len = Uzunluk;
            if (len <= 1e-6f)
            {
                return Sifir;
            }
            return new SimVektor2(X / len, Y / len);
        }

        public static float Mesafe(SimVektor2 a, SimVektor2 b)
        {
            return (a - b).Uzunluk;
        }

        public static float Nokta(SimVektor2 a, SimVektor2 b)
        {
            return a.X * b.X + a.Y * b.Y;
        }

        public static SimVektor2 Kisitla(SimVektor2 v, float minX, float maxX, float minY, float maxY)
        {
            float x = v.X < minX ? minX : (v.X > maxX ? maxX : v.X);
            float y = v.Y < minY ? minY : (v.Y > maxY ? maxY : v.Y);
            return new SimVektor2(x, y);
        }

        public static SimVektor2 operator +(SimVektor2 a, SimVektor2 b) => new SimVektor2(a.X + b.X, a.Y + b.Y);
        public static SimVektor2 operator -(SimVektor2 a, SimVektor2 b) => new SimVektor2(a.X - b.X, a.Y - b.Y);
        public static SimVektor2 operator -(SimVektor2 a) => new SimVektor2(-a.X, -a.Y);
        public static SimVektor2 operator *(SimVektor2 a, float s) => new SimVektor2(a.X * s, a.Y * s);
        public static SimVektor2 operator *(float s, SimVektor2 a) => new SimVektor2(a.X * s, a.Y * s);
        public static SimVektor2 operator /(SimVektor2 a, float s) => new SimVektor2(a.X / s, a.Y / s);

        public bool Equals(SimVektor2 other)
        {
            return X.Equals(other.X) && Y.Equals(other.Y);
        }

        public override bool Equals(object obj)
        {
            return obj is SimVektor2 other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (X.GetHashCode() * 397) ^ Y.GetHashCode();
            }
        }

        public override string ToString()
        {
            return $"({X:0.###}, {Y:0.###})";
        }
    }
}

