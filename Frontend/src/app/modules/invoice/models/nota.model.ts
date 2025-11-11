export interface NotaItem {
  id?: string;
  produtoId?: string;
  codigoProduto?: string;
  descricaoProduto?: string;
  quantidade: number;
}

export interface NotaFiscal {
  id: string;
  numeracao: string;
  status: 'Aberta' | 'Fechada';
  itens: NotaItem[];
  createdAt: string;
  impresso: boolean;
}