import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { VehicleExplorerComponent } from './vehicle-explorer.component';

describe('VehicleExplorerComponent', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [VehicleExplorerComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  const modelsResult = (vehicleType: string | null, names: string[]) => ({
    makeId: 474,
    year: 2015,
    vehicleType,
    totalCount: names.length,
    items: names.map((name, i) => ({ id: i + 1, name, vehicleType })),
  });

  it('asks the user to pick a make and year first', () => {
    const fixture = TestBed.createComponent(VehicleExplorerComponent);
    fixture.detectChanges();

    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Choose a make and a model year');
  });

  it('loads vehicle types and models once make and year are chosen', () => {
    const fixture = TestBed.createComponent(VehicleExplorerComponent);
    const component = fixture.componentInstance;
    fixture.detectChanges();

    component.onMakeChange({ id: 474, name: 'HONDA' });
    component.onYearChange('2015');
    fixture.detectChanges();

    http.expectOne('/api/makes/474/vehicle-types').flush({ items: [{ id: 2, name: 'Passenger Car' }] });
    http.expectOne('/api/makes/474/models?year=2015').flush(modelsResult(null, ['Civic']));
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent;
    expect(text).toContain('Passenger Car');
    expect(text).toContain('Civic');
  });

  it('refetches models with the vehicle type when a type chip is chosen', () => {
    const fixture = TestBed.createComponent(VehicleExplorerComponent);
    const component = fixture.componentInstance;
    component.onMakeChange({ id: 474, name: 'HONDA' });
    component.onYearChange('2015');
    fixture.detectChanges();
    http.expectOne('/api/makes/474/vehicle-types').flush({ items: [] });
    http.expectOne('/api/makes/474/models?year=2015').flush(modelsResult(null, []));

    component.selectVehicleType('Passenger Car');
    fixture.detectChanges();

    const req = http.expectOne((r) => r.url === '/api/makes/474/models' && r.params.has('vehicleType'));
    expect(req.request.params.get('vehicleType')).toBe('Passenger Car');
    req.flush(modelsResult('Passenger Car', []));
  });

  it('shows the server message and a retry button when models fail to load', () => {
    const fixture = TestBed.createComponent(VehicleExplorerComponent);
    const component = fixture.componentInstance;
    component.onMakeChange({ id: 474, name: 'HONDA' });
    component.onYearChange('2015');
    fixture.detectChanges();
    http.expectOne('/api/makes/474/vehicle-types').flush({ items: [] });
    http
      .expectOne('/api/makes/474/models?year=2015')
      .flush({ title: 'Upstream service unavailable.', detail: 'NHTSA vPIC is currently unavailable.' }, { status: 502, statusText: 'Bad Gateway' });
    fixture.detectChanges();

    expect((fixture.nativeElement as HTMLElement).textContent).toContain('NHTSA vPIC is currently unavailable.');

    component.reload();
    fixture.detectChanges();
    http.expectOne('/api/makes/474/vehicle-types').flush({ items: [] });
    http.expectOne('/api/makes/474/models?year=2015').flush(modelsResult(null, ['Civic']));
  });
});
