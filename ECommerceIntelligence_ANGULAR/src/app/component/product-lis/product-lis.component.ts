import { Component, OnInit } from '@angular/core';
import { ECommerceService } from '../../services/ecomerce.service';
import { CartService } from '../../services/cart.service';
import { CartItem } from '../../models/cart-item';

@Component({
  selector: 'app-product-lis',
  templateUrl: './product-lis.component.html',
  styleUrls: ['./product-lis.component.css']
})
export class ProductListComponent implements OnInit {

  products: any[] = [];

  constructor(
    private ecommerceService: ECommerceService,
    private cartService: CartService
  ) { }

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts() {
    this.ecommerceService.getAllProducts().subscribe({
      next: (res: any) => {
        this.products = res;
      },
      error: () => {
        alert('Error loading products');
      }
    });
  }

  // ✅ BUY → ADD TO CART (NO PAYMENT HERE)
  buyProduct(product: any) {

    const item: CartItem = {
      productId: product.productId,
      name: product.name,
      price: product.currentPrice,
      quantity: 1
    };

    this.cartService.addToCart(item);

    alert("✅ Product added to cart. Go to Cart to checkout.");
  }
}
