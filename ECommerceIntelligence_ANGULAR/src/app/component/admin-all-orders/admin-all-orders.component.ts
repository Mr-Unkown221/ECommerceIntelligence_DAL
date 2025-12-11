import { Component, OnInit } from '@angular/core';
import { ECommerceService } from '../../services/ecomerce.service';

@Component({
  selector: 'app-admin-all-orders',
  templateUrl: './admin-all-orders.component.html',
  styleUrls: ['./admin-all-orders.component.css']
})
export class AdminAllOrdersComponent implements OnInit {

  allOrders: any[] = [];

  constructor(private ecommerceService: ECommerceService) { }

  ngOnInit(): void {
    this.loadAllOrders();
  }

  loadAllOrders() {
    this.ecommerceService.getAllOrders().subscribe({
      next: (res: any) => {
        this.allOrders = res;
      },
      error: (err) => {
        console.error("Error loading all orders", err);
        alert("Failed to load orders");
      }
    });
  }

  markPaid(orderId: number) {
    if (!confirm("Mark this order as Paid?")) return;

    this.ecommerceService.markPaymentPaid(orderId).subscribe(
      (sucess) => {
        alert("Payment marked as Paid");
        this.loadAllOrders();
      },
      (error) => {
        alert("Failed to update payment status");
      }
    );
  }
}
