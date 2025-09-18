import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { UsuarioService } from '../../services/usuario';
import { UsuarioDTO, PagedResponse } from '../../models/usuarioDTO';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-usuarios',
  standalone: true,
  imports: [CommonModule, MatTableModule, MatPaginatorModule, MatCardModule, MatButtonModule],
  templateUrl: './usuarios.html',
  styleUrl: './usuarios.css'
})
export class Usuarios implements OnInit {
  displayedColumns: string[] = ['usuId', 'nombre', 'apellido'];
  dataSource: UsuarioDTO[] = [];

  totalRecords = 0;
  pageSize = 5;
  pageIndex = 0;

  @ViewChild(MatPaginator) paginator!: MatPaginator;

  constructor(private usuarioService: UsuarioService) {}

  ngOnInit(): void {
  }

  loadUsuarios(): void {
    const pageNumber = this.pageIndex + 1;
    this.usuarioService.getUsuarios(pageNumber, this.pageSize).subscribe({
      next: (res: PagedResponse<UsuarioDTO[]>) => {
        this.dataSource = res.data;
        this.totalRecords = res.totalRecords;
      },
      error: (err) => console.error('Error al cargar usuarios', err)
    });
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadUsuarios();
  }
}