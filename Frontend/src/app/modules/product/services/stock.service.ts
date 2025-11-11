import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

export interface Product {
  id: string;
  codigo: string;
  descricao: string;
  saldo: number;
}

export interface ApiResponse<T> {
  success: boolean;
  data: T;
  errors?: any;
}

@Injectable({ providedIn: 'root' })
export class StockService {
  private apiUrl = 'http://localhost:5001/api/products';

  constructor(private http: HttpClient) {}

  getProducts(): Observable<ApiResponse<Product[]>> {
    return this.http.get<ApiResponse<Product[]>>(this.apiUrl).pipe(
      catchError((err) => {
        let message = 'Não foi possível carregar os produtos. O servidor de estoque pode estar indisponível.';
        if (err.status === 0) {
          message = 'Não foi possível carregar os produtos. O servidor de estoque pode estar indisponível.';
        } else if (err.error?.message) {
          message = err.error.message;
        } else if (Array.isArray(err.error) && err.error.length > 0 && err.error[0].message) {
          message = err.error.map((e: any) => e.message).join('; ');
        }
        return throwError(() => new Error(message));
      })
    );
  }

  createProduct(product: Partial<Product>): Observable<Product> {
    return this.http.post<Product>(this.apiUrl, product).pipe(
      catchError((err) => {
        let message = 'Erro ao criar produto.';
        if (err.status === 0) message = 'Não foi possível criar um produto. O servidor de estoque pode estar indisponível.';
        else if (err.error?.message) message = err.error.message;
        else if (Array.isArray(err.error) && err.error.length > 0 && err.error[0].message) {
          message = err.error.map((e: any) => e.message).join('; ');
        } else if (typeof err.error === 'string') {
          message = err.error;
        }
        return throwError(() => new Error(message));
      })
    );
  }
}
