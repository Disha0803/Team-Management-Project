import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent {
  loading = false;
  error = '';
  form!: FormGroup; // Declare but don't initialize here

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private router: Router
  ) {
    // ✅ Initialize the form inside the constructor
    this.form = this.fb.group({
      username: ['', Validators.required],
      email: ['', [Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      //confirm: ['', Validators.required]
    });
  }

  submit() {
    if (this.form.invalid) return;
    // if (this.form.value.password !== this.form.value.confirm) {
    //   this.error = 'Passwords do not match';
    //   return;
    // }

    this.loading = true;
    this.error = '';

    const payload = {
      username: this.form.value.username,
      password: this.form.value.password,
      email: this.form.value.email
    };

    this.auth.register(payload).subscribe({
      next: () => this.router.navigate(['/login']),
      error: err => {
        this.error = err?.error?.message || 'Registration failed';
        this.loading = false;
      }
    });
  }
}
