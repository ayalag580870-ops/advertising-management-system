import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InnerCollectionComponent } from './inner-collection.component';

describe('InnerCollectionComponent', () => {
  let component: InnerCollectionComponent;
  let fixture: ComponentFixture<InnerCollectionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ InnerCollectionComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InnerCollectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
