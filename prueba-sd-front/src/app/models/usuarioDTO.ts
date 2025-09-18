export interface UsuarioDTO {
  usuId: number;
  nombre: string;
  apellido: string;
}

export interface PagedResponse<T> {
  success: boolean;
  message: string;
  statusCode: number;
  data: T;
  pageNumber: number;
  pageSize: number;
  totalRecords: number;
  totalPages: number;
}