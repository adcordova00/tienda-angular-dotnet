import { Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink, RouterLinkActive } from '@angular/router';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { toSignal } from '@angular/core/rxjs-interop';
import { map, Observable } from 'rxjs';
import { ApiService, Row } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { ENTITIES, EntityConfig, Field } from '../../core/entities';

@Component({
  selector: 'app-crud',
  imports: [ReactiveFormsModule, RouterLink, RouterLinkActive],
  templateUrl: './crud.component.html',
  styleUrl: './crud.component.css',
})
export class CrudComponent {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  readonly auth = inject(AuthService);
  readonly entities = ENTITIES;
  readonly exito = signal('');

  private readonly key = toSignal(this.route.paramMap.pipe(map(p => p.get('entity') ?? 'categorias')), { initialValue: 'categorias' });

  readonly config = computed<EntityConfig>(() => ENTITIES.find(e => e.key === this.key()) ?? ENTITIES[0]);
  readonly formFields = computed(() => this.config().fields.filter(f => f.inForm !== false));
  readonly rows = signal<Row[]>([]);
  readonly options = signal<Record<string, Row[]>>({});
  readonly editingId = signal<number | null>(null);
  readonly error = signal('');
  form = new FormGroup<Record<string, FormControl>>({});

  constructor() {
    this.route.paramMap.subscribe(() => this.load());
  }

  logout(): void {
    this.auth.logout().subscribe(() => this.router.navigate(['/login']));
  }

  invalido(name: string): boolean {
    const c = this.form.controls[name];
    return !!c && c.invalid && c.touched;
  }

  private load() {
    const cfg = this.config();
    this.error.set('');
    this.exito.set('');
    this.buildForm(cfg);
    this.api.list(cfg.endpoint).subscribe({ next: r => this.rows.set(r), error: e => this.fail(e) });
    for (const f of cfg.fields.filter(x => x.type === 'ref')) {
      this.api.list(f.ref!.entity).subscribe(r => this.options.update(o => ({ ...o, [f.name]: r })));
    }
  }

  private buildForm(cfg: EntityConfig) {
    const controls: Record<string, FormControl> = {};
    for (const f of cfg.fields.filter(x => x.inForm !== false)) {
      controls[f.name] = new FormControl(this.defaultValue(f), f.required ? Validators.required : []);
    }
    this.form = new FormGroup(controls);
    this.editingId.set(null);
  }

  private defaultValue(f: Field): any {
    if (f.type === 'bool') return true;
    if (f.type === 'date') return new Date().toISOString().slice(0, 10);
    return f.type === 'number' || f.type === 'ref' ? null : '';
  }

  shown(row: Row, f: Field): string {
    if (f.type === 'ref') return row[f.ref!.shown] ?? row[f.name];
    if (f.type === 'bool') return row[f.name] ? 'Sí' : 'No';
    return row[f.name] ?? '';
  }

  edit(row: Row) {
    this.editingId.set(row['id']);
    this.form.reset(Object.fromEntries(this.formFields().map(f => [f.name, f.type === 'bool' ? !!row[f.name] : row[f.name]])));
  }

  cancel() {
    this.buildForm(this.config());
  }

  save() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const cfg = this.config();
    const body: Row = { id: this.editingId() ?? 0 };
    for (const f of this.formFields()) {
      const v = this.form.value[f.name];
      body[f.name] = f.type === 'bool' ? (v ? 1 : 0) : f.type === 'ref' ? Number(v) : v;
    }
    const id = this.editingId();
    const req: Observable<unknown> = id === null ? this.api.create(cfg.endpoint, body) : this.api.update(cfg.endpoint, id, body);
    req.subscribe({ next: () => { this.cancel(); this.load(); this.exito.set(id === null ? 'Registro guardado.' : 'Registro actualizado.'); }, error: e => this.fail(e) });
  }

  remove(row: Row) {
    if (!confirm('¿Eliminar este registro?')) return;
    this.api.remove(this.config().endpoint, row['id']).subscribe({ next: () => this.load(), error: e => this.fail(e) });
  }

  private fail(e: any) {
    this.error.set(e?.error?.error ?? (e?.status === 0 ? 'No se pudo conectar con el backend.' : 'La solicitud falló. Revisa los datos.'));
  }
}
