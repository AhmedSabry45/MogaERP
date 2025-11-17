import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ManufacturingOperationsComponent } from './manufacturing-operations.component';

describe('ManufacturingOperationsComponent', () => {
  let component: ManufacturingOperationsComponent;
  let fixture: ComponentFixture<ManufacturingOperationsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ManufacturingOperationsComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ManufacturingOperationsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
