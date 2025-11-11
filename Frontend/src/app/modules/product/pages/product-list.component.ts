import { Component, signal, computed } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule, NgFor, NgIf } from '@angular/common';
import { StockService, Product, ApiResponse } from '../services/stock.service';
import { ProductStateService } from '../services/product-state.service';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [NgFor, NgIf, FormsModule, CommonModule],
  templateUrl: './product-list.component.html'
})
export class ProductListComponent {
  productSearch = signal('');
  loading = signal(false);
  error = signal('');
  listError = signal('');


  Codigo = '';
  Descricao = '';
  Saldo: number | null = null;

  showDescricaoError = signal(false);
  showSaldoError = signal(false);

products = signal<Product[]>([]);

constructor(private stockService: StockService, private productState: ProductStateService) {
  this.products = this.productState.products;
  this.loadProducts();
}


  loadProducts() {
    this.loading.set(true);
    this.error.set('');

    this.stockService.getProducts().subscribe({
      next: (res: ApiResponse<Product[]>) => {
        if (res.success) this.productState.setProducts([...res.data ?? []]);
        else this.error.set('Erro ao carregar produtos.');
        this.loading.set(false);
      },
      error: (err: Error) => {
        this.listError.set(err.message);
        this.loading.set(false);
      }
    });
  }

  get filteredProducts() {
    return computed(() => {
      const search = this.productSearch().toLowerCase();
      return this.products().filter(p =>
        p.codigo.toLowerCase().includes(search) || p.descricao.toLowerCase().includes(search)
      );
    });
  }

  clearDescricaoError() {
    this.showDescricaoError.set(false);
  }

  clearSaldoError() {
    this.showSaldoError.set(false);
  }

  save() {
    this.showDescricaoError.set(false);
    this.showSaldoError.set(false);

    let hasError = false;
    if (!this.Descricao.trim()) {
      this.showDescricaoError.set(true);
      hasError = true;
    }
    if (this.Saldo === null || this.Saldo < 0) {
      this.showSaldoError.set(true);
      hasError = true;
    }
    if (hasError) return;

    this.loading.set(true);
    this.error.set('');

    this.stockService.createProduct({
      codigo: this.Codigo,
      descricao: this.Descricao,
      saldo: this.Saldo!
    }).subscribe({
      next: (produto: Product) => {
        // 🔹 adiciona direto no state global
        this.productState.addProduct(produto);
        this.error.set('')
        this.listError.set('')
        this.Codigo = '';
        this.Descricao = '';
        this.Saldo = null;
        this.loading.set(false);
      },
      error: (err: Error) => {
        this.error.set(err.message);
        this.loading.set(false);
      }
    });
  }
}
