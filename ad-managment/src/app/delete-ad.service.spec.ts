import { TestBed } from '@angular/core/testing';

import { DeleteADService } from './delete-ad.service';

describe('DeleteADService', () => {
  let service: DeleteADService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(DeleteADService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
