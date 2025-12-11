import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';

// ✅ NAVBAR
import { NavbarComponent } from './component/navbar/navbar.component';

// ✅ CUSTOMER
import { ProductListComponent } from './component/product-lis/product-lis.component';
import { RecommendationComponent } from './component/recommendation/recommendation.component';

// ✅ ADMIN
import { PricingDashboardComponent } from './component/pricing-dashboard/pricing-dashboard.component';

// ✅ INVENTORY
import { ForecastDashboardComponent } from './component/forecast-dashboard/forecast-dashboard.component';

import { AuthComponent } from './auth/auth/auth.component';

// ✅ IMPORT INTERCEPTOR
import { AuthInterceptor } from './auth.interceptor';
import { AdminOrdersComponent } from './component/admin-orders/admin-orders.component';
import { CartComponent } from './component/cart/cart.component';
import { CheckoutComponent } from './component/checkout/checkout.component';
import { AdminAllOrdersComponent } from './component/admin-all-orders/admin-all-orders.component';



@NgModule({
  declarations: [
    AppComponent,
    AuthComponent,

    // ✅ NAVBAR
    NavbarComponent,

    // ✅ CUSTOMER
    ProductListComponent,
    RecommendationComponent,

    // ✅ ADMIN
    PricingDashboardComponent,

    // ✅ INVENTORY
    ForecastDashboardComponent,
      AdminOrdersComponent,
    CartComponent,
      CheckoutComponent,
      AdminAllOrdersComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    FormsModule,
    HttpClientModule
  ],

  // ✅ ✅ ✅ THIS IS THE MOST IMPORTANT FIX ✅ ✅ ✅
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: AuthInterceptor,
      multi: true
    }
  ],

  bootstrap: [AppComponent]
})
export class AppModule { }
