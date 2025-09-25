import { render } from '@testing-library/angular';
import { HeroComponent } from './hero.component';
import { RouterTestingModule } from '@angular/router/testing';

describe('HeroComponent', () => {
  it('renderiza título y subtítulo', async () => {
    const { getByText } = await render(HeroComponent, {
      imports: [RouterTestingModule],
      componentProperties: {
        title: 'Hola',
        subtitle: 'Sub'
      }
    });
    expect(getByText('Hola')).toBeTruthy();
    expect(getByText('Sub')).toBeTruthy();
  });
});
