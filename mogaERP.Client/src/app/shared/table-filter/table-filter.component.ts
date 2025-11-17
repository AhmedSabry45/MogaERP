import {
  Component,
  EventEmitter,
  Input,
  Output,
  OnChanges,
  OnInit,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { FilterConfig } from '../../Models/paging-filter.model';

@Component({
  selector: 'app-table-filter',
  standalone: true,
  templateUrl: './table-filter.component.html',
  styleUrls: ['./table-filter.component.css'],
  imports: [FormsModule, CommonModule],
})
export class TableFilterComponent implements OnInit {
  @Input() filtersConfig: FilterConfig[] = [];
  @Output() filtersChanged = new EventEmitter<{ [key: string]: any }>();
  selectedValues: { [key: string]: any } = {};

  ngOnInit(): void {
    this.initSelectedValues();
  }
  ngOnChanges() {
    this.initSelectedValues();
  }

  private initSelectedValues() {
    if (this.filtersConfig) {
      this.filtersConfig.forEach((f) => {
        if (!(f.key in this.selectedValues)) {
          this.selectedValues[f.key] = '';
        }
      });
      this.emitChanges();
    }
  }

  onValueChange(key: string, value: any) {
    this.selectedValues[key] = value;
    this.emitChanges();
  }

  clearFilters() {
    Object.keys(this.selectedValues).forEach(
      (key) => (this.selectedValues[key] = '')
    );
    this.emitChanges();
  }

  private emitChanges() {
    this.filtersChanged.emit({ ...this.selectedValues });
  }
}
