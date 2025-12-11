import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ECommerceService {

  private baseUrl = 'https://localhost:7179/api/ECommerce';

  constructor(private http: HttpClient) { }

  // ✅ Attach JWT token to every request
  private getHeaders() {
    const token = localStorage.getItem('token');
    return {
      headers: new HttpHeaders({
        'Authorization': `Bearer ${token}`
      })
    };
  }

  // ✅ GET ALL PRODUCTS
  getAllProducts() {
    return this.http.get(`https://localhost:7179/api/ECommerce/GetAllProducts`, this.getHeaders());
  }

  // ✅ ADD USER ACTIVITY
  addUserActivity(data: any) {
    return this.http.post(`https://localhost:7179/api/ECommerce/AddUserActivity`, data, this.getHeaders());
  }

  // ✅ GET RECOMMENDATIONS
  getRecommendations(userId: number) {
    return this.http.get(`https://localhost:7179/api/ECommerce/GetRecommendations?userId=${userId}`, this.getHeaders());
  }

  // ✅ ADMIN — RE-CALCULATE PRICE
  recalculatePrice(productId: number) {
    return this.http.put(`https://localhost:7179/api/ECommerce/RecalculatePrice?productId=${productId}`, {}, this.getHeaders());
  }

  // ✅ INVENTORY — GENERATE FORECAST
  generateForecast(days: number) {
    return this.http.post(`https://localhost:7179/api/ECommerce/GenerateForecast?days=${days}`, {}, this.getHeaders());
  }

  // ✅ CUSTOMER → PLACE ORDER ✅ JWT FIXED
  placeOrder(orderData: any) {
    return this.http.post(
      `https://localhost:7179/api/ECommerce/PlaceOrder`,
      orderData,
      this.getHeaders()
    );
  }

  // ✅ ADMIN → GET PENDING ORDERS ✅ JWT FIXED
  // ✅ ADMIN → GET PENDING ORDERS (FIXED)
  getPendingOrders() {
    return this.http.get<any[]>(
      'https://localhost:7179/api/ECommerce/GetPendingOrders',
      this.getHeaders()
    );
  }



  getMyOrders(userId: number) {
    return this.http.get(
      `https://localhost:7179/api/ECommerce/GetMyOrders?userId=${userId}`,
      this.getHeaders()
    );
  }


  // ✅ ADMIN → CONFIRM ORDER (FIXED)
  confirmOrder(orderId: number) {
    return this.http.put(
      'https://localhost:7179/api/ECommerce/ConfirmOrder?orderId=' + orderId,
      {},
      this.getHeaders()
    );
  }

  getAllOrders() {
    return this.http.get(
      'https://localhost:7179/api/ECommerce/GetAllOrders',
      this.getHeaders()
    );
  }

  markPaymentPaid(orderId: number) {
    return this.http.put(
      `https://localhost:7179/api/ECommerce/MarkPaymentPaid?orderId=${orderId}`,
      {},
      this.getHeaders()
    );
  }

  // ✅ ADMIN → REJECT ORDER ✅ JWT FIXED
  rejectOrder(orderId: number) {
    return this.http.put(
      `https://localhost:7179/api/ECommerce/RejectOrder?orderId=${orderId}`,
      {},
      this.getHeaders()
    );
  }
}
