import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DataService } from './data';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  providers: [DataService],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class AppComponent implements OnInit {
  tableData: any[] = [];
  filteredData: any[] = [];
  allTables: string[] = [];
  currentTable: string = 'Students';
  
  newStudent = { ID: '', Name: '', Age: '', City: '', IsActive: true };
  notification: string = '';
  showNotification: boolean = false;
  
  // Search filters
  searchName: string = '';
  searchCity: string = '';
  filterAge: string = '';
  filterStatus: string = 'all';

  // Update form
  showUpdateForm: boolean = false;
  updateStudent: any = {};

  // Clone form
  showCloneForm: boolean = false;
  cloneTableName: string = '';

  constructor(private dataService: DataService) {}

  ngOnInit() {
    this.loadTables();
    this.refreshData();
  }

  loadTables() {
    this.dataService.getAllTables().subscribe({
      next: (tables) => {
        this.allTables = tables;
      },
      error: (err) => console.error('Error loading tables:', err)
    });
  }

  switchTable(tableName: string) {
    this.currentTable = tableName;
    this.refreshData();
  }

  refreshData() {
    this.dataService.getRows(this.currentTable).subscribe({
      next: (data: any) => {
        this.tableData = data;
        this.applyFilters();
      },
      error: (err) => console.error('Error fetching data:', err)
    });
  }

  applyFilters() {
    this.filteredData = this.tableData.filter(row => {
      const name = (row['Name'] || row['name'] || '').toLowerCase();
      const city = (row['City'] || row['city'] || '').toLowerCase();
      const age = Number(row['Age'] || row['age'] || 0);
      const isActive = row['IsActive'] || row['isActive'];

      if (this.searchName && !name.includes(this.searchName.toLowerCase())) {
        return false;
      }

      if (this.searchCity && !city.includes(this.searchCity.toLowerCase())) {
        return false;
      }

      if (this.filterAge) {
        const ageNum = Number(this.filterAge);
        if (age < ageNum) {
          return false;
        }
      }

      if (this.filterStatus === 'active' && !isActive) {
        return false;
      }
      if (this.filterStatus === 'inactive' && isActive) {
        return false;
      }

      return true;
    });
  }

  clearFilters() {
    this.searchName = '';
    this.searchCity = '';
    this.filterAge = '';
    this.filterStatus = 'all';
    this.applyFilters();
  }

  showMessage(message: string) {
    this.notification = message;
    this.showNotification = true;
    setTimeout(() => {
      this.showNotification = false;
    }, 3000);
  }

  addRow() {
    if (!this.newStudent.ID || !this.newStudent.Name || !this.newStudent.Age || !this.newStudent.City) {
      this.showMessage('Please fill all fields');
      return;
    }

    const studentToSend = {
      ID: Number(this.newStudent.ID),
      Name: String(this.newStudent.Name),
      Age: Number(this.newStudent.Age),
      City: String(this.newStudent.City),
      IsActive: Boolean(this.newStudent.IsActive)
    };

    this.dataService.insertRow(this.currentTable, studentToSend).subscribe({
      next: () => {
        this.showMessage('Student added successfully');
        this.refreshData();
        this.newStudent = { ID: '', Name: '', Age: '', City: '', IsActive: true };
      },
      error: (err) => {
        this.showMessage('Error adding student');
        console.error('Error saving:', err);
      }
    });
  }

  openUpdateForm(row: any) {
    this.updateStudent = {
      ID: row['ID'] || row['id'],
      Name: row['Name'] || row['name'],
      Age: row['Age'] || row['age'],
      City: row['City'] || row['city'],
      IsActive: row['IsActive'] || row['isActive']
    };
    this.showUpdateForm = true;
  }

  updateRow() {
    const updateData = {
      Name: this.updateStudent.Name,
      Age: Number(this.updateStudent.Age),
      City: this.updateStudent.City,
      IsActive: Boolean(this.updateStudent.IsActive)
    };

    this.dataService.updateRow(this.currentTable, Number(this.updateStudent.ID), updateData).subscribe({
      next: () => {
        this.showMessage('Student updated successfully');
        this.refreshData();
        this.showUpdateForm = false;
      },
      error: (err) => {
        this.showMessage('Error updating student');
        console.error('Error updating:', err);
      }
    });
  }

  deleteRow(id: number) {
    if (confirm('Are you sure you want to delete this student?')) {
      this.dataService.deleteRow(this.currentTable, Number(id)).subscribe({
        next: () => {
          this.showMessage('Student deleted successfully');
          this.refreshData();
        },
        error: (err) => {
          this.showMessage('Error deleting student');
          console.error('Error deleting:', err);
        }
      });
    }
  }

  deleteAll() {
    if (confirm('Are you sure you want to delete ALL students? This cannot be undone!')) {
      const deletePromises = this.tableData.map(row => 
        this.dataService.deleteRow(this.currentTable, row['ID'] || row['id']).toPromise()
      );

      Promise.all(deletePromises).then(() => {
        this.showMessage('All students deleted successfully');
        this.refreshData();
      }).catch(err => {
        this.showMessage('Error deleting students');
        console.error('Error:', err);
      });
    }
  }

  openCloneForm() {
    this.cloneTableName = this.currentTable + '_Copy';
    this.showCloneForm = true;
  }

  cloneTable() {
    if (!this.cloneTableName) {
      this.showMessage('Please enter a table name');
      return;
    }

    this.dataService.cloneTable(this.currentTable, this.cloneTableName).subscribe({
      next: () => {
        this.showMessage(`Table cloned as ${this.cloneTableName}`);
        this.loadTables();
        this.showCloneForm = false;
      },
      error: (err) => {
        this.showMessage('Error cloning table');
        console.error('Error cloning:', err);
      }
    });
  }
}
