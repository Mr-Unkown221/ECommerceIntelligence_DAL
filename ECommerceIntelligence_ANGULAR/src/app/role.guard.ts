import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class RoleGuard implements CanActivate {

  constructor(private router: Router) { }

  canActivate(route: ActivatedRouteSnapshot): boolean {

    const expectedRole = route.data['role'];
    const userRole = localStorage.getItem('role');

    if (userRole === expectedRole) {
      return true;   // ✅ Correct role
    }
    else {
      alert('Access Denied!');
      this.router.navigate(['']);
      return false;
    }
  }
}
