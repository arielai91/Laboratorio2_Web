import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { SoapService, Producto, TipoProducto } from './soap.service';

@Component({
  selector: 'app-root',
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  tipos: TipoProducto[] = [];
  productos: Producto[] = [];

  tipoForm: TipoProducto = { id: 0, tipo: '' };
  productoForm: Producto = { id: 0, idTipo: 0, descripcion: '', valor: 0, costo: 0 };

  status = '';

  constructor(private soap: SoapService) {}

  ngOnInit(): void {
    this.reload();
  }

  reload(): void {
    forkJoin({
      tipos: this.soap.listTipos(),
      productos: this.soap.listProductos()
    }).subscribe({
      next: ({ tipos, productos }) => {
        this.tipos = tipos;
        this.productos = productos;
      },
      error: (err) => {
        this.status = `Error cargando datos: ${err?.message ?? err}`;
      }
    });
  }

  saveTipo(): void {
    const request = this.tipoForm.id > 0
      ? this.soap.updateTipo(this.tipoForm)
      : this.soap.createTipo(this.tipoForm);

    request.subscribe({
      next: () => {
        this.tipoForm = { id: 0, tipo: '' };
        this.reload();
      },
      error: (err) => {
        this.status = `Error guardando tipo: ${err?.message ?? err}`;
      }
    });
  }

  editTipo(tipo: TipoProducto): void {
    this.tipoForm = { ...tipo };
  }

  deleteTipo(id: number): void {
    this.soap.deleteTipo(id).subscribe({
      next: () => this.reload(),
      error: (err) => {
        this.status = `Error eliminando tipo: ${err?.message ?? err}`;
      }
    });
  }

  saveProducto(): void {
    const request = this.productoForm.id > 0
      ? this.soap.updateProducto(this.productoForm)
      : this.soap.createProducto(this.productoForm);

    request.subscribe({
      next: () => {
        this.productoForm = { id: 0, idTipo: 0, descripcion: '', valor: 0, costo: 0 };
        this.reload();
      },
      error: (err) => {
        this.status = `Error guardando producto: ${err?.message ?? err}`;
      }
    });
  }

  editProducto(producto: Producto): void {
    this.productoForm = { ...producto };
  }

  deleteProducto(id: number): void {
    this.soap.deleteProducto(id).subscribe({
      next: () => this.reload(),
      error: (err) => {
        this.status = `Error eliminando producto: ${err?.message ?? err}`;
      }
    });
  }
}
