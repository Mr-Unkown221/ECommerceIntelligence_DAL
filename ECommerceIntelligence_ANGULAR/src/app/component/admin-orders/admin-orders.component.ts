import { Component, OnInit } from '@angular/core';
import { ECommerceService } from '../../services/ecomerce.service';

@Component({
  selector: 'app-admin-orders',
  templateUrl: './admin-orders.component.html',
  styleUrls: ['./admin-orders.component.css']
})
export class AdminOrdersComponent implements OnInit {

  orders: any[] = [];

  constructor(private ecommerceService: ECommerceService) { }

  ngOnInit(): void {
    this.loadPendingOrders();
  }

  loadPendingOrders() {
    this.ecommerceService.getPendingOrders().subscribe({
      next: (res: any) => {
        this.orders = res;
      },
      error: () => {
        alert('❌ Error loading orders');
      }
    });
  }

  confirmOrder(orderId: number) {
    if (!confirm('Confirm this order?')) return;

    this.ecommerceService.confirmOrder(orderId).subscribe(
       (sucess) => {
        alert('✅ Order confirmed successfully');
        
          this.loadPendingOrders();  // 🔄 Auto-refresh
      
      },
      (error) => {
        alert('❌ Failed to confirm order');
      }
    );
  }

  rejectOrder(orderId: number) {
    if (!confirm('Reject this order?')) return;

    this.ecommerceService.rejectOrder(orderId).subscribe(
      (sucess) => {
        alert('❌ Order rejected');
        setTimeout(() => {
          this.loadPendingOrders();  // 🔄 Auto-refresh
        }, 300);
      },
      (error) => {
        alert('❌ Failed to reject order');
      }
    );
  }
}
