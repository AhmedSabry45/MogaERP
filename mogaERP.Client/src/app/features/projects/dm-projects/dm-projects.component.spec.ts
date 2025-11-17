import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DmProjectsComponent } from './dm-projects.component';

describe('DmProjectsComponent', () => {
  let component: DmProjectsComponent;
  let fixture: ComponentFixture<DmProjectsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DmProjectsComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(DmProjectsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
