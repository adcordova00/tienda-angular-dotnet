import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export type Row = Record<string, any>;

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly base = 'http://localhost:5200/api';

  list(endpoint: string): Observable<Row[]> {
    return this.http.get<Row[]>(`${this.base}/${endpoint}`);
  }

  create(endpoint: string, body: Row): Observable<Row> {
    return this.http.post<Row>(`${this.base}/${endpoint}`, body);
  }

  update(endpoint: string, id: number, body: Row): Observable<void> {
    return this.http.put<void>(`${this.base}/${endpoint}/${id}`, body);
  }

  remove(endpoint: string, id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${endpoint}/${id}`);
  }
}
