import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Funcionario } from '../models/empresa.models'; 
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class FuncionarioService {

 
  private apiUrl = `${environment.apiUrl}/funcionario`;

  constructor(private http: HttpClient) { }

  getFuncionarios(): Observable<Funcionario[]> {
    return this.http.get<Funcionario[]>(this.apiUrl);
  }

  adicionar(funcionario: Funcionario, arquivo?: File): Observable<Funcionario> {
    const formData = new FormData();
    formData.append('nome', funcionario.nome);
    formData.append('rg', funcionario.rg);
    formData.append('departamentoId', funcionario.departamentoId.toString());

    if (arquivo) {
      formData.append('foto', arquivo);
    }

    return this.http.post<Funcionario>(this.apiUrl, formData);
  }


  obterPorId(id: number): Observable<Funcionario> {
    return this.http.get<Funcionario>(`${this.apiUrl}/${id}`);
  }


  atualizar(funcionario: Funcionario, arquivo?: File): Observable<any> {
    
    const formData = new FormData();
    formData.append('id', funcionario.id.toString());
    formData.append('nome', funcionario.nome);
    formData.append('rg', funcionario.rg);
    formData.append('departamentoId', funcionario.departamentoId.toString());
    
   
    if (arquivo) {
      formData.append('arquivo', arquivo); 
    } else {
      formData.append('foto', funcionario.foto); 
    }

    return this.http.put(`${this.apiUrl}/${funcionario.id}`, formData);
  }

  remover(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}