import { defineCollection, z } from 'astro:content';
import { glob } from 'astro/loaders';
import { docsSchema } from '@astrojs/starlight/schema';

export const collections = {
  docs: defineCollection({
    // docsLoader() reads only src/content/docs; the pages are in the repository root.
    loader: glob({ base: '../../docs', pattern: '**/[^_]*.{md,mdx}' }),
    schema: docsSchema({
      extend: z.object({
        // Starlight has no native concept of topic tags; carried over from
        // the mkdocs frontmatter convention for the doc-drift skills to read.
        tags: z.array(z.string()).optional(),
      }),
    }),
  }),
};
