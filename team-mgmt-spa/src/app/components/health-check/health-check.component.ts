// src/app/components/health-check/health-check.component.ts
import { Component, Input, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { HealthService, HealthCheckRequest, HealthCheckResult } from '../../services/health.service';
import { TokenService } from '../../services/token.service'; // adjust path if needed
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-health-check',
  imports: [CommonModule, ReactiveFormsModule],
  standalone: true,
  templateUrl: './health-check.component.html',
  styleUrls: ['./health-check.component.css']
})
export class HealthCheckComponent implements OnInit {
  @Input() player: any | null = null;

  form: FormGroup;
  loading = false;
  error: string | null = null;
  result: HealthCheckResult | null = null;

  constructor(
    private fb: FormBuilder,
    private hs: HealthService,
    private tokenService: TokenService // use this to attach JWT if you don't have an interceptor
  ) {
    // initialize the reactive form here to avoid "used before initialization" TS error
    this.form = this.fb.group({
      name: ['', Validators.required],
      age: [10, [Validators.required, Validators.min(3), Validators.max(25)]],
      heightCm: [140, Validators.required],
      weightKg: [35, Validators.required],
      attendanceLast30Days: [8, [Validators.required, Validators.min(0), Validators.max(30)]],
      fatigueLevel: [0, [Validators.required, Validators.min(0), Validators.max(5)]],
      dietQuality: ['moderate', Validators.required],
      reportsDizziness: [false],
      reportsPaleness: [false],
      notes: ['']
    });
  }

  ngOnInit(): void {
    if (this.player) {
      // safe patch — only set values present on player
      this.form.patchValue({
        name: this.player.name ?? '',
        age: this.player.age ?? 10,
        heightCm: this.player.heightCm ?? 140,
        weightKg: this.player.weightKg ?? 35,
        attendanceLast30Days: this.player.attendanceLast30Days ?? 8,
        dietQuality: this.player.dietQuality ?? 'moderate'
      });
    }
  }

  submit(): void {
  this.error = null;
  this.result = null;

  if (this.form.invalid) {
    this.error = 'Please fill required fields correctly.';
    return;
  }

  this.loading = true;

  // Debug: show form controls and raw values
  console.table(this.form.controls);
  const raw = this.form.getRawValue();
  console.log('DEBUG form raw value:', raw);

  // Build a clean payload and coerce booleans so false gets sent
  const payload: HealthCheckRequest = {
    playerId: this.player?.id,
    name: raw.name ?? '',
    age: Number(raw.age ?? 0),
    heightCm: Number(raw.heightCm ?? 0),
    weightKg: Number(raw.weightKg ?? 0),
    attendanceLast30Days: Number(raw.attendanceLast30Days ?? 0),
    fatigueLevel: Number(raw.fatigueLevel ?? 0),
    dietQuality: raw.dietQuality ?? 'moderate',
    reportsDizziness: raw.reportsDizziness,
    reportsPaleness: raw.reportsPaleness,
    notes: raw.notes ?? ''
  };

  console.log('DEBUG payload to send:', payload);

  // Token may be null — normalize to undefined
  const token = this.tokenService?.getAccessToken?.() ?? undefined;

  this.hs.checkHealth(payload, token).subscribe({
    next: (res) => {
      this.result = res;
      this.loading = false;
    },
    error: (err) => {
      console.error('Health check failed - full error object:', err);

      if (err?.status === 0) {
        this.error = 'Network error / CORS or server is not reachable.';
      } else if (err?.status === 401) {
        this.error = 'Unauthorized — please log in.';
      } else if (err?.status === 403) {
        this.error = 'Forbidden — your account may lack permissions.';
      } else if (err?.status >= 500) {
        this.error = 'Server error. Try again or check server logs.';
      } else {
        // show server-provided message if any
        this.error = err?.error?.message ?? err?.error ?? err?.message ?? 'Unknown error';
      }

      this.loading = false;
    }
  });
}



   


  getConfidencePct(): string {
    if (!this.result?.scores || this.result.scores.length === 0 || this.result.predictedLabel == null) return '';
    const scores = this.result.scores;
    const total = scores.reduce((a, b) => a + b, 0) || 1;
    const idx = this.result.predictedLabel; // expected 0..n-1
    if (idx < 0 || idx >= scores.length) return '';
    const pct = Math.round((scores[idx] / total) * 100);
    return `${pct}%`;
  }
}
