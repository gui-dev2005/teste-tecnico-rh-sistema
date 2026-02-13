import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FuncionarioService } from '../../../services/funcionario'; 
import { DepartamentoService } from '../../../services/departamento';
import { Funcionario, Departamento } from '../../../models/empresa.models';

@Component({
  selector: 'app-funcionario-lista',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './funcionario-lista.html',
  styleUrl: './funcionario-lista.css',
})
export class FuncionarioListaComponent implements OnInit {

  private route = inject(ActivatedRoute);
  private funcionarioService = inject(FuncionarioService);
  private departamentoService = inject(DepartamentoService);
  private cd = inject(ChangeDetectorRef);

  private readonly API_URL = 'http://localhost:5030'; 

  listaFuncionarios: Funcionario[] = [];
  departamentoAtual?: Departamento;
  idDepartamento: number = 0;

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('idDepartamento');
    if (idParam) {
      this.idDepartamento = Number(idParam);
      this.carregarDados();
    }
  }

  carregarDados() {
    this.departamentoService.obterPorId(this.idDepartamento).subscribe(depto => {
        this.departamentoAtual = depto;
        this.cd.detectChanges();
    });

    this.funcionarioService.getFuncionarios().subscribe({
      next: (dados) => {
        this.listaFuncionarios = dados.filter((f: any) => {
  
            const idVindoDoBanco = f.departamentoId || f.DepartamentoId || f.departamentoID;
            return idVindoDoBanco == this.idDepartamento;
        });
        
        console.log("Funcionários carregados:", this.listaFuncionarios);
        this.cd.detectChanges();
      },
      error: (err) => console.error("Erro ao buscar funcionários:", err)
    });
  }

  deletar(id: number) {
    if (confirm('Tem certeza que deseja remover este funcionário?')) {
      this.funcionarioService.remover(id).subscribe(() => {
          this.carregarDados();
      });
    }
  }

  

  montarUrlImagem(foto: string | undefined): string {
    
    if (!foto) return 'https://i.pravatar.cc/150?u=sem-foto';

   
    if (foto.startsWith('http') || foto.startsWith('data:')) {
      return foto;
    }

    let caminhoTratado = foto.replace(/\\/g, '/');

    
    if (caminhoTratado.startsWith('/')) {
        caminhoTratado = caminhoTratado.substring(1);
    }

    return `${this.API_URL}/${caminhoTratado}`;
  }

  
  tratarErroImagem(event: any) {
    event.target.src = 'https://i.pravatar.cc/150?u=erro-carregamento';
  }
}