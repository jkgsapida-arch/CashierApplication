using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ItemNamespace;

namespace CashierApplication
{
    public partial class frmPurchaseDiscountedItem : Form
    {
        private DiscountedItem item;

        public frmPurchaseDiscountedItem()
        {
            InitializeComponent();
        }

        private void frmPurchaseDiscountedItem_Load(object sender, EventArgs e)
        {

        }

        private void tbItem_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbDiscount_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                string name = tbItem.Text;
                double price = Convert.ToDouble(tbPrice.Text);
                double discount = Convert.ToDouble(tbDiscount.Text);
                int quantity = Convert.ToInt32(tbQuantity.Text);

                item = new DiscountedItem(name, price, quantity, discount);

                lblTotalAmount.Text = item.getTotalPrice().ToString("F2");
            }
            catch (Exception)
            {
                MessageBox.Show("Please ensure all fields: Price, Discount, Quantity contain valid numbers.");
            }
        }

        private void lblTotalAmount_Click(object sender, EventArgs e)
        {

        }

        private void tbPaymentReceived_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (item == null)
                {
                    MessageBox.Show("Please compute the total amount first.");
                    return;
                }

                double payment = Convert.ToDouble(tbPaymentReceived.Text);
                item.setPayment(payment);

                lblChange.Text = item.getChange().ToString("F2");
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter a valid payment amount.");
            }
        }

        private void lblChange_Click(object sender, EventArgs e)
        {
        }
    }
}

namespace ItemNamespace
{
    public abstract class Item
    {
        protected string item_name;
        protected double item_price;
        protected int item_quantity;
        private double total_price;

        public Item(string name, double price, int quantity)
        {
            this.item_name = name;
            this.item_price = price;
            this.item_quantity = quantity;
        }

        public abstract double getTotalPrice();
        public abstract void setPayment(double amount);
    }

    public class DiscountedItem : Item
    {
        private double item_discount;
        private double discounted_price;
        private double payment_amount;
        private double change;

        public DiscountedItem(string name, double price, int quantity, double discount)
            : base(name, price, quantity)
        {
            this.item_discount = discount;
        }

        public override double getTotalPrice()
        {
            double discountRate = item_discount * 0.01;
            discounted_price = item_price - (item_price * discountRate);

            return discounted_price * item_quantity;
        }

        public override void setPayment(double amount)
        {
            this.payment_amount = amount;
        }

        public double getChange()
        {
            this.change = payment_amount - (discounted_price * item_quantity);
            return change;
        }
    }
}