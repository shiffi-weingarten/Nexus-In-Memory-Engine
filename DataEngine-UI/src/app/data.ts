import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DataService {
  private apiUrl = 'https://localhost:7083/api/Database';

  constructor(private http: HttpClient) { }

  getRows(tableName: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/${tableName}`);
  }

  insertRow(tableName: string, data: any) {
    return this.http.post(`${this.apiUrl}/${tableName}/insert`, data);
  }

  deleteRow(tableName: string, id: number) {
    return this.http.delete(`${this.apiUrl}/${tableName}/delete/${id}`);
  }

  cloneTable(tableName: string, newTableName: string) {
    return this.http.post(`${this.apiUrl}/${tableName}/clone`, { NewTableName: newTableName });
  }

  updateRow(tableName: string, id: number, data: any) {
    return this.http.put(`${this.apiUrl}/${tableName}/update/${id}`, data);
  }

  getAllTables(): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/tables`);
  }
}
