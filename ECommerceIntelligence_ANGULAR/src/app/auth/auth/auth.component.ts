import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';


@Component({
  selector: 'app-auth',
  templateUrl: './auth.component.html',
  styleUrls: ['./auth.component.css']
})
export class AuthComponent {

  email: string = '';
  password: string = '';
  message: string = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) { }

  login() {
    const data = {
      email: this.email,
      password: this.password
    };

    this.authService.login(data).subscribe({
      next: (res: any) => {
        localStorage.setItem('token', res.token);
        localStorage.setItem('role', res.role);
        localStorage.setItem('userId', res.userId);

        if (res.role === 'Admin') {
          this.router.navigate(['/admin-all-orders']);
        }
        else if (res.role === 'InventoryManager') {
          this.router.navigate(['/inventory-forecast']);
        }
        else if (res.role === 'Customer') {
          this.router.navigate(['/recommendations']);   // ✅ Go to Recommendations first
        }

      },
      error: () => {
        this.message = 'Invalid Email or Password';
      }
    });
  }
}
