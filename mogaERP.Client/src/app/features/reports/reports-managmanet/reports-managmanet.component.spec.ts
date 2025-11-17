import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ReportsManagmanetComponent } from './reports-managmanet.component';

describe('ReportsManagmanetComponent', () => {
  let component: ReportsManagmanetComponent;
  let fixture: ComponentFixture<ReportsManagmanetComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ReportsManagmanetComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ReportsManagmanetComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
