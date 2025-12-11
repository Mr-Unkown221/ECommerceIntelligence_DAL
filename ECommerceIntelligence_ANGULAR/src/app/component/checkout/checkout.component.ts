import { Component, OnInit } from '@angular/core';
import { CartService } from '../../services/cart.service';
import { ECommerceService } from '../../services/ecomerce.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-checkout',
  templateUrl: './checkout.component.html',
  styleUrls: ['./checkout.component.css']
})
export class CheckoutComponent implements OnInit {

  cartItems: any[] = [];
  totalAmount: number = 0;

  // ⭐ NEW FIELDS
  deliveryAddress: string = "";
  contactNumber: string = "";
  paymentMethod: string = "";

  constructor(
    private cartService: CartService,
    private ecommerceService: ECommerceService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.cartItems = this.cartService.getCart();
    this.totalAmount = this.cartService.getTotalAmount();
  }

  // ⭐ PLACE ORDER WITH ADDRESS + CONTACT + PAYMENT
  placeOrder() {
    if (!this.deliveryAddress.trim()) {
      alert("Please enter delivery address");
      return;
    }

    if (!this.contactNumber.trim()) {
      alert("Please enter contact number");
      return;
    }

    if (!this.paymentMethod) {
      alert("Please select a payment method");
      return;
    }

    const userId = Number(localStorage.getItem('userId'));
    if (!userId) {
      alert("User not logged in!");
      return;
    }

    const orderData = {
      userId: userId,
      paymentMethod: this.paymentMethod,
      deliveryAddress: this.deliveryAddress,
      contactNumber: this.contactNumber,
      items: this.cartItems.map(item => ({
        productId: item.productId,
        quantity: item.quantity
      }))
    };

    console.log("📦 FINAL ORDER PAYLOAD:", orderData);

    this.ecommerceService.placeOrder(orderData).subscribe({
      next: () => {
        alert("✅ Order placed successfully! Waiting for admin approval.");
        this.cartService.clearCart();
        this.router.navigate(['/products']);
      },
      error: (err) => {
        console.error("❌ ORDER FAILED:", err);
        alert("❌ Order failed. Please try again.");
      }
    });
  }
}
