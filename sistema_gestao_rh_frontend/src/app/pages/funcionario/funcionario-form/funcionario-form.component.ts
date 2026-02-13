import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { FuncionarioService } from '../../../services/funcionario';
import { DepartamentoService } from '../../../services/departamento';
import { Funcionario } from '../../../models/empresa.models';
import { CommonModule } from '@angular/common';


@Component({
  selector: 'app-funcionario-form',
  standalone: true,
  imports: [FormsModule, RouterLink, CommonModule],
  templateUrl: './funcionario-form.html',
  styleUrl: './funcionario-form.css'
})
export class FuncionarioFormComponent implements OnInit {
  
  funcionarioService = inject(FuncionarioService);
  departamentoService = inject(DepartamentoService);
  router = inject(Router);
  route = inject(ActivatedRoute);

  titulo = 'Novo Colaborador';
  modoEdicao = false;
  idDepartamento = 0;
  nomeDepartamento = '';
  isLoading = false; 


  private readonly API_URL = 'http://localhost:5030'; 

  cdr = inject(ChangeDetectorRef);

  arquivoSelecionado: File | undefined;
  isDragging = false;

  funcionario: Funcionario = {
    id: 0,
    nome: '',
    rg: '',
    foto: '', 
    departamentoId: 0,
  };

  ngOnInit() {
    // 1. Pega o ID do Departamento (obrigatório)
    const idDep = this.route.snapshot.paramMap.get('idDepartamento');
    if (idDep) {
      this.idDepartamento = Number(idDep);
      this.funcionario.departamentoId = this.idDepartamento;
      this.carregarNomeDepartamento();
    }

    // 2. Pega o ID do Funcionário (se for Edição)
    const idFunc = this.route.snapshot.paramMap.get('idFuncionario');
    if (idFunc) {
      this.modoEdicao = true;
      this.titulo = 'Editar Colaborador';
      this.carregarFuncionario(Number(idFunc));
    }
  }

  carregarFuncionario(id: number) {
    this.isLoading = true;
    this.funcionarioService.obterPorId(id).subscribe({
      next: (dados: any) => {
        console.log('Dados recebidos do banco:', dados);

        
        this.funcionario.id = dados.id || dados.Id;
        this.funcionario.nome = dados.nome || dados.Nome;
        this.funcionario.rg = dados.rg || dados.Rg;
        this.funcionario.foto = dados.foto || dados.Foto;
        this.funcionario.departamentoId = dados.departamentoId || dados.DepartamentoId;

        this.isLoading = false;

        
        this.cdr.detectChanges(); 
      },
      error: (erro) => {
        console.error('Erro ao carregar funcionário', erro);
        this.isLoading = false;
      }
    });
  }

  carregarNomeDepartamento() {
    this.departamentoService.obterPorId(this.idDepartamento).subscribe({
      next: (dep) => this.nomeDepartamento = dep.nome,
      error: (erro) => console.error('Erro ao carregar departamento', erro)
    });
  }

  
  
  
  getPreviewImagem(): string {
    const foto = this.funcionario.foto;

    if (!foto) return '';

    
    if (foto.startsWith('data:image')) return foto;

   
    if (foto.startsWith('http')) return foto;

    const caminhoTratado = foto.replace(/\\/g, '/'); 
    
    
    const caminhoLimpo = caminhoTratado.startsWith('/') ? caminhoTratado.substring(1) : caminhoTratado;

    return `${this.API_URL}/${caminhoLimpo}`;
  }
  
  // --------------------------------------------------

  onDragOver(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging = true;
  }

  onDragLeave(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging = false;
  }

  onDrop(event: DragEvent) {
    event.preventDefault();
    event.stopPropagation();
    this.isDragging = false;
    
    if (event.dataTransfer && event.dataTransfer.files.length > 0) {
      const file = event.dataTransfer.files[0];
      this.processarArquivo(file);
    }
  }

  onFileSelected(event: any) {
    const file: File = event.target.files[0];
    if (file) {
      this.processarArquivo(file);
    }
  }

  processarArquivo(file: File) {
    if (!file.type.match(/image\/*/)) {
      alert("Apenas imagens são permitidas.");
      return;
    }

    this.arquivoSelecionado = file;

    const reader = new FileReader();
    reader.onload = (e: any) => {
     
      this.funcionario.foto = e.target.result; 
    };
    reader.readAsDataURL(file);
  }

  removerFoto(event: Event) {
    event.stopPropagation();
    this.funcionario.foto = '';
    this.arquivoSelecionado = undefined;
  }

  salvar() {
    // BLINDAGEM: Se tem ID válido maior que 0, É EDIÇÃO. Ponto final.
    const idValido = this.funcionario.id && this.funcionario.id > 0;

    if (idValido) {
      // É EDIÇÃO (PUT)
      this.funcionarioService.atualizar(this.funcionario, this.arquivoSelecionado).subscribe({
        next: () => {
          alert('Funcionário atualizado com sucesso!');
          this.voltar();
        },
        error: (err) => {
          console.error('Erro ao atualizar:', err);
          alert('Erro ao atualizar. Verifique se o RG já existe.');
        }
      });
    } else {
      // É CADASTRO (POST)
      this.funcionarioService.adicionar(this.funcionario, this.arquivoSelecionado).subscribe({
        next: () => {
          alert('Cadastrado com sucesso!');
          this.voltar();
        },
        error: (erro) => {
          console.error(erro);
          alert('Erro ao salvar.');
        }
      });
    }
  }

  voltar() {
    this.router.navigate(['/departamentos', this.idDepartamento, 'funcionarios']);
  }
}