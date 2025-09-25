import express from 'express';
import { join } from 'path';
import bootstrap from '../dist/portfolio-web/server/main.mjs';

const app = express();
const distFolder = join(process.cwd(), 'dist/portfolio-web/browser');
const indexHtml = 'index.html';

app.set('view engine', 'html');
app.set('views', distFolder);

app.use(express.static(distFolder, {
  maxAge: '1y'
}));

app.get('*', async (req, res, next) => {
  try {
    const { AppServerModule, renderModule } = await bootstrap();
    const html = await renderModule(AppServerModule, {
      document: join(distFolder, indexHtml),
      url: req.originalUrl
    });
    res.send(html);
  } catch (err) {
    next(err);
  }
});

const port = process.env['PORT'] || 4000;
app.listen(port, () => {
  console.log(`SSR escuchando en http://localhost:${port}`);
});
