using System;

namespace WSUniversalLib
{
    public class Calculation
    {
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            decimal ratio, loss;
            switch (categoryId)
            {
                case 1: ratio = 1.15m; break;
                case 2: ratio = 1.4m; break;
                case 3: ratio = 2.05m; break;
                default: return -1;
            }
            switch (supplierId)
            {
                case 1: loss = 0.003m; break;
                case 2: loss = 0.0012m; break;
                default: return -1;
            }
            if (count <= 0 || !(price > 0) || !(discount >= 0 && discount <= 100)) return -1;

            try
            {
                decimal total = count * (decimal)price * (1 - (decimal)discount / 100) * ratio / (1 - loss);
                return (int)decimal.Ceiling(total);
            }
            catch (OverflowException)
            {
                return -1;
            }
        }
    }
}