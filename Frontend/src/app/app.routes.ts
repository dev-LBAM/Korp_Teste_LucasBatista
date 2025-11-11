import { Routes } from '@angular/router';
import { ProductListComponent } from './modules/product/pages/product-list.component';
import { InvoiceListComponent } from './modules/invoice/pages/nota.component';

export const routes: Routes = [
  { path: '', redirectTo: 'products', pathMatch: 'full' },
  { path: 'products', component: ProductListComponent },
  { path: 'invoices', component: InvoiceListComponent },
];
