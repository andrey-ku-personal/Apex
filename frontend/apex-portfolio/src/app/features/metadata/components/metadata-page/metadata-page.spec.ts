import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MetadataPage } from './metadata-page';

describe('MetadataPage', () => {
  let component: MetadataPage;
  let fixture: ComponentFixture<MetadataPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MetadataPage],
    }).compileComponents();

    fixture = TestBed.createComponent(MetadataPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
