// @ts-check
import { fileURLToPath } from 'node:url';
import { defineConfig } from 'astro/config';
import starlight from '@astrojs/starlight';
import mermaid from 'astro-mermaid';
import codeImport from 'remark-code-import';

const docsDir = fileURLToPath(new URL('../../docs', import.meta.url));

// https://astro.build/config
export default defineConfig({
  // GitLab Pages project site: https://aaronpo97.gitlab.io/the-biergarten-app/
  // The base path holds only while the project's Pages "unique domain" setting is off.
  site: 'https://aaronpo97.gitlab.io',
  base: '/the-biergarten-app',
  markdown: {
    // Lets a page inline a sibling Mermaid source at build time:
    //   ```mermaid file=./diagram.mmd
    //   ```
    // The plugin rejects imports outside rootDir, which defaults to apps/docs.
    remarkPlugins: [[codeImport, { rootDir: docsDir }]],
  },
  integrations: [
    // Must precede Starlight so ```mermaid fences are not claimed by the
    // code-block renderer. Re-themes via Starlight's `data-theme` attribute.
    mermaid({ theme: 'default', autoTheme: true }),
    starlight({
      title: 'The Biergarten App',
      description: 'Documentation for The Biergarten App web application and seed-data pipeline.',
      // Starlight adds heading anchors and asides only in src/content/docs and these directories.
      markdown: { processedDirs: ['../../docs'] },
      social: [
        {
          icon: 'gitlab',
          label: 'GitLab',
          href: 'https://gitlab.com/aaronpo97/the-biergarten-app',
        },
      ],
      customCss: [
        '@fontsource-variable/dm-sans',
        '@fontsource/volkhov/400.css',
        '@fontsource/volkhov/700.css',
        './src/styles/custom.css',
      ],
      sidebar: [
        { label: 'Home', slug: 'index' },
        {
          label: 'Web',
          items: [
            { label: 'Architecture', slug: 'web/architecture' },
            { label: 'Getting Started', slug: 'web/getting-started' },
            { label: 'Database', slug: 'web/database' },
            { label: 'Write Design Decisions', slug: 'web/write-design' },
            { label: 'Domain Rules', slug: 'web/domain-leakage' },
            { label: 'Ansible', slug: 'web/ansible' },
            { label: 'Branch Strategy', slug: 'web/branching' },
            { label: 'Docker', slug: 'web/docker' },
            { label: 'Environment Variables', slug: 'web/environment-variables' },
            { label: 'Testing', slug: 'web/testing' },
            { label: 'Token Validation', slug: 'web/token-validation' },
            {
              label: 'Diagrams',
              items: [
                { label: 'Vertical Slice', slug: 'web/diagrams/vertical-slice' },
                { label: 'Database Schema', slug: 'web/diagrams/database-schema' },
                { label: 'Deployment', slug: 'web/diagrams/deployment' },
                {
                  label: 'Auth Flows',
                  items: [
                    { label: 'Registration', slug: 'web/diagrams/auth/registration' },
                    { label: 'Login', slug: 'web/diagrams/auth/login' },
                    { label: 'Refresh Token', slug: 'web/diagrams/auth/refresh-token' },
                    { label: 'Confirm User', slug: 'web/diagrams/auth/confirm-user' },
                    { label: 'Resend Confirmation', slug: 'web/diagrams/auth/resend-confirmation' },
                    { label: 'Update Username', slug: 'web/diagrams/auth/update-username' },
                    { label: 'Update Email', slug: 'web/diagrams/auth/update-email' },
                    { label: 'Update Password', slug: 'web/diagrams/auth/update-password' },
                    { label: 'Update Profile', slug: 'web/diagrams/auth/update-profile' },
                    { label: 'Delete Account', slug: 'web/diagrams/auth/delete-account' },
                    { label: 'Error Handling', slug: 'web/diagrams/auth/error-handling' },
                  ],
                },
              ],
            },
          ],
        },
        {
          label: 'Pipeline',
          items: [
            { label: 'Overview', slug: 'pipeline' },
            { label: 'Create the Seed Backup', slug: 'pipeline/seed-backup' },
            { label: 'Roadmap', slug: 'pipeline/roadmap' },
            { label: 'Ethics & Known Issues', slug: 'pipeline/ethics-and-known-issues' },
            {
              label: 'Diagrams',
              items: [
                {
                  label: 'Current',
                  items: [
                    { label: 'Activity', slug: 'pipeline/diagrams/current/activity' },
                    { label: 'Class', slug: 'pipeline/diagrams/current/class' },
                  ],
                },
                {
                  label: 'Planned',
                  items: [
                    { label: 'Activity', slug: 'pipeline/diagrams/planned/activity' },
                    { label: 'Class', slug: 'pipeline/diagrams/planned/class' },
                  ],
                },
              ],
            },
          ],
        },
      ],
    }),
  ],
});
