import { TestBed } from '@angular/core/testing';

import { InnerCollectionDetilesService } from './inner-collection-detiles.service';

describe('InnerCollectionDetilesService', () => {
  let service: InnerCollectionDetilesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(InnerCollectionDetilesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
