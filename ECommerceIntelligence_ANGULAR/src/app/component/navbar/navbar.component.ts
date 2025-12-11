import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-navbar',
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.css']
})
export class NavbarComponent {

  role: string | null = '';

  constructor(private router: Router) { }

  ngOnInit(): void {
    this.role = localStorage.getItem('role');
  }

  logout() {
    localStorage.clear();   // ✅ Remove token, role, userId
    this.router.navigate(['']);  // ✅ Back to Login
  }
}
