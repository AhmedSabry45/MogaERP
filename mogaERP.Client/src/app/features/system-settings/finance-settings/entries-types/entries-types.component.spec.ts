import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EntriesTypesComponent } from './entries-types.component';

describe('EntriesTypesComponent', () => {
  let component: EntriesTypesComponent;
  let fixture: ComponentFixture<EntriesTypesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [EntriesTypesComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(EntriesTypesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
