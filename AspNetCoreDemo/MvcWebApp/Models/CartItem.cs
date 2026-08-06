using System;

namespace MvcWebApp.Models;

public class CartItem
{
    public Product? Product{ get; set;}

    public int Qunatity {get; set;}
    public decimal UnitPrice
        {
            get
            {
                return Product.Price;
            }
        }

        // Total amount for this cart item
        public decimal TotalAmount
        {
            get
            {
                return Product.Price * Qunatity;
            }
        }

        public override string ToString()
        {
            return $"{Product.Name}  Qty: {Qunatity}  Total: ₹{TotalAmount}";
        }
    }

