import { defineCollection, z } from 'astro:content';
import { docsLoader } from '@astrojs/starlight/loaders';
import { docsSchema } from '@astrojs/starlight/schema';

export const collections = {
  docs: defineCollection({
    loader: docsLoader(),
    schema: docsSchema({
      extend: z.object({
        // Starlight has no native concept of topic tags; carried over from
        // the mkdocs frontmatter convention for the doc-drift skills to read.
        tags: z.array(z.string()).optional(),
      }),
    }),
  }),
};
