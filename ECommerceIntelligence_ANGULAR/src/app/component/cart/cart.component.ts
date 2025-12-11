import { Component, OnInit } from '@angular/core';
import { CartService } from '../../services/cart.service';
import { Router } from '@angular/router';
import { CartItem } from '../../models/cart-item';
import { ECommerceService } from '../../services/ecomerce.service';

@Component({
  selector: 'app-cart',
  templateUrl: './cart.component.html',
  styleUrls: ['./cart.component.css']
})
export class CartComponent implements OnInit {

  cartItems: CartItem[] = [];
  totalAmount: number = 0;

  // ⭐ NEW: store customer's orders
  myOrders: any[] = [];

  constructor(
    private cartService: CartService,
    private ecommerceService: ECommerceService,   // ⭐ NEW INJECTION
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadCart();
    this.loadMyOrders();   // ⭐ Load logged-in user's orders
  }

  loadCart() {
    this.cartItems = this.cartService.getCart();
    this.totalAmount = this.cartService.getTotalAmount();
  }

  // ⭐ NEW: Load only the logged-in customer's orders
  loadMyOrders() {
    const userId = Number(localStorage.getItem("userId")); // MUST EXIST

    if (!userId) {
      console.error("User ID not found in localStorage");
      return;
    }

    this.ecommerceService.getMyOrders(userId).subscribe({
      next: (res: any) => {
        this.myOrders = res;
      },
      error: (err) => {
        console.error("Error loading customer orders", err);
      }
    });
  }

  removeItem(productId: number) {
    this.cartService.removeFromCart(productId);
    this.loadCart();
  }

  clearCart() {
    this.cartService.clearCart();
    this.loadCart();
  }

  goToCheckout() {
    this.router.navigate(['/checkout']);
  }
}
