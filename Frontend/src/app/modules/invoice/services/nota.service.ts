import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { NotaFiscal } from '../models/nota.model';

export interface ApiResponse<T> {
  success: boolean;
  data: T;
  errors?: any;
}

@Injectable({ providedIn: 'root' })
export class InvoiceService {
  private apiUrl = 'http://localhost:5002/api/invoices';

  constructor(private http: HttpClient) {}

  getInvoices(): Observable<NotaFiscal[]> {
    return this.http.get<NotaFiscal[]>(this.apiUrl).pipe(
      catchError(this.handleError)
    );
  }

  createInvoice(nota: Partial<NotaFiscal>): Observable<NotaFiscal> {
    return this.http.post<NotaFiscal>(this.apiUrl, nota).pipe(
      catchError(this.handleError)
    );
  }

  printInvoice(id: string): Observable<Blob> {
    return this.http.post(`${this.apiUrl}/${id}/print`, null, { responseType: 'blob' }).pipe(
      catchError((err: HttpErrorResponse) => {
        // 🧩 Se backend retornou JSON dentro de um Blob
        if (err.error instanceof Blob && err.error.type === 'application/json') {
          return new Observable<Blob>((observer) => {
            const reader = new FileReader();
            reader.onload = () => {
              try {
                const json = JSON.parse(reader.result as string);
                const msg = Array.isArray(json)
                  ? json.map((e: any) => e.message).join('; ')
                  : json.message || 'Erro ao gerar PDF.';
                observer.error(new Error(msg));
              } catch {
                observer.error(new Error('Erro desconhecido ao gerar PDF.'));
              }
            };
            reader.readAsText(err.error);
          });
        }

        const msg =
          err.status === 0
            ? 'Não foi possível imprimir / dar baixa na NF. O servidor de faturamento pode estar indisponível.'
            : err.error?.message || 'Erro ao gerar PDF.';
        return throwError(() => new Error(msg));
      })
    );
  }
  
viewInvoice(id: string): Observable<Blob> {
  return this.http.get(`${this.apiUrl}/${id}/view`, { responseType: 'blob' }).pipe(
    catchError((err: HttpErrorResponse) => {
      if (err.error instanceof Blob && err.error.type === 'application/json') {
        return new Observable<Blob>((observer) => {
          const reader = new FileReader();
          reader.onload = () => {
            try {
              const json = JSON.parse(reader.result as string);
              const msg = Array.isArray(json)
                ? json.map((e: any) => e.message).join('; ')
                : json.message || 'Erro ao gerar PDF.';
              observer.error(new Error(msg));
            } catch {
              observer.error(new Error('Erro desconhecido ao gerar PDF.'));
            }
          };
          reader.readAsText(err.error);
        });
      }

      const msg =
        err.status === 0
          ? 'Não foi possível visualizar a NF. O servidor de faturamento pode estar indisponível.'
          : err.error?.message || 'Erro ao gerar PDF.';
      return throwError(() => new Error(msg));
    })
  );
}

  // 🔧 Função única para tratar os erros normais (não-blob)
  private handleError(err: HttpErrorResponse) {
    let message = 'Erro inesperado do servidor.';

    if (err.status === 0) {
      message = 'Não foi possível responder a solicitação. O servidor de faturamento pode estar indisponível.';
    } else if (Array.isArray(err.error) && err.error[0]?.message) {
      // 👇 Propaga o array de erros do backend
      message = err.error.map((e: any) => e.message).join('; ');
    } else if (err.error?.message) {
      message = err.error.message;
    } else if (typeof err.error === 'string') {
      message = err.error;
    }

    return throwError(() => new Error(message));
  }
}
