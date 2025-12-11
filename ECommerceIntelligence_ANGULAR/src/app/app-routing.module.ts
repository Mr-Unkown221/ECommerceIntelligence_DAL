import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AuthGuard } from './auth.guard';
import { AuthComponent } from './auth/auth/auth.component';
import { ProductListComponent } from './component/product-lis/product-lis.component';
import { RecommendationComponent } from './component/recommendation/recommendation.component';
import { RoleGuard } from './role.guard';
import { PricingDashboardComponent } from './component/pricing-dashboard/pricing-dashboard.component';
import { ForecastDashboardComponent } from './component/forecast-dashboard/forecast-dashboard.component';

import { AdminOrdersComponent } from './component/admin-orders/admin-orders.component';
import { AdminAllOrdersComponent } from './component/admin-all-orders/admin-all-orders.component'; // ⭐ NEW IMPORT

import { CartComponent } from './component/cart/cart.component';
import { CheckoutComponent } from './component/checkout/checkout.component';

const routes: Routes = [

  { path: '', component: AuthComponent },

  // ✅ CUSTOMER ROUTES
  { path: 'products', component: ProductListComponent, canActivate: [AuthGuard] },
  { path: 'recommendations', component: RecommendationComponent, canActivate: [AuthGuard] },
  { path: 'cart', component: CartComponent, canActivate: [AuthGuard] },
  { path: 'checkout', component: CheckoutComponent, canActivate: [AuthGuard] },

  // ✅ ADMIN ROUTES
  {
    path: 'admin-pricing',
    component: PricingDashboardComponent,
    canActivate: [RoleGuard],
    data: { role: 'Admin' }
  },
  {
    path: 'admin-orders',
    component: AdminOrdersComponent,
    canActivate: [RoleGuard],
    data: { role: 'Admin' }
  },

  // ⭐ NEW ROUTE — ADMIN CAN VIEW ALL ORDERS
  {
    path: 'admin-all-orders',
    component: AdminAllOrdersComponent,
    canActivate: [RoleGuard],
    data: { role: 'Admin' }
  },

  // ✅ INVENTORY MANAGER ROUTE
  {
    path: 'inventory-forecast',
    component: ForecastDashboardComponent,
    canActivate: [RoleGuard],
    data: { role: 'InventoryManager' }
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
