import { Component } from '@angular/core';
import { ECommerceService } from '../../services/ecomerce.service';


@Component({
  selector: 'app-forecast-dashboard',
  templateUrl: './forecast-dashboard.component.html',
  styleUrls: ['./forecast-dashboard.component.css']
})
export class ForecastDashboardComponent {

  days: number = 0;
  forecasts: any[] = [];
  message: string = '';

  constructor(private ecommerceService: ECommerceService) { }

  generateForecast() {

    if (this.days <= 0) {
      this.message = 'Days should be greater than 0';
      return;
    }

    this.ecommerceService.generateForecast(this.days).subscribe({
      next: (res: any) => {
        this.forecasts = res;
        this.message = '';
      },
      error: () => {
        this.message = 'Only Inventory Manager can generate forecast';
      }
    });
  }
}
