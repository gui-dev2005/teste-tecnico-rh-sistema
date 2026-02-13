import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core'; 
import { Departamento } from '../../../models/empresa.models';
import { DepartamentoService } from '../../../services/departamento'; 
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-departamento-lista',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './departamento-lista.html',
  styleUrl: './departamento-lista.css'
})
export class DepartamentoListaComponent implements OnInit {

  listaDepartamentos: Departamento[] = [];
  
  departamentoService = inject(DepartamentoService);
  cd = inject(ChangeDetectorRef); 

  novoNome: string = '';
  novaSigla: string = '';

  ngOnInit(): void {
    this.atualizarLista();
  }

  atualizarLista() {
    this.departamentoService.listarTodos().subscribe({
      next: (dados) => {
        this.listaDepartamentos = dados;
        this.cd.detectChanges(); 
      },
      error: (erro) => console.error('Erro ao buscar departamentos', erro)
    });
  }

  salvar() {
    if (this.novoNome && this.novaSigla) {
      const novoDepto: Departamento = {
        id: 0,
        nome: this.novoNome,
        sigla: this.novaSigla.toUpperCase()
      };

      this.departamentoService.adicionar(novoDepto).subscribe({
        next: () => {
          this.novoNome = '';
          this.novaSigla = '';
          this.atualizarLista();
           
        },
        error: (erro) => {
         
          if (erro.status === 400) {
             alert(erro.error); 
          } else {
             alert('Erro ao salvar departamento. Tente novamente.');
          }
          console.error(erro);
        }
      });

    } else {
      alert('Preencha todos os campos!');
    }
  }

  deletar(id: number) {
    if(confirm("Tem certeza?")) {
      this.departamentoService.remover(id).subscribe(() => {
        this.atualizarLista();
      });
    }
  }
}