
export interface Departamento {
  id: number;
  nome: string;
  sigla: string;
}

export interface Funcionario {
  id: number;
  nome: string;
  foto: string;
  rg: string;
  departamentoId: number;
}