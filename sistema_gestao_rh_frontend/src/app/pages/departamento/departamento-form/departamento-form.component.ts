import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { DepartamentoService } from '../../../services/departamento'; 
import { Departamento } from '../../../models/empresa.models';

@Component({
  selector: 'app-departamento-form',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './departamento-form.html',
  styleUrl: './departamento-form.css'
})
export class DepartamentoFormComponent implements OnInit {
  
  service = inject(DepartamentoService);
  router = inject(Router);
  route = inject(ActivatedRoute);

  departamento: Departamento = {
    id: 0,
    nome: '',
    sigla: ''
  };

  titulo = 'Novo Departamento';
  modoEdicao = false;

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');
    
    if (id) {
      this.modoEdicao = true;
      this.titulo = 'Editar Departamento';
      
      
      this.service.obterPorId(Number(id)).subscribe({
        next: (deptoEncontrado) => {
          this.departamento = deptoEncontrado;
        },
        error: (erro) => console.error('Erro ao carregar departamento', erro)
      });
    }
  }

  salvar() {
    if (this.modoEdicao) {
      
      this.service.atualizar(this.departamento).subscribe(() => {
        this.router.navigate(['/departamentos']);
      });
    } else {
     
      this.service.adicionar(this.departamento).subscribe(() => {
        this.router.navigate(['/departamentos']);
      });
    }
  }
}