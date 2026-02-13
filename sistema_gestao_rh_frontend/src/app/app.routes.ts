import { Routes } from '@angular/router';
import { DepartamentoListaComponent } from './pages/departamento/departamento-lista/departamento-lista.component';
import { DepartamentoFormComponent } from './pages/departamento/departamento-form/departamento-form.component';
import { FuncionarioListaComponent } from './pages/funcionario/funcionario-lista/funcionario-lista.component';
import { FuncionarioFormComponent } from './pages/funcionario/funcionario-form/funcionario-form.component';

export const routes: Routes = [
  { path: '', redirectTo: 'departamentos', pathMatch: 'full' },
  
  // Departamentos
  { path: 'departamentos', component: DepartamentoListaComponent },
  { path: 'departamentos/novo', component: DepartamentoFormComponent },
  { path: 'departamentos/editar/:id', component: DepartamentoFormComponent },

  // Funcionários
  { path: 'departamentos/:idDepartamento/funcionarios', component: FuncionarioListaComponent },
  { path: 'departamentos/:idDepartamento/funcionarios/novo', component: FuncionarioFormComponent },
  { path: 'departamentos/:idDepartamento/funcionarios/editar/:idFuncionario', component: FuncionarioFormComponent },
];