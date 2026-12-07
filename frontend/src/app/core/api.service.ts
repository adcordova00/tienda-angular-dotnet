import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from './api.config';

export type Row = Record<string, any>;

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);

  list(endpoint: string): Observable<Row[]> {
    return this.http.get<Row[]>(`${API_URL}/${endpoint}`);
  }

  create(endpoint: string, body: Row): Observable<Row> {
    return this.http.post<Row>(`${API_URL}/${endpoint}`, body);
  }

  update(endpoint: string, id: number, body: Row): Observable<void> {
    return this.http.put<void>(`${API_URL}/${endpoint}/${id}`, body);
  }

  remove(endpoint: string, id: number): Observable<void> {
    return this.http.delete<void>(`${API_URL}/${endpoint}/${id}`);
  }
}