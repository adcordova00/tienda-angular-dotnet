import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ENTITIES } from './core/entities';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <header>
      <h1>Tienda</h1>
      <nav>
        @for (e of entities; track e.key) {
          <a [routerLink]="['/', e.key]" routerLinkActive="active">{{ e.title }}</a>
        }
      </nav>
    </header>
    <main><router-outlet /></main>
  `,
  styles: `
    header { background: #0f172a; color: #fff; padding: .8rem 1.5rem; display: flex; align-items: center; gap: 2rem; flex-wrap: wrap; }
    h1 { margin: 0; font-size: 1.3rem; }
    nav { display: flex; gap: 1rem; }
    a { color: #cbd5e1; text-decoration: none; padding: .3rem .1rem; }
    a.active { color: #fff; border-bottom: 2px solid #60a5fa; }
    main { padding: 1.5rem; max-width: 1100px; margin: 0 auto; }
  `,
})
export class AppComponent {
  readonly entities = ENTITIES;
}
