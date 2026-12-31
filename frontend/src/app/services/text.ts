import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';

export interface CreateTextResponse {
  id: number;
  textPassword: string;
  createdAt: string;
}

export interface ReadTextResponse {
  textContent: string;
  createdAt: string;
}

@Injectable({
  providedIn: 'root',
})
export class TextService {
  private http = inject(HttpClient);
  private apiUrl = environment.apiUrl;

  createText(content: string): Observable<CreateTextResponse> {
    return this.http.post<CreateTextResponse>(this.apiUrl, { textContent: content });
  }

  getTextByPassword(password: string): Observable<ReadTextResponse> {
    return this.http.post<ReadTextResponse>(`${this.apiUrl}/read`, { password });
  }
}