import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';
import { ENTITIES } from '../../core/entities';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink],
  template: `
    <main class="card">
      <h1>Bienvenido, {{ auth.username() }}</h1>
      <p>Tu sesión fue validada por el backend.</p>
      @for (e of entities; track e.key) {
        <a class="primary" [routerLink]="['/', e.key]">{{ e.title }}</a>
      }
      <div class="logout"><button type="button" (click)="logout()">Cerrar sesión</button></div>
    </main>
  `,
  styles: `
    .card { max-width: 480px; margin: 10vh auto; padding: 2rem; border: 1px solid #ddd; border-radius: 12px; }
    button, .primary { display: inline-block; padding: .6rem 1.2rem; border: 0; border-radius: 6px; color: #fff; cursor: pointer; text-decoration: none; font-size: 1rem; margin: 0 .5rem .5rem 0; }
    button { background: #c62828; }
    .primary { background: #1565c0; }
    .logout { margin-top: 1rem; }
  `,
})
export class DashboardComponent {
  readonly auth = inject(AuthService);
  readonly entities = ENTITIES;
  private readonly router = inject(Router);

  logout(): void {
    this.auth.logout().subscribe(() => this.router.navigate(['/login']));
  }
}