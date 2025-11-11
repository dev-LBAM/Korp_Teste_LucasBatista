import { Component } from '@angular/core';
import { ProductListComponent } from './modules/product/pages/product-list.component';
import { InvoiceListComponent } from './modules/invoice/pages/nota.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [ProductListComponent, InvoiceListComponent],
  template: `
<div class="bg-gray-300 p-6 min-h-screen space-y-3">
  
  <!-- Logo no topo -->
  <div class="flex justify-center mb-2">
    <img src="logo.webp" alt="Logo" class="h-16 object-contain">
  </div>

  <!-- Componente de Produtos -->
  <app-product-list></app-product-list>

  <!-- Componente de Notas -->
  <app-invoice-list></app-invoice-list>
</div>
  `
})
export class App {}
