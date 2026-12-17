using System;

namespace _Project.Scripts.Core
{
    public readonly struct CellPos : IEquatable<CellPos>
    {
        public int x { get; }
        public int y { get; }

        public CellPos(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public bool Equals(CellPos other)
        {
            return x == other.x && y == other.y;
        }

        //Ghi đè Equals(object) để tránh ValueType dùng Reflection(nhiều bước mới đến bằng) chậm và đảm bảo kết quả
        //Để sử dụng cho các hàm cần tham số object khi test sau này.
        public override bool Equals(object obj)
        {
            if (obj is CellPos other && Equals(other))
            {
                return true;
            }

            return false;
        }
        
        //Kiểu struct khng dùng == và != được -> tự định nghĩa -> cellposA == cellposB
        public static bool operator ==(CellPos a, CellPos b) => a.Equals(b);
        public static bool operator !=(CellPos a, CellPos b) => !a.Equals(b);
        
        //Tạo mã đại dien cho cellpos -> tìm kiếm khi su dung tu dien nhanh hon
        //Trong cung 1 lan chay game, voi tung cap luon tra ve dung 1 so
        // dung thuat toan tromb bit -> bam x,y thanh 1 so nguyen duy nhat
        public override int GetHashCode()
        {
            return HashCode.Combine(x, y);
        }
    }
}