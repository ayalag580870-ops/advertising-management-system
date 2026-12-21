import { TestBed } from '@angular/core/testing';

import { OuterCollectionViewService } from './outer-collection-view.service';

describe('OuterCollectionViewService', () => {
  let service: OuterCollectionViewService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(OuterCollectionViewService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
