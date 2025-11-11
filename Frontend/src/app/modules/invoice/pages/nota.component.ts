import { Component, signal, computed, HostListener } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule, NgFor, NgIf } from '@angular/common';
import { InvoiceService } from '../services/nota.service';
import { StockService, Product } from '../../product/services/stock.service';
import { ProductStateService } from '../../product/services/product-state.service';
import { NotaFiscal, NotaItem } from '../models/nota.model';

@Component({
  selector: 'app-invoice-list',
  standalone: true,
  imports: [NgFor, NgIf, FormsModule, CommonModule],
  templateUrl: './nota.component.html'
})
export class InvoiceListComponent {
  itens = signal<NotaItem[]>([]);
  loading = signal(false);
  formError = signal('');
  listError = signal('');
  itemError = signal('');
  productError = signal('');
  quantityError = signal('');
  productSearch = signal('');
  invoiceSearch = signal('');
  dropdownOpen = signal(false);

  notaNumeracao = '';
  selectedProductId = '';
  selectedQuantity: number | null = null;
  invoices = signal<NotaFiscal[]>([]);

  constructor(
    private invoiceService: InvoiceService,
    private stockService: StockService,
    private productState: ProductStateService
  ) {
    this.loadInvoices();
  }

  // ✅ sinal direto do state global
  get products() {
    return this.productState.products;
  }

  filteredProducts = computed(() =>
    this.products().filter(p =>
      p.descricao.toLowerCase().includes(this.productSearch().toLowerCase()) ||
      (p.codigo ?? '').toLowerCase().includes(this.productSearch().toLowerCase())
    )
  );

  filteredInvoices = computed(() =>
    this.invoices().filter(nota =>
      nota.numeracao.toLowerCase().includes(this.invoiceSearch().toLowerCase())
    )
  );

  addItem() {
    const selectedProduct = this.products().find(p => p.id === this.selectedProductId);
    if (!selectedProduct) this.productError.set('Selecione um produto válido.');
    if (!this.selectedQuantity || this.selectedQuantity <= 0) this.quantityError.set('Informe uma quantidade válida.');
    if (this.productError() || this.quantityError()) return;

    const itensAtuais = [...this.itens()];
    const existente = itensAtuais.find(i => i.produtoId === selectedProduct!.id);
    if (existente) existente.quantidade += this.selectedQuantity!;
    else itensAtuais.push({
      produtoId: selectedProduct!.id,
      codigoProduto: selectedProduct!.codigo,
      descricaoProduto: selectedProduct!.descricao,
      quantidade: this.selectedQuantity!
    });

    this.itens.set(itensAtuais);
    this.itemError.set('');
    this.selectedProductId = '';
    this.selectedQuantity = null;
    this.productSearch.set('');
    this.dropdownOpen.set(false);
  }

  removeItem(index: number) {
    const list = [...this.itens()];
    list.splice(index, 1);
    this.itens.set(list);
  }

  save() {
    if (this.itens().length === 0) {
      this.itemError.set('Adicione pelo menos um item à nota.');
      return;
    }

    this.loading.set(true);
    this.formError.set('');

    this.invoiceService.createInvoice({
      numeracao: this.notaNumeracao,
      itens: this.itens()
    }).subscribe({
      next: () => {
        this.notaNumeracao = '';
        this.itens.set([]);
        this.loadInvoices();
        this.reloadProducts(); // 🔹 atualiza produtos globais
        this.loading.set(false);
      },
      error: (err) => {
        this.itemError.set(err.message ?? 'Erro ao criar nota.');
        this.loading.set(false);
      }
    });
  }

  print(nota: NotaFiscal) {
    if (nota.status !== 'Aberta') return;

    this.invoiceService.printInvoice(nota.id).subscribe({
      next: (blob: Blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `nota-${nota.numeracao}.pdf`;
        a.click();
        window.URL.revokeObjectURL(url);

        // 🔹 atualiza produtos e lista de notas
        this.reloadProducts();
        this.loadInvoices();
      },
      error: (err) => {
        this.listError.set(err.message ?? 'Erro ao imprimir nota.');
      }
    });
  }

  view(nota: NotaFiscal) {
    this.invoiceService.viewInvoice(nota.id).subscribe({
      next: (blob: Blob) => {
        const a = document.createElement('a');
        const url = window.URL.createObjectURL(blob);
        a.href = url;
        a.download = `nota-${nota.numeracao}.pdf`;
        a.click();
        window.URL.revokeObjectURL(url);
      },
      error: (err) => {
        this.listError.set(err.message ?? 'Erro ao visualizar nota.');
      }
    });
  }

  private reloadProducts() {
    this.stockService.getProducts().subscribe(res => {
      if (res.success) this.productState.setProducts([...res.data ?? []]);
    });
  }

  selectProduct(p: Product) {
    this.selectedProductId = p.id;
    this.productSearch.set(`${p.codigo} - ${p.descricao}`);
    this.dropdownOpen.set(false);
    this.productError.set('');
  }

  clearProductError() {
    this.productError.set('');
  }

  clearQuantityError() {
    this.quantityError.set('');
  }

  loadInvoices() {
    this.invoiceService.getInvoices().subscribe({
      next: res => this.invoices.set(res),
      error: err => console.error(err)
    });
  }

  onFocusProductInput() {
    this.stockService.getProducts().subscribe(res => {
      if (res.success) this.productState.setProducts([...res.data ?? []]);
      this.dropdownOpen.set(true);
    });
  }

  @HostListener('document:click', ['$event.target'])
  onClickOutside(target: any) {
    if (!target.closest('.product-dropdown-container')) {
      this.dropdownOpen.set(false);
    }
  }

  onInputProductSearch(event: Event) {
    const value = (event.target as HTMLInputElement).value;
    this.productSearch.set(value);
    this.clearProductError();
    this.dropdownOpen.set(true);

    if (!value) this.selectedProductId = '';
  }
}
