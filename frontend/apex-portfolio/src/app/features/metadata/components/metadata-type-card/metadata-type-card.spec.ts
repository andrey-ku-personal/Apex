import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MetadataTypeCard } from './metadata-type-card';

describe('MetadataTypeCard', () => {
  let component: MetadataTypeCard;
  let fixture: ComponentFixture<MetadataTypeCard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MetadataTypeCard],
    }).compileComponents();

    fixture = TestBed.createComponent(MetadataTypeCard);
    fixture.componentRef.setInput('label', 'Currency');
    fixture.componentRef.setInput('rows', []);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
