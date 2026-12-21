import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TableChargesComponent } from './table-charges.component';

describe('TableChargesComponent', () => {
  let component: TableChargesComponent;
  let fixture: ComponentFixture<TableChargesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ TableChargesComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TableChargesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
