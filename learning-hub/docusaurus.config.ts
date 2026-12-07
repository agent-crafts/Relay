import type {Config} from '@docusaurus/types';
const config: Config = {title:'Relay Learning Hub',
  favicon: 'img/favicon.svg',
  headTags: [{tagName:'link',attributes:{rel:'manifest',href:(process.env.HUB_BASE_URL || '/')+'manifest.webmanifest'}}],
  clientModules:['./src/pwa.ts'],url:'http://relay-hub.runasp.net',baseUrl:process.env.HUB_BASE_URL || '/',staticDirectories:['static','../docs/handbook'],onBrokenLinks:'throw',onBrokenMarkdownLinks:'warn',markdown:{mermaid:true},themes:['@docusaurus/theme-mermaid'],presets:[['classic',{docs:{path:'.generated/handbook',routeBasePath:'handbook',sidebarPath:false},blog:false,theme:{customCss:'./src/css/custom.css'}}]],themeConfig:{navbar:{title:'Relay / Learning',items:[{to:'/',label:'Explorer',position:'left'}]},colorMode:{defaultMode:'dark',respectPrefersColorScheme:true}}};export default config;
