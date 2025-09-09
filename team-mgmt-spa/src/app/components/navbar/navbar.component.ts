import { Component, OnInit } from '@angular/core';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CommonModule } from '@angular/common';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.css'
})
export class NavbarComponent implements OnInit {
  isAuth$!: Observable<boolean>;

  constructor(public auth: AuthService, private router: Router) {}

  ngOnInit(): void {
    this.isAuth$ = this.auth.isAuthenticated$;
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
