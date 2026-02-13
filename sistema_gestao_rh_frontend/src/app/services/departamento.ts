import { Injectable, inject } from '@angular/core'; 
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Departamento } from '../models/empresa.models';

@Injectable({
  providedIn: 'root'
})
export class DepartamentoService {

  
  private apiUrl = 'http://localhost:5030/api/departamento';

  
  constructor(private http: HttpClient) { }

  listarTodos(): Observable<Departamento[]> {
    return this.http.get<Departamento[]>(this.apiUrl);
  }

  obterPorId(id: number): Observable<Departamento> {
    return this.http.get<Departamento>(`${this.apiUrl}/${id}`);
  }

  adicionar(depto: Departamento): Observable<Departamento> {
    
    return this.http.post<Departamento>(this.apiUrl, depto);
  }

  atualizar(depto: Departamento): Observable<any> {
    return this.http.put(`${this.apiUrl}/${depto.id}`, depto);
  }

  remover(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}