import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ExchangePermissionComponent } from './exchange-permission.component';

describe('ExchangePermissionComponent', () => {
  let component: ExchangePermissionComponent;
  let fixture: ComponentFixture<ExchangePermissionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ExchangePermissionComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ExchangePermissionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
