import { Component, OnInit } from '@angular/core';
import { ECommerceService } from '../../services/ecomerce.service';

@Component({
  selector: 'app-pricing-dashboard',
  templateUrl: './pricing-dashboard.component.html',
  styleUrls: ['./pricing-dashboard.component.css']
})
export class PricingDashboardComponent implements OnInit {

  products: any[] = [];
  message: string = '';

  constructor(private ecommerceService: ECommerceService) { }

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts() {
    this.ecommerceService.getAllProducts().subscribe({
      next: (res: any) => {
        this.products = res;
      },
      error: () => {
        this.message = 'Error loading products';
      }
    });
  }

  recalculatePrice(productId: number) {
    this.ecommerceService.recalculatePrice(productId).subscribe({
      next: (res: any) => {
        alert(`Price Updated!\nOld: ${res.oldPrice}\nNew: ${res.newPrice}`);
        this.loadProducts();   // ✅ refresh grid
      },
      error: () => {
        alert('Only Admin can recalculate price!');
      }
    });
  }
}
