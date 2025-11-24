import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ManufacturingReportsComponent } from './manufacturing-reports.component';

describe('ManufacturingReportsComponent', () => {
  let component: ManufacturingReportsComponent;
  let fixture: ComponentFixture<ManufacturingReportsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ManufacturingReportsComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ManufacturingReportsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
