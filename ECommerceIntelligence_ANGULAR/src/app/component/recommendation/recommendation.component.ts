import { Component, OnInit } from '@angular/core';
import { ECommerceService } from '../../services/ecomerce.service';

@Component({
  selector: 'app-recommendation',
  templateUrl: './recommendation.component.html',
  styleUrls: ['./recommendation.component.css']
})
export class RecommendationComponent implements OnInit {

  recommendations: any[] = [];
  message: string = '';
  userId: number = 0;

  constructor(private ecommerceService: ECommerceService){ }

  ngOnInit(): void {
    this.userId = Number(localStorage.getItem('userId'));
    this.loadRecommendations();
  }

  loadRecommendations() {
    this.ecommerceService.getRecommendations(this.userId).subscribe({
      next: (res: any) => {
        this.recommendations = res;
      },
      error: (err) => {
        this.message = 'No recommendations found';
      }
    });
  }
}
