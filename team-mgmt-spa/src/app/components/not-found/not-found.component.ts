import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-not-found',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="container text-center mt-5">
      <h2>404 — Page not found</h2>
      <p>The page you requested does not exist.</p>
      <a routerLink="/" class="btn btn-secondary">Go home</a>
    </div>
  `
})
export class NotFoundComponent {}
