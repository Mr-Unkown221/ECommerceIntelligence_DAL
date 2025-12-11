import { Injectable } from '@angular/core';
import { CartItem } from '../models/cart-item';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private cartKey = 'cart';

  // ✅ GET ALL CART ITEMS
  getCart(): CartItem[] {
    const cart = localStorage.getItem(this.cartKey);
    return cart ? JSON.parse(cart) : [];
  }

  // ✅ ADD TO CART
  addToCart(item: CartItem) {
    const cart = this.getCart();

    const existing = cart.find(x => x.productId === item.productId);

    if (existing) {
      existing.quantity += item.quantity;
    } else {
      cart.push(item);
    }

    localStorage.setItem(this.cartKey, JSON.stringify(cart));
  }

  // ✅ REMOVE SINGLE ITEM
  removeFromCart(productId: number) {
    const cart = this.getCart().filter(x => x.productId !== productId);
    localStorage.setItem(this.cartKey, JSON.stringify(cart));
  }

  // ✅ CLEAR FULL CART
  clearCart() {
    localStorage.removeItem(this.cartKey);
  }

  // ✅ TOTAL CART AMOUNT
  getTotalAmount(): number {
    const cart = this.getCart();
    return cart.reduce((sum, item) => sum + (item.price * item.quantity), 0);
  }
}
