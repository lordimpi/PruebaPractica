import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { UsuarioService } from '../../services/usuario';
import { UsuarioDTO, PagedResponse } from '../../models/usuarioDTO';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-usuarios',
  standalone: true,
  imports: [CommonModule, MatTableModule, MatPaginatorModule, MatCardModule, MatButtonModule, MatProgressSpinnerModule],
  templateUrl: './usuarios.html',
  styleUrl: './usuarios.css'
})
export class Usuarios implements OnInit {
  displayedColumns: string[] = ['usuId', 'nombre', 'apellido'];
  dataSource: UsuarioDTO[] = [];

  totalRecords = 0;
  pageSize = 5;
  pageIndex = 0;
  isLoading = false;

  @ViewChild(MatPaginator) paginator!: MatPaginator;

  constructor(private usuarioService: UsuarioService) { }

  ngOnInit(): void {
  }

  loadUsuarios(showSpinner: boolean = false): void {
    if (showSpinner) {
      this.isLoading = true;
    }

    const pageNumber = this.pageIndex + 1;
    this.usuarioService.getUsuarios(pageNumber, this.pageSize).subscribe({
      next: (res: PagedResponse<UsuarioDTO[]>) => {
        this.dataSource = res.data;
        this.totalRecords = res.totalRecords;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Error al cargar usuarios', err);
        this.isLoading = false;
      }
    });
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadUsuarios();
  }
}