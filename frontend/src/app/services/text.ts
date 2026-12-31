import { HttpClient } from '@angular/common/http';
import { Injectable, Service, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface TextResponse
{
    id: Number,
    textPassword: string,
    CreatedAt: string,
    textContent: string
}

@Injectable({
    providedIn: 'root',
})
export class TextService
{
    private http = inject(HttpClient);
    private apiUrl = 'https://localhost:7230/api/text';

    createText(content: string): Observable<TextResponse>
    {
        return this.http.post<TextResponse>(this.apiUrl, { textContent: content });
    }

    getTextByPassword(password: string): Observable<TextResponse> {
    return this.http.post<TextResponse>(`${this.apiUrl}/read`, {password});
}


}