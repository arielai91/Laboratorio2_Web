import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';

export interface TipoProducto {
  id: number;
  tipo: string;
}

export interface Producto {
  id: number;
  idTipo: number;
  descripcion: string;
  valor: number;
  costo: number;
}

@Injectable({ providedIn: 'root' })
export class SoapService {
  private url = 'http://localhost:5122/soap.svc';

  constructor(private http: HttpClient) {}

  listTipos(): Observable<TipoProducto[]> {
    return this.postSoap('ListTipos', '<tem:ListTipos />').pipe(
      map((xml) => this.parseTipos(xml))
    );
  }

  getTipo(id: number): Observable<TipoProducto | null> {
    return this.postSoap('GetTipo', `<tem:GetTipo><tem:id>${id}</tem:id></tem:GetTipo>`).pipe(
      map((xml) => this.parseSingleTipo(xml))
    );
  }

  createTipo(tipo: TipoProducto): Observable<TipoProducto | null> {
    const body = `
      <tem:CreateTipo>
        <tem:tipo>
          <tem:Id>${tipo.id}</tem:Id>
          <tem:Tipo>${this.escapeXml(tipo.tipo)}</tem:Tipo>
        </tem:tipo>
      </tem:CreateTipo>`;
    return this.postSoap('CreateTipo', body).pipe(map((xml) => this.parseSingleTipo(xml)));
  }

  updateTipo(tipo: TipoProducto): Observable<TipoProducto | null> {
    const body = `
      <tem:UpdateTipo>
        <tem:tipo>
          <tem:Id>${tipo.id}</tem:Id>
          <tem:Tipo>${this.escapeXml(tipo.tipo)}</tem:Tipo>
        </tem:tipo>
      </tem:UpdateTipo>`;
    return this.postSoap('UpdateTipo', body).pipe(map((xml) => this.parseSingleTipo(xml)));
  }

  deleteTipo(id: number): Observable<boolean> {
    return this.postSoap('DeleteTipo', `<tem:DeleteTipo><tem:id>${id}</tem:id></tem:DeleteTipo>`).pipe(
      map((xml) => this.parseBool(xml, 'DeleteTipoResult'))
    );
  }

  listProductos(): Observable<Producto[]> {
    return this.postSoap('ListProductos', '<tem:ListProductos />').pipe(
      map((xml) => this.parseProductos(xml))
    );
  }

  getProducto(id: number): Observable<Producto | null> {
    return this.postSoap('GetProducto', `<tem:GetProducto><tem:id>${id}</tem:id></tem:GetProducto>`).pipe(
      map((xml) => this.parseSingleProducto(xml))
    );
  }

  createProducto(producto: Producto): Observable<Producto | null> {
    const body = `
      <tem:CreateProducto>
        <tem:producto>
          <tem:Id>${producto.id}</tem:Id>
          <tem:IdTipo>${producto.idTipo}</tem:IdTipo>
          <tem:Descripcion>${this.escapeXml(producto.descripcion)}</tem:Descripcion>
          <tem:Valor>${producto.valor}</tem:Valor>
          <tem:Costo>${producto.costo}</tem:Costo>
        </tem:producto>
      </tem:CreateProducto>`;
    return this.postSoap('CreateProducto', body).pipe(map((xml) => this.parseSingleProducto(xml)));
  }

  updateProducto(producto: Producto): Observable<Producto | null> {
    const body = `
      <tem:UpdateProducto>
        <tem:producto>
          <tem:Id>${producto.id}</tem:Id>
          <tem:IdTipo>${producto.idTipo}</tem:IdTipo>
          <tem:Descripcion>${this.escapeXml(producto.descripcion)}</tem:Descripcion>
          <tem:Valor>${producto.valor}</tem:Valor>
          <tem:Costo>${producto.costo}</tem:Costo>
        </tem:producto>
      </tem:UpdateProducto>`;
    return this.postSoap('UpdateProducto', body).pipe(map((xml) => this.parseSingleProducto(xml)));
  }

  deleteProducto(id: number): Observable<boolean> {
    return this.postSoap('DeleteProducto', `<tem:DeleteProducto><tem:id>${id}</tem:id></tem:DeleteProducto>`).pipe(
      map((xml) => this.parseBool(xml, 'DeleteProductoResult'))
    );
  }

  private postSoap(action: string, body: string): Observable<string> {
    const envelope = `<?xml version="1.0" encoding="utf-8"?>
      <soapenv:Envelope xmlns:soapenv="http://schemas.xmlsoap.org/soap/envelope/" xmlns:tem="http://tempuri.org/">
        <soapenv:Body>
          ${body}
        </soapenv:Body>
      </soapenv:Envelope>`;

    const headers = new HttpHeaders({
      'Content-Type': 'text/xml; charset=utf-8',
      'SOAPAction': `http://tempuri.org/${action}`
    });

    return this.http.post(this.url, envelope, { headers, responseType: 'text' });
  }

  private parseTipos(xml: string): TipoProducto[] {
    const doc = new DOMParser().parseFromString(xml, 'text/xml');
    const items = Array.from(doc.getElementsByTagName('TipoProductoDto'));
    return items.map((item) => ({
      id: Number(this.getText(item, 'Id')),
      tipo: this.getText(item, 'Tipo')
    }));
  }

  private parseSingleTipo(xml: string): TipoProducto | null {
    const doc = new DOMParser().parseFromString(xml, 'text/xml');
    const item = doc.getElementsByTagName('TipoProductoDto')[0];
    if (!item) {
      return null;
    }
    return {
      id: Number(this.getText(item, 'Id')),
      tipo: this.getText(item, 'Tipo')
    };
  }

  private parseProductos(xml: string): Producto[] {
    const doc = new DOMParser().parseFromString(xml, 'text/xml');
    const items = Array.from(doc.getElementsByTagName('ProductoDto'));
    return items.map((item) => ({
      id: Number(this.getText(item, 'Id')),
      idTipo: Number(this.getText(item, 'IdTipo')),
      descripcion: this.getText(item, 'Descripcion'),
      valor: Number(this.getText(item, 'Valor')),
      costo: Number(this.getText(item, 'Costo'))
    }));
  }

  private parseSingleProducto(xml: string): Producto | null {
    const doc = new DOMParser().parseFromString(xml, 'text/xml');
    const item = doc.getElementsByTagName('ProductoDto')[0];
    if (!item) {
      return null;
    }
    return {
      id: Number(this.getText(item, 'Id')),
      idTipo: Number(this.getText(item, 'IdTipo')),
      descripcion: this.getText(item, 'Descripcion'),
      valor: Number(this.getText(item, 'Valor')),
      costo: Number(this.getText(item, 'Costo'))
    };
  }

  private parseBool(xml: string, tagName: string): boolean {
    const doc = new DOMParser().parseFromString(xml, 'text/xml');
    const text = doc.getElementsByTagName(tagName)[0]?.textContent ?? 'false';
    return text.toLowerCase() === 'true';
  }

  private getText(element: Element, tagName: string): string {
    return element.getElementsByTagName(tagName)[0]?.textContent ?? '';
  }

  private escapeXml(value: string): string {
    return value
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/\"/g, '&quot;')
      .replace(/'/g, '&apos;');
  }
}
