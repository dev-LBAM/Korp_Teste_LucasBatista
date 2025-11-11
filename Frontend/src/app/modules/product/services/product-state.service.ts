import { Injectable, signal } from '@angular/core';
import { Product } from './stock.service';

@Injectable({ providedIn: 'root' })
export class ProductStateService {
  private _products = signal<Product[]>([]);

  get products() {
    return this._products;
  }

  // Substitui toda a lista
  setProducts(products: Product[]) {
    this._products.set(products);
  }

  // Adiciona um produto
  addProduct(product: Product) {
    this._products.update(list => [...list, product]);
  }

  // Atualiza um produto existente (por id)
  updateProduct(updated: Product) {
    this._products.update(list =>
      list.map(p => (p.id === updated.id ? updated : p))
    );
  }
}
