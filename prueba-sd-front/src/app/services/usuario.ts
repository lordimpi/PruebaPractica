import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PagedResponse, UsuarioDTO } from '../models/usuarioDTO';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class UsuarioService {
  private apiUrl = `${environment.apiUrl}/usuarios`;

  constructor(private http: HttpClient) {}

  getUsuarios(pageNumber: number = 1, pageSize: number = 10): Observable<PagedResponse<UsuarioDTO[]>> {
    let response = this.http.get<PagedResponse<UsuarioDTO[]>>(
      `${this.apiUrl}?pageNumber=${pageNumber}&pageSize=${pageSize}`
    );
    return response;
  }
}
